using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SampleCodeTKU.SmartOrder
{
    /// <summary>
    /// 智慧單引擎 (Conditional Order Engine)
    /// 
    /// 角色:
    ///   1. 保管所有活動中的智慧單 (ConcurrentDictionary)
    ///   2. 接收行情佇列 (BlockingCollection)
    ///   3. 背景 Worker (Task) 從佇列取出行情, 對所有活動單呼叫 OnTick
    ///   4. 觸發的委託透過 OnOrderRequest 事件送出 (連接王仁靖的下單模組)
    ///   5. 接收回報後, 對所有活動單廣播 OnExecutionReport (當沖單偵測進場成交用)
    /// 
    /// 使用的併發工具 (PDF2):
    ///   - BlockingCollection: 行情佇列 (生產者/消費者模式)
    ///   - ConcurrentDictionary: 活動智慧單儲存 (執行緒安全)
    ///   - Task.Run + await: 背景 Worker
    ///   - ManualResetEvent: Worker 暫停/恢復 (Stop 時)
    /// </summary>
    public class SmartOrderEngine
    {
        // 活動智慧單儲存
        private readonly ConcurrentDictionary<string, ConditionalOrderBase> _activeOrders
            = new ConcurrentDictionary<string, ConditionalOrderBase>();

        // 行情接收佇列 (生產者: 謝舜文模組, 消費者: 本引擎)
        private readonly BlockingCollection<MarketTick> _tickQueue
            = new BlockingCollection<MarketTick>();

        // 回報接收佇列
        private readonly BlockingCollection<ExecutionReport> _reportQueue
            = new BlockingCollection<ExecutionReport>();

        private CancellationTokenSource _cts;
        private Task _tickWorker;
        private Task _reportWorker;

        // 發單事件 (王仁靖的下單模組訂閱)
        public event Action<OrderRequest> OnOrderRequest;

        // 日誌事件 (連接 Form1.AddMessage)
        public event Action<string> OnLog;

        // ========== 智慧單註冊/解除 ==========
        public void AddOrder(ConditionalOrderBase order)
        {
            _activeOrders[order.Id] = order;
            Log($"[ENGINE] 添加 {order}");
        }

        public bool RemoveOrder(string id)
        {
            if (_activeOrders.TryRemove(id, out var removed))
            {
                Log($"[ENGINE] 移除 {removed}");
                return true;
            }
            return false;
        }

        public IEnumerable<ConditionalOrderBase> GetActiveOrders()
            => _activeOrders.Values.ToList();

        // ========== 行情/回報輸入 ==========
        public void PushTick(MarketTick tick)
        {
            _tickQueue.TryAdd(tick);
        }

        public void PushExecutionReport(ExecutionReport report)
        {
            _reportQueue.TryAdd(report);
        }

        // ========== 引擎啟動/停止 ==========
        public void Start()
        {
            _cts = new CancellationTokenSource();
            _tickWorker = Task.Run(() => TickWorkerLoop(_cts.Token));
            _reportWorker = Task.Run(() => ReportWorkerLoop(_cts.Token));
            Log("[ENGINE] 啟動");
        }

        public void Stop()
        {
            _cts?.Cancel();
            _tickQueue.CompleteAdding();
            _reportQueue.CompleteAdding();
            Log("[ENGINE] 停止");
        }

        // ========== 行情 Worker (核心邏輯) ==========
        private void TickWorkerLoop(CancellationToken token)
        {
            try
            {
                // BlockingCollection.GetConsumingEnumerable: 行情為空時自動阻塞等待
                foreach (var tick in _tickQueue.GetConsumingEnumerable(token))
                {
                    ProcessTick(tick);
                }
            }
            catch (OperationCanceledException) { /* 正常終止 */ }
            catch (Exception ex)
            {
                Log($"[ENGINE-ERR] TickWorker: {ex.Message}");
            }
        }

        private void ProcessTick(MarketTick tick)
        {
            // 對所有活動智慧單傳遞行情
            // 注意: 檢查中可能有其他執行緒新增/移除, 所以使用 .Values 快照
            foreach (var order in _activeOrders.Values)
            {
                try
                {
                    var orderRequest = order.OnTick(tick);
                    if (orderRequest != null)
                    {
                        Log($"[ENGINE] 觸發 → {orderRequest}");
                        OnOrderRequest?.Invoke(orderRequest);

                        // 觸價單/移動停損單觸發後移除
                        // 當沖單在 lifecycle 結束之前保留
                        if (order.State == SmartOrderState.Triggered &&
                            !(order is DayTradeOrder))
                        {
                            RemoveOrder(order.Id);
                        }

                        // 當沖單已完成出場
                        if (order.State == SmartOrderState.Completed)
                        {
                            RemoveOrder(order.Id);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"[ENGINE-ERR] OnTick({order.Id}): {ex.Message}");
                }
            }
        }

        // ========== 回報 Worker ==========
        private void ReportWorkerLoop(CancellationToken token)
        {
            try
            {
                foreach (var report in _reportQueue.GetConsumingEnumerable(token))
                {
                    ProcessReport(report);
                }
            }
            catch (OperationCanceledException) { /* 正常終止 */ }
            catch (Exception ex)
            {
                Log($"[ENGINE-ERR] ReportWorker: {ex.Message}");
            }
        }

        private void ProcessReport(ExecutionReport report)
        {
            Log($"[ENGINE] 回報 {report}");

            // 對所有活動單廣播回報 (當沖單進場成交偵測必需)
            foreach (var order in _activeOrders.Values)
            {
                try
                {
                    order.OnExecutionReport(report);
                }
                catch (Exception ex)
                {
                    Log($"[ENGINE-ERR] OnExecutionReport({order.Id}): {ex.Message}");
                }
            }
        }

        private void Log(string msg)
        {
            OnLog?.Invoke($"{DateTime.Now:HH:mm:ss.fff}-{msg}");
        }
    }
}
