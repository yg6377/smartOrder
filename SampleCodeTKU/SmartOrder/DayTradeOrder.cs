using System;

namespace SampleCodeTKU.SmartOrder
{
    /// <summary>
    /// 當沖單 (Day Trade)
    /// 
    /// 邏輯: 根據設定條件觸發進場委託條件成交後, 再依據停損停利條件觸發後出場, 完成現股當沖
    /// 
    /// Lifecycle State Machine (PDF1 投影片 5):
    ///   進場 [一般委託] → 等待成交 → 接收成交回報 → 觸發反向邏輯 → 出場 [觸價單]
    /// 
    /// 出場觸發 (PDF3 投影片 18, 三種任一觸發即出場):
    ///   1. 停利: 出場觸發價 或 進場成交價漲幅
    ///   2. 停損: 同上選項
    ///   3. 時間出清: 指定時間到達後市價平倉
    /// 
    /// 進場選項:
    ///   - 立即啟動 (下單立即啟動)
    ///   - 自訂價格啟動 (觸發價到達時進場)
    /// 
    /// 參考: PDF1 投影片 5 + PDF3 投影片 18
    /// </summary>
    public class DayTradeOrder : ConditionalOrderBase
    {
        // ===== Lifecycle 階段 =====
        public enum LifecycleStage
        {
            WaitingForEntryTrigger,  // 等待進場觸發價 (立即啟動時跳過)
            EntrySubmitted,          // 進場委託已送出, 等待成交
            MonitoringExit,          // 進場成交確認, 監控出場條件中
            ExitSubmitted,           // 出場委託已送出
            Done                     // 生命週期結束
        }

        // ===== 進場設定 =====
        public bool EntryImmediately { get; set; } = true;   // 立即啟動?
        public decimal EntryTriggerPrice { get; set; }        // 自訂啟動觸發價
        public TriggerDirection EntryTriggerDirection { get; set; }

        // ===== 出場設定 =====
        // 停利 (獲利出場)
        public bool UseTakeProfit { get; set; }
        public decimal TakeProfitPrice { get; set; }          // 出場觸發價

        // 停損 (虧損出場)
        public bool UseStopLoss { get; set; }
        public decimal StopLossPrice { get; set; }

        // 時間出清
        public bool UseTimeExit { get; set; }
        public TimeSpan TimeExit { get; set; }                // 例: 13:05:00

        // ===== 動態狀態 =====
        public LifecycleStage Stage { get; private set; }
        public string EntryOrderId { get; private set; }
        public decimal? EntryFilledPrice { get; private set; }
        private OrderRequest _pendingExitOrder;               // 出場委託暫存 (回報後送出)

        public override string TypeName => "當沖單";

        public DayTradeOrder()
        {
            Stage = LifecycleStage.WaitingForEntryTrigger;
        }

        public override OrderRequest OnTick(MarketTick tick)
        {
            if (State == SmartOrderState.Cancelled || State == SmartOrderState.Completed) return null;
            if (tick.Symbol != Symbol) return null;

            switch (Stage)
            {
                case LifecycleStage.WaitingForEntryTrigger:
                    return TryTriggerEntry(tick);

                case LifecycleStage.MonitoringExit:
                    return TryTriggerExit(tick);

                // EntrySubmitted: 等待回報中, 忽略行情
                // ExitSubmitted, Done: 生命週期結束
                default:
                    return null;
            }
        }

        // ===== 進場階段 =====
        private OrderRequest TryTriggerEntry(MarketTick tick)
        {
            bool shouldEnter = false;

            if (EntryImmediately)
            {
                shouldEnter = true;  // 立即啟動
            }
            else
            {
                // 自訂價格啟動: 觸發價到達檢查
                if (EntryTriggerDirection == TriggerDirection.GreaterEqual)
                    shouldEnter = tick.Price >= EntryTriggerPrice;
                else
                    shouldEnter = tick.Price <= EntryTriggerPrice;
            }

            if (!shouldEnter) return null;

            // 建立進場委託
            var entry = BuildOrderRequest(this.Side);
            EntryOrderId = entry.OrderId;
            Stage = LifecycleStage.EntrySubmitted;
            State = SmartOrderState.Triggered;
            return entry;
        }

        // ===== 接收回報 (確認進場成交) =====
        public override void OnExecutionReport(ExecutionReport report)
        {
            // 確認是否為自己送出的進場委託回報
            if (Stage != LifecycleStage.EntrySubmitted) return;
            if (report.OrderId != EntryOrderId) return;
            if (!report.IsFilled) return;

            // 進場成交確認 → 切換至出場監控模式
            EntryFilledPrice = report.FilledPrice;
            Stage = LifecycleStage.MonitoringExit;
        }

        // ===== 出場階段 =====
        private OrderRequest TryTriggerExit(MarketTick tick)
        {
            // 出場方向與進場相反
            Side exitSide = (Side == Side.Buy) ? Side.Sell : Side.Buy;

            // 1. 時間出清檢查
            if (UseTimeExit && tick.Time.TimeOfDay >= TimeExit)
            {
                return BuildExitOrder(exitSide, "時間出清", PriceType.Market);
            }

            // 2. 停利檢查
            //    - 買進進場 → 價格 >= TakeProfitPrice 時賣出
            //    - 賣出進場 → 價格 <= TakeProfitPrice 時買進
            if (UseTakeProfit)
            {
                if (Side == Side.Buy && tick.Price >= TakeProfitPrice)
                    return BuildExitOrder(exitSide, "停利");
                if (Side == Side.Sell && tick.Price <= TakeProfitPrice)
                    return BuildExitOrder(exitSide, "停利");
            }

            // 3. 停損檢查
            //    - 買進進場 → 價格 <= StopLossPrice 時賣出
            //    - 賣出進場 → 價格 >= StopLossPrice 時買進
            if (UseStopLoss)
            {
                if (Side == Side.Buy && tick.Price <= StopLossPrice)
                    return BuildExitOrder(exitSide, "停損");
                if (Side == Side.Sell && tick.Price >= StopLossPrice)
                    return BuildExitOrder(exitSide, "停損");
            }

            return null;
        }

        private OrderRequest BuildExitOrder(Side exitSide, string reason, PriceType ptype = PriceType.Market)
        {
            var exit = new OrderRequest
            {
                OrderId = $"ORD-{Guid.NewGuid().ToString("N").Substring(0, 6)}",
                Symbol = this.Symbol,
                Side = exitSide,
                PriceType = ptype,
                Price = (ptype == PriceType.Limit) ? this.LimitPrice : 0,
                Quantity = this.Quantity,
                TIF = this.TIF,
                SourceSmartOrderId = this.Id + "-EXIT-" + reason
            };
            Stage = LifecycleStage.ExitSubmitted;
            State = SmartOrderState.Completed;
            return exit;
        }

        public override string ToString()
            => $"[{TypeName} {Id}] {Symbol} {Side} 進場價:{EntryFilledPrice} 停利:{(UseTakeProfit ? TakeProfitPrice.ToString() : "-")} 停損:{(UseStopLoss ? StopLossPrice.ToString() : "-")} 時間出清:{(UseTimeExit ? TimeExit.ToString() : "-")} [{Stage}]";
    }
}
