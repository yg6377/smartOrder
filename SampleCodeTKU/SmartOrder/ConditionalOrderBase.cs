using System;

namespace SampleCodeTKU.SmartOrder
{
    // ===== 智慧單狀態 =====
    public enum SmartOrderState
    {
        Pending,     // 等待中 (尚未觸發)
        Triggered,   // 已觸發並送出委託
        Cancelled,   // 已取消
        Completed    // 生命週期結束 (主要用於當沖單)
    }

    // ===== 所有智慧單的抽象基底類別 =====
    public abstract class ConditionalOrderBase
    {
        public string Id { get; protected set; }
        public string Symbol { get; set; }
        public Side Side { get; set; }
        public PriceType PriceType { get; set; }
        public decimal LimitPrice { get; set; }    // 限價時使用
        public int Quantity { get; set; }
        public TimeInForce TIF { get; set; }

        public SmartOrderState State { get; protected set; }
        public DateTime CreatedAt { get; protected set; }

        protected ConditionalOrderBase()
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 8);
            State = SmartOrderState.Pending;
            CreatedAt = DateTime.Now;
        }

        // 每次行情進來時引擎會呼叫此方法
        // 若觸發則回傳 OrderRequest, 否則回傳 null
        public abstract OrderRequest OnTick(MarketTick tick);

        // 收到回報時呼叫 (主要用於當沖單偵測進場成交)
        // 預設不處理; 子類別需要時 override
        public virtual void OnExecutionReport(ExecutionReport report) { }

        // 需要追加委託時呼叫 (例如當沖單的出場委託)
        // 引擎會呼叫此方法取得待處理的追加委託
        public virtual OrderRequest TryGetPendingExit() { return null; }

        // 觸發時建立 OrderRequest 的共用 helper
        protected OrderRequest BuildOrderRequest(Side overrideSide)
        {
            return new OrderRequest
            {
                OrderId = $"ORD-{Guid.NewGuid().ToString("N").Substring(0, 6)}",
                Symbol = this.Symbol,
                Side = overrideSide,
                PriceType = this.PriceType,
                Price = this.LimitPrice,
                Quantity = this.Quantity,
                TIF = this.TIF,
                SourceSmartOrderId = this.Id
            };
        }

        public abstract string TypeName { get; }

        public override string ToString()
            => $"[{TypeName} {Id}] {Symbol} {Side} x{Quantity} [{State}]";
    }
}
