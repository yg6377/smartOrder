using System;
using System.Collections.Generic;

namespace SampleCodeTKU.SmartOrder
{
    /// <summary>
    /// 移動停損單 (MST - Moving Stop)
    /// 
    /// 邏輯: 在停損的概念下加上追蹤市價的功能
    ///   - 當市價與觸發價拉大超過移動點數時, 更新觸發價
    ///   - 待市價折返至觸發價時依照委託條件送出委託單
    /// 
    /// 賣出 (賣出多頭部位): 觸發價 跟漲不跟跌
    ///   - 行情上漲 → 觸發價 = 行情 - 移動點數 跟著上升
    ///   - 行情下跌 → 觸發價維持不變
    ///   - 行情 <= 觸發價 → 觸發 (賣出)
    /// 
    /// 買進 (買進空頭部位): 觸發價 跟跌不跟漲
    ///   - 行情下跌 → 觸發價 = 行情 + 移動點數 跟著下降
    ///   - 行情上漲 → 觸發價維持不變
    ///   - 行情 >= 觸發價 → 觸發 (買進)
    /// 
    /// ===== ATR 動態結合 (鄭潤杰) =====
    /// 透過設定 UseATR = true, 可使移動點數隨市場波動 (ATR) 自動調整:
    ///   - 市場波動劇烈 (ATR 高) → 移動點數放大 → 避免過早被洗出場
    ///   - 市場波動平穩 (ATR 低) → 移動點數縮小 → 鎖定獲利更積極
    /// 動態移動距離 = ATR(period) × ATRMultiplier
    /// 行情累積足夠 (≥ ATRPeriod 筆) 後才啟用 ATR 計算, 否則 fallback 至 TrailingTicks
    /// 
    /// 收單時間: 9:00~13:25 (不開放預約單, 因需追蹤市價)
    /// 參考: PDF1 投影片 4 + PDF3 投影片 8
    /// </summary>
    public class TrailingStopOrder : ConditionalOrderBase
    {
        public decimal TrailingTicks { get; set; }     // 移動點數 (Tick 單位, 例: 5)
        public decimal TickSize { get; set; } = 0.05m; // 1 Tick 的價格 (台股預設 0.05)

        // ===== ATR 動態移動點數 設定 (新增) =====
        public bool UseATR { get; set; } = false;          // 是否啟用 ATR 動態計算
        public int ATRPeriod { get; set; } = 14;            // ATR 週期 (預設 14)
        public decimal ATRMultiplier { get; set; } = 2.0m;  // ATR 倍率 (預設 2 倍)

        // 動態狀態
        public decimal CurrentTriggerPrice { get; private set; }   // 目前觸發價 (持續更新)
        public decimal? ExtremePrice { get; private set; }          // 追蹤中最高價(賣出) 或最低價(買進)

        // ATR 計算用行情快取 (新增)
        private readonly List<decimal> _priceHighs = new List<decimal>();
        private readonly List<decimal> _priceLows = new List<decimal>();
        private readonly List<decimal> _priceCloses = new List<decimal>();
        public decimal? CurrentATR { get; private set; }    // 目前 ATR 值 (供觀察)

        // 移動距離計算: ATR 啟用且資料充足時用 ATR, 否則用 TrailingTicks
        private decimal TrailingDistance
        {
            get
            {
                if (UseATR && CurrentATR.HasValue)
                {
                    return CurrentATR.Value * ATRMultiplier;
                }
                return TrailingTicks * TickSize;
            }
        }

        public override string TypeName => "移動停損單";

        public override OrderRequest OnTick(MarketTick tick)
        {
            if (State != SmartOrderState.Pending) return null;
            if (tick.Symbol != Symbol) return null;

            decimal price = tick.Price;

            // ===== ATR 模式: 累積行情並計算 ATR (新增) =====
            if (UseATR)
            {
                // 使用 BidPrice/AskPrice 模擬 high/low (若無則用 price ±0.05)
                decimal high = tick.AskPrice > 0 ? tick.AskPrice : price + 0.05m;
                decimal low = tick.BidPrice > 0 ? tick.BidPrice : price - 0.05m;

                _priceHighs.Add(high);
                _priceLows.Add(low);
                _priceCloses.Add(price);

                // 資料足夠時計算 ATR (呼叫 indicators.cs 的 ATR 函數)
                if (_priceCloses.Count >= ATRPeriod)
                {
                    var atrList = Indicators.ATR(_priceHighs, _priceLows, _priceCloses, ATRPeriod);
                    CurrentATR = atrList[atrList.Count - 1];
                }
            }

            // 第一筆行情: 設定初始觸發價
            if (ExtremePrice == null)
            {
                ExtremePrice = price;
                if (Side == Side.Sell)
                {
                    // 賣出移動停損: 初始觸發價 = 目前價 - 移動點數
                    CurrentTriggerPrice = price - TrailingDistance;
                }
                else
                {
                    // 買進移動停損: 初始觸發價 = 目前價 + 移動點數
                    CurrentTriggerPrice = price + TrailingDistance;
                }
                return null;
            }

            // ===== 賣出 (多頭部位平倉): 跟漲不跟跌 =====
            if (Side == Side.Sell)
            {
                // 創新高: 觸發價往上拉
                if (price > ExtremePrice.Value)
                {
                    ExtremePrice = price;
                    CurrentTriggerPrice = price - TrailingDistance;
                }

                // 行情下跌至觸發價時觸發
                if (price <= CurrentTriggerPrice)
                {
                    State = SmartOrderState.Triggered;
                    return BuildOrderRequest(Side.Sell);
                }
            }
            // ===== 買進 (空頭部位平倉): 跟跌不跟漲 =====
            else // Side.Buy
            {
                // 創新低: 觸發價往下拉
                if (price < ExtremePrice.Value)
                {
                    ExtremePrice = price;
                    CurrentTriggerPrice = price + TrailingDistance;
                }

                // 行情反彈至觸發價時觸發
                if (price >= CurrentTriggerPrice)
                {
                    State = SmartOrderState.Triggered;
                    return BuildOrderRequest(Side.Buy);
                }
            }

            return null;
        }

        public override string ToString()
        {
            string distanceInfo = UseATR && CurrentATR.HasValue
                ? $"ATR動態:{CurrentATR.Value:F4}x{ATRMultiplier}"
                : $"固定:{TrailingTicks}tick";
            return $"[{TypeName} {Id}] {Symbol} {Side} {distanceInfo} 現觸發價:{CurrentTriggerPrice} 極值:{ExtremePrice} x{Quantity} [{State}]";
        }
    }
}
