using System;

namespace SampleCodeTKU.SmartOrder
{
    // ===== 買進/賣出 方向 =====
    public enum Side
    {
        Buy,    // 買進
        Sell    // 賣出
    }

    // ===== 委託價格類型 =====
    public enum PriceType
    {
        Market, // 市價
        Limit   // 限價
    }

    // ===== ROD/IOC/FOK =====
    public enum TimeInForce
    {
        ROD, // Rest of Day
        IOC, // Immediate or Cancel
        FOK  // Fill or Kill
    }

    // ===== 觸發方向 (>= 或 <=) =====
    public enum TriggerDirection
    {
        GreaterEqual, // >=
        LessEqual     // <=
    }

    // ===== 行情 (來自謝舜文的行情模組) =====
    public class MarketTick
    {
        public string Symbol { get; set; }     // 商品代碼 (例: "2330")
        public decimal Price { get; set; }     // 成交價
        public decimal BidPrice { get; set; }  // 委買價
        public decimal AskPrice { get; set; }  // 委賣價
        public long Volume { get; set; }       // 總量
        public DateTime Time { get; set; }     // 時間

        public override string ToString()
            => $"[{Time:HH:mm:ss.fff}] {Symbol} 價:{Price} 買:{BidPrice} 賣:{AskPrice} 量:{Volume}";
    }

    // ===== 下單請求 (傳給王仁靖的下單模組) =====
    public class OrderRequest
    {
        public string OrderId { get; set; }    // 委託 ID
        public string Symbol { get; set; }
        public Side Side { get; set; }
        public PriceType PriceType { get; set; }
        public decimal Price { get; set; }     // 限價時使用
        public int Quantity { get; set; }      // 委託張數
        public TimeInForce TIF { get; set; }
        public string SourceSmartOrderId { get; set; } // 來源智慧單 ID

        public override string ToString()
            => $"[ORDER] {OrderId} {Symbol} {Side} {PriceType}@{Price} x{Quantity} {TIF} (src:{SourceSmartOrderId})";
    }

    // ===== 回報 (來自王仁靖的回報模組) =====
    public class ExecutionReport
    {
        public string OrderId { get; set; }
        public string Symbol { get; set; }
        public Side Side { get; set; }
        public decimal FilledPrice { get; set; }  // 成交價
        public int FilledQuantity { get; set; }   // 成交數量
        public DateTime Time { get; set; }
        public bool IsFilled { get; set; }        // 是否成交

        public override string ToString()
            => $"[FILL] {OrderId} {Symbol} {Side} @{FilledPrice} x{FilledQuantity}";
    }
}
