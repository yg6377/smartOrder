using System;
using System.Threading;
using System.Threading.Tasks;

namespace SampleCodeTKU.SmartOrder
{
    /// <summary>
    /// 模擬 Broker (測試/Demo 用途)
    /// 
    /// 王仁靖的實際下單模組完成前先使用此模組
    /// 收到 OrderRequest 後稍微延遲, 然後回送 ExecutionReport 給 SmartOrderEngine
    /// 
    /// 整合時可替換為王仁靖的模組:
    ///   engine.OnOrderRequest += realBroker.SendOrder;
    ///   realBroker.OnExecutionReport += engine.PushExecutionReport;
    /// </summary>
    public class MockBroker
    {
        private readonly SmartOrderEngine _engine;
        public event Action<string> OnLog;

        public MockBroker(SmartOrderEngine engine)
        {
            _engine = engine;
            _engine.OnOrderRequest += HandleOrderRequest;
        }

        private void HandleOrderRequest(OrderRequest req)
        {
            Log($"[BROKER] 收到下單 {req}");

            // 非同步延遲後送出成交回報 (模擬實際交易所應答)
            Task.Run(async () =>
            {
                await Task.Delay(50);  // 50ms 延遲 (模擬網路延遲)

                var report = new ExecutionReport
                {
                    OrderId = req.OrderId,
                    Symbol = req.Symbol,
                    Side = req.Side,
                    FilledPrice = req.PriceType == PriceType.Limit ? req.Price : 0,
                    FilledQuantity = req.Quantity,
                    Time = DateTime.Now,
                    IsFilled = true
                };

                Log($"[BROKER] 發出回報 {report}");
                _engine.PushExecutionReport(report);
            });
        }

        // 市價單的成交價需以目前行情填入
        // 實際上 broker 需要知道行情, 但 demo 中提供獨立方法
        public void SetMarketFillPrice(decimal price)
        {
            _lastMarketPrice = price;
        }
        private decimal _lastMarketPrice;

        private void Log(string msg)
        {
            OnLog?.Invoke($"{DateTime.Now:HH:mm:ss.fff}-{msg}");
        }
    }
}
