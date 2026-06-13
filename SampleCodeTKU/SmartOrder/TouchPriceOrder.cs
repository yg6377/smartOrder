using System;

namespace SampleCodeTKU.SmartOrder
{
    /// <summary>
    /// 觸價單 (MIT - Market If Touched)
    /// 邏輯: 使用者設定觸發價 → 行情到達觸發價時送出委託
    /// 
    /// 核心機制: 靜態比對 (Static Comparison)
    ///   IF (最新成交價 比對 觸發價) → ExecuteOrder()
    /// 
    /// 參考: PDF1 投影片 3 + PDF3 投影片 4
    /// </summary>
    public class TouchPriceOrder : ConditionalOrderBase
    {
        public decimal TriggerPrice { get; set; }              // 觸發價
        public TriggerDirection Direction { get; set; }        // >= 或 <=

        public override string TypeName => "觸價單";

        public override OrderRequest OnTick(MarketTick tick)
        {
            // 已觸發或已取消則忽略
            if (State != SmartOrderState.Pending) return null;

            // 商品代碼比對
            if (tick.Symbol != Symbol) return null;

            // 觸發條件檢查 (靜態比對)
            bool triggered = false;
            if (Direction == TriggerDirection.GreaterEqual)
            {
                triggered = tick.Price >= TriggerPrice;
            }
            else // LessEqual
            {
                triggered = tick.Price <= TriggerPrice;
            }

            if (!triggered) return null;

            // 觸發 → 送出委託
            State = SmartOrderState.Triggered;
            return BuildOrderRequest(this.Side);
        }

        public override string ToString()
            => $"[{TypeName} {Id}] {Symbol} {Side} 觸發:{(Direction == TriggerDirection.GreaterEqual ? ">=" : "<=")}{TriggerPrice} x{Quantity} [{State}]";
    }
}
