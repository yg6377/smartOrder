using System;
using System.Threading;
using System.Threading.Tasks;

namespace SampleCodeTKU.SmartOrder
{
    /// <summary>
    /// 智慧單 Demo 情境
    /// 
    /// 報告時可用一個按鈕展示的整合 demo
    /// 在 Form1 加上 button8~11 並呼叫 SmartOrderDemo 的方法
    /// 
    /// 情境:
    ///   1. 觸價單: 2330(台積電), 觸發價>=625, 1張買進 → 行情上漲時自動發單
    ///   2. 移動停損單: 2330, 賣出, 移動點數=5tick → 追蹤高點後折返時發單
    ///   3. 當沖單: 2330, 立即買進 1張, 停利=630, 停損=619, 時間出清=13:05
    ///      → 進場成交 → 監控出場條件 → 停利達到時自動平倉
    /// </summary>
    public static class SmartOrderDemo
    {
        public static SmartOrderEngine Engine { get; private set; }
        public static MockBroker Broker { get; private set; }

        public static void Initialize(Action<string> logger)
        {
            // 只初始化一次
            if (Engine != null) return;

            Engine = new SmartOrderEngine();
            Engine.OnLog += logger;

            Broker = new MockBroker(Engine);
            Broker.OnLog += logger;

            Engine.Start();
        }

        // ===== Demo 1: 觸價單 =====
        public static void RunDemo_TouchPrice(Action<string> log)
        {
            Initialize(log);

            log("===== Demo: 觸價單 =====");
            var order = new TouchPriceOrder
            {
                Symbol = "2330",
                Side = Side.Buy,
                PriceType = PriceType.Limit,
                LimitPrice = 625m,
                Quantity = 1,
                TIF = TimeInForce.ROD,
                TriggerPrice = 625m,
                Direction = TriggerDirection.GreaterEqual
            };
            Engine.AddOrder(order);

            // 行情模擬: 622 → 623 → 624 → 625 (觸發!)
            Task.Run(async () =>
            {
                decimal[] prices = { 622m, 623m, 624m, 625m, 626m };
                foreach (var p in prices)
                {
                    await Task.Delay(500);
                    Engine.PushTick(new MarketTick
                    {
                        Symbol = "2330",
                        Price = p,
                        BidPrice = p - 0.5m,
                        AskPrice = p + 0.5m,
                        Volume = 1000,
                        Time = DateTime.Now
                    });
                }
            });
        }

        // ===== Demo 2: 移動停損單 =====
        public static void RunDemo_TrailingStop(Action<string> log)
        {
            Initialize(log);

            log("===== Demo: 移動停損單 =====");
            var order = new TrailingStopOrder
            {
                Symbol = "2330",
                Side = Side.Sell,            // 多頭部位平倉
                PriceType = PriceType.Market,
                Quantity = 1,
                TIF = TimeInForce.ROD,
                TrailingTicks = 5,            // 5 Tick
                TickSize = 0.5m               // 1 Tick = 0.5
            };
            Engine.AddOrder(order);

            // 行情: 100 → 103 (高點更新, 觸發價=98→100.5) → 100 (觸發價達到, 觸發!)
            // 預期: 100 開始 → 103 (觸發價 100.5) → 102 (跟漲不跟跌) → 100 → 觸發
            Task.Run(async () =>
            {
                decimal[] prices = { 100m, 101m, 102m, 103m, 102m, 101m, 100.5m, 100m };
                foreach (var p in prices)
                {
                    await Task.Delay(500);
                    Engine.PushTick(new MarketTick
                    {
                        Symbol = "2330",
                        Price = p,
                        BidPrice = p - 0.5m,
                        AskPrice = p + 0.5m,
                        Volume = 1000,
                        Time = DateTime.Now
                    });
                }
            });
        }

        // ===== Demo 2-B: 移動停損單 + ATR 動態移動點數結合 (鄭潤杰) =====
        // 展示 ATR 與 移動停損單的整合: 移動點數隨市場波動自動調整
        public static void RunDemo_TrailingStopWithATR(Action<string> log)
        {
            Initialize(log);

            log("===== Demo: 移動停損單 + ATR 動態結合 =====");
            log("策略: 市場波動劇烈時放大停損距離, 平穩時縮小");
            var order = new TrailingStopOrder
            {
                Symbol = "2330",
                Side = Side.Sell,
                PriceType = PriceType.Market,
                Quantity = 1,
                TIF = TimeInForce.ROD,
                TrailingTicks = 5,            // fallback: 行情不足時用
                TickSize = 0.5m,
                UseATR = true,                // ★ 啟用 ATR 動態移動點數
                ATRPeriod = 5,                // 5 期 ATR (Demo 用較短)
                ATRMultiplier = 1.5m          // ATR × 1.5 = 動態移動距離
            };
            Engine.AddOrder(order);

            // 行情: 開始平穩 → 中段波動劇烈 → 後段平穩
            // 預期: 中段波動時 ATR 放大 → 移動距離放大 → 不易被洗出場
            Task.Run(async () =>
            {
                decimal[] prices = {
                    100m, 100.5m, 101m, 100.5m, 101m,    // 平穩 (ATR 小)
                    103m, 99m, 104m, 98m, 105m,           // 劇烈震盪 (ATR 大)
                    104m, 103.5m, 103m, 102m, 100m        // 折返
                };
                foreach (var p in prices)
                {
                    await Task.Delay(500);
                    Engine.PushTick(new MarketTick
                    {
                        Symbol = "2330",
                        Price = p,
                        BidPrice = p - 0.5m,
                        AskPrice = p + 0.5m,
                        Volume = 1000,
                        Time = DateTime.Now
                    });
                    log($"[行情] price={p} | ATR={order.CurrentATR} | 觸發價={order.CurrentTriggerPrice}");
                }
            });
        }

        // ===== Demo 3: 當沖單 (最重要, 3分) =====
        public static void RunDemo_DayTrade(Action<string> log)
        {
            Initialize(log);

            log("===== Demo: 當沖單 =====");
            var order = new DayTradeOrder
            {
                Symbol = "2330",
                Side = Side.Buy,             // 買進進場
                PriceType = PriceType.Limit,
                LimitPrice = 623m,
                Quantity = 1,
                TIF = TimeInForce.ROD,
                EntryImmediately = true,     // 立即啟動
                UseTakeProfit = true,
                TakeProfitPrice = 630m,      // 停利 630
                UseStopLoss = true,
                StopLossPrice = 619m,        // 停損 619
                UseTimeExit = false          // Demo 中關閉時間出清
            };
            Engine.AddOrder(order);

            // 行情: 進場 → 626 → 628 → 630 (停利達到, 出場觸發!)
            Task.Run(async () =>
            {
                decimal[] prices = { 623m, 624m, 626m, 628m, 629m, 630m, 631m };
                foreach (var p in prices)
                {
                    await Task.Delay(700);
                    Engine.PushTick(new MarketTick
                    {
                        Symbol = "2330",
                        Price = p,
                        BidPrice = p - 0.5m,
                        AskPrice = p + 0.5m,
                        Volume = 1000,
                        Time = DateTime.Now
                    });
                }
            });
        }

        // ===== Demo 4: 全部情境依序執行 =====
        public static async void RunAllDemos(Action<string> log)
        {
            Initialize(log);
            log("########## 智慧單 全部 Demo 開始 ##########");

            RunDemo_TouchPrice(log);
            await Task.Delay(4000);

            RunDemo_TrailingStop(log);
            await Task.Delay(6000);

            RunDemo_DayTrade(log);
            await Task.Delay(6000);

            log("########## 智慧單 全部 Demo 結束 ##########");
        }
    }
}
