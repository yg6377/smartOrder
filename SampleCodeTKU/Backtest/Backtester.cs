using System;
using System.Collections.Generic;
using System.Linq;

// 1. 確保所有相關類別都在同一個命名空間下
namespace SampleCodeTKU.SmartOrder
{
    // =====================================================
    // 進入點類別：供 UI (button12) 呼叫
    // =====================================================
    public static class BacktesterDemo
    {
        public static void RunDemo(Action<string> logAction)
        {
            // 模擬一些測試資料
            var history = new List<MarketTick>();
            DateTime startTime = DateTime.Now.AddDays(-1);
            for (int i = 0; i < 50; i++)
            {
                history.Add(new MarketTick
                {
                    Time = startTime.AddMinutes(i * 5),
                    Price = 100m + (decimal)(Math.Sin(i * 0.3) * 5)
                });
            }

            // 實例化回測器並執行
            var backtester = new SmartOrderBacktester(logAction);
            backtester.RunAllStrategies("測試商品", history);
        }
    }

    // =====================================================
    // 核心回測類別
    // =====================================================
    public class SmartOrderBacktester
    {
        public enum StrategyType
        {
            SMA, EMA, MACD, KD, RSI, BollingerBands, ATR
        }

        private readonly SmartOrderEngine _engine;
        private readonly List<ExecutionReport> _tradeHistory;
        private readonly Action<string> _log;
        private readonly BacktestBroker _backtestBroker;

        public SmartOrderBacktester(Action<string> log = null)
        {
            _log = log ?? Console.WriteLine;
            _tradeHistory = new List<ExecutionReport>();
            _engine = new SmartOrderEngine();
            _backtestBroker = new BacktestBroker(_engine, _tradeHistory);

            _engine.OnLog += msg => _log($"[BT-LOG] {msg}");
        }

        public void RunAllStrategies(string symbol, List<MarketTick> historyTicks)
        {
            var strategies = Enum.GetValues(typeof(StrategyType)).Cast<StrategyType>();

            foreach (var strategy in strategies)
            {
                _log("\n" + new string('=', 40));
                _log($"開始策略：{strategy}");
                RunTechnicalStrategy(symbol, historyTicks, strategy);
                _log($"結束策略：{strategy}\n" + new string('=', 40));
            }
        }

        public void RunTechnicalStrategy(string symbol, List<MarketTick> historyTicks, StrategyType strategyType)
        {
            _log($"======= 開始回測: {symbol} ({strategyType}) =======");

            var tickList = historyTicks.ToList();
            var closes = tickList.Select(x => x.Price).ToList();
            var highs = closes.Select(x => x + 2m).ToList();
            var lows = closes.Select(x => x - 2m).ToList();

            // 指標計算
            var sma = Indicators.SMA(closes, 5);
            var ema = Indicators.EMA(closes, 5);
            var macdRes = Indicators.MACD(closes);
            var kdRes = Indicators.KD(highs, lows, closes, 9);
            var rsi = Indicators.RSI(closes, 14);
            var bbands = Indicators.BollingerBands(closes, 20, 1.2);
            var atr = Indicators.ATR(highs, lows, closes, 14);
            // ATR 策略用: 計算 ATR 的平均值作為基準 (波動高低判斷)
            var atrValidValues = atr.Where(a => a.HasValue).Select(a => a.Value).ToList();
            decimal atrAverage = atrValidValues.Count > 0 ? atrValidValues.Average() : 0m;

            // 交易變數
            int position = 0;
            decimal totalCost = 0m;
            decimal cumulativeCost = 0m;
            decimal realizedPnL = 0m;
            decimal avgCost = 0m;
            const int contractSize = 1000;

            for (int i = 0; i < tickList.Count; i++)
            {
                decimal close = tickList[i].Price;
                bool isLastTick = (i == tickList.Count - 1);
                string action = "Hold";

                if (isLastTick)
                {
                    action = "ForceSell";
                }
                else
                {
                    // 策略信號判斷
                    if (strategyType == StrategyType.SMA && sma[i] != null)
                        action = close > sma[i].Value ? "Buy" : "Sell";
                    else if (strategyType == StrategyType.EMA && ema[i] != null)
                        action = close > ema[i].Value ? "Buy" : "Sell";
                    else if (strategyType == StrategyType.MACD && macdRes.Item1[i] != null && macdRes.Item2[i] != null)
                        action = macdRes.Item1[i].Value > macdRes.Item2[i].Value ? "Buy" : "Sell";
                    else if (strategyType == StrategyType.KD && kdRes.Item1[i] != null && kdRes.Item2[i] != null)
                        action = kdRes.Item1[i].Value > kdRes.Item2[i].Value ? "Buy" : "Sell";
                    else if (strategyType == StrategyType.RSI && rsi[i] != null)
                    {
                        if (rsi[i].Value < 40m) action = "Buy";
                        else if (rsi[i].Value > 60m) action = "Sell";
                    }
                    else if (strategyType == StrategyType.BollingerBands && bbands.Item1[i] != null && bbands.Item3[i] != null)
                    {
                        _log($"[DEBUG] 價格:{close:F2} | 上軌:{bbands.Item1[i]:F2} | 下軌:{bbands.Item3[i]:F2}");
                        if (close < bbands.Item3[i].Value) action = "Buy";
                        else if (close > bbands.Item1[i].Value) action = "Sell";
                    }
                    // ATR 策略: 波動率反向操作
                    //   - ATR < 平均: 市場穩定, 適合進場 (Buy)
                    //   - ATR > 平均: 波動劇烈, 風險高應退場 (Sell)
                    //   - 可結合移動停損單實現動態停損距離調整
                    else if (strategyType == StrategyType.ATR && atr[i] != null)
                    {
                        _log($"[DEBUG] 價格:{close:F2} | ATR:{atr[i]:F4} | ATR平均:{atrAverage:F4}");
                        if (atr[i].Value < atrAverage) action = "Buy";
                        else if (atr[i].Value > atrAverage) action = "Sell";
                    }
                }

                // 帳務運算
                if (action == "Buy")
                {
                    position++;
                    totalCost += close;
                    cumulativeCost += close;
                    avgCost = totalCost / position;
                }
                else if (action == "Sell" && position > 0)
                {
                    position--;
                    realizedPnL += (close - avgCost);
                    totalCost -= avgCost;
                    avgCost = position > 0 ? totalCost / position : 0m;
                }
                else if (action == "ForceSell" && position > 0)
                {
                    realizedPnL += (close - avgCost) * position;
                    position = 0;
                    totalCost = 0m;
                    avgCost = 0m;
                }

                decimal returnRate = cumulativeCost > 0 ? (realizedPnL / cumulativeCost) * 100 : 0m;
                _log($"{tickList[i].Time:HH:mm:ss} | Price:{close:F2} | {action} | 庫存:{position} | 損益:{realizedPnL * contractSize:N0} | {returnRate:F2}%");
            }
        }

        private class BacktestBroker
        {
            private readonly SmartOrderEngine _engine;
            private readonly List<ExecutionReport> _history;
            public decimal CurrentPrice { get; set; }

            public BacktestBroker(SmartOrderEngine engine, List<ExecutionReport> history)
            {
                _engine = engine;
                _history = history;
                _engine.OnOrderRequest += HandleBacktestRequest;
            }

            private void HandleBacktestRequest(OrderRequest req)
            {
                var report = new ExecutionReport
                {
                    OrderId = req.OrderId,
                    Symbol = req.Symbol,
                    Side = req.Side,
                    FilledPrice = req.Price,
                    FilledQuantity = req.Quantity,
                    Time = DateTime.Now,
                    IsFilled = true
                };
                _history.Add(report);
                _engine.PushExecutionReport(report);
            }
        }
    }
}