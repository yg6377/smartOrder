using System;
using System.Collections.Generic;
using System.Linq;

namespace SampleCodeTKU.SmartOrder
{
    public static class Indicators
    {
        // 1. SMA (傳回整條均線數列)
        public static List<decimal?> SMA(List<decimal> prices, int period)
        {
            var results = new List<decimal?>();
            for (int i = 0; i < prices.Count; i++)
            {
                if (i < period - 1)
                {
                    results.Add(null); // 資料不足
                }
                else
                {
                    decimal avg = prices.Skip(i - period + 1).Take(period).Average();
                    results.Add(avg);
                }
            }
            return results;
        }

        // 2. EMA (指數移動平均數列)
        public static List<decimal?> EMA(List<decimal> prices, int period)
        {
            var results = new List<decimal?>();
            if (prices.Count == 0) return results;

            decimal multiplier = 2.0m / (period + 1);
            decimal? currentEma = null;

            for (int i = 0; i < prices.Count; i++)
            {
                if (i < period - 1)
                {
                    results.Add(null);
                }
                else if (i == period - 1)
                {
                    currentEma = prices.Take(period).Average();
                    results.Add(currentEma);
                }
                else
                {
                    currentEma = (prices[i] - currentEma) * multiplier + currentEma;
                    results.Add(currentEma);
                }
            }
            return results;
        }

        // 3. MACD (回傳包含整條 DIF, DEA, OSC 的數列)
        public static (List<decimal?>, List<decimal?>, List<decimal?>) MACD(List<decimal> prices, int fast = 5, int slow = 13, int signal = 5)
        {
            var emaFast = EMA(prices, fast);
            var emaSlow = EMA(prices, slow);

            var difList = new List<decimal?>();
            for (int i = 0; i < prices.Count; i++)
            {
                if (emaFast[i] == null || emaSlow[i] == null)
                    difList.Add(null);
                else
                    difList.Add(emaFast[i] - emaSlow[i]);
            }

            // --- 優化點：不要直接把 null 轉成 0，這會讓 DEA 數值從一開始就被拉低 ---
            // 我們只抓出 DIF 不是 null 的部分來計算信號線 (DEA)
            var difValidOnly = difList.Where(d => d.HasValue).Select(d => d.Value).ToList();
            var deaValidOnly = EMA(difValidOnly, signal);

            var deaList = new List<decimal?>();
            int deaIndex = 0;

            for (int i = 0; i < prices.Count; i++)
            {
                if (difList[i] == null || deaIndex >= deaValidOnly.Count)
                {
                    deaList.Add(null);
                }
                else
                {
                    deaList.Add(deaValidOnly[deaIndex]);
                    deaIndex++;
                }
            }

            var oscList = new List<decimal?>();
            for (int i = 0; i < prices.Count; i++)
            {
                if (difList[i] == null || deaList[i] == null)
                    oscList.Add(null);
                else
                    oscList.Add(difList[i] - deaList[i]);
            }

            return (difList, deaList, oscList);
        }

        // 4. RSI (相對強弱指標數列)
        public static List<decimal?> RSI(List<decimal> prices, int period)
        {
            var results = new List<decimal?>();
            for (int i = 0; i < prices.Count; i++)
            {
                if (i < period)
                {
                    results.Add(null);
                    continue;
                }

                decimal avgGain = 0, avgLoss = 0;
                for (int j = i - period + 1; j <= i; j++)
                {
                    decimal diff = prices[j] - prices[j - 1];
                    if (diff >= 0) avgGain += diff;
                    else avgLoss -= diff;
                }

                if (avgLoss == 0) results.Add(100m);
                else
                {
                    decimal rs = (avgGain / period) / (avgLoss / period);
                    results.Add(100m - (100m / (1m + rs)));
                }
            }
            return results;
        }

        // 5. KD (修正：接收 List<decimal> highs, lows, closes 以符合回測呼叫)
        public static (List<decimal?>, List<decimal?>) KD(List<decimal> highs, List<decimal> lows, List<decimal> closes, int period = 9)
        {
            var kList = new List<decimal?>();
            var dList = new List<decimal?>();
            decimal lastK = 50m;
            decimal lastD = 50m;

            for (int i = 0; i < closes.Count; i++)
            {
                if (i < period - 1)
                {
                    kList.Add(null);
                    dList.Add(null);
                }
                else
                {
                    decimal high = highs.Skip(i - period + 1).Take(period).Max();
                    decimal low = lows.Skip(i - period + 1).Take(period).Min();
                    decimal close = closes[i];

                    decimal rsv = (high == low) ? 50m : (close - low) / (high - low) * 100m;
                    lastK = (2.0m / 3.0m * lastK) + (1.0m / 3.0m * rsv);
                    lastD = (2.0m / 3.0m * lastD) + (1.0m / 3.0m * lastK);
                    kList.Add(lastK);
                    dList.Add(lastD);
                }
            }
            return (kList, dList);
        }

        // 6. Bollinger Bands
        public static (List<decimal?>, List<decimal?>, List<decimal?>) BollingerBands(List<decimal> prices, int period, double deviation = 2)
        {
            var upper = new List<decimal?>();
            var mid = new List<decimal?>();
            var lower = new List<decimal?>();

            var smaList = SMA(prices, period);

            for (int i = 0; i < prices.Count; i++)
            {
                if (smaList[i] == null)
                {
                    upper.Add(null); mid.Add(null); lower.Add(null);
                }
                else
                {
                    decimal m = smaList[i].Value;
                    double sumOfSquares = (double)prices.Skip(i - period + 1).Take(period)
                                             .Select(p => Math.Pow((double)(p - m), 2)).Sum();
                    decimal sd = (decimal)Math.Sqrt(sumOfSquares / period);

                    mid.Add(m);
                    upper.Add(m + (decimal)deviation * sd);
                    lower.Add(m - (decimal)deviation * sd);
                }
            }
            return (upper, mid, lower);
        }

        // 7. ATR (Average True Range) - 平均真實波幅
        public static List<decimal?> ATR(List<decimal> highs, List<decimal> lows, List<decimal> closes, int period = 14)
        {
            var trList = new List<decimal>();
            var atrList = new List<decimal?>();

            for (int i = 0; i < closes.Count; i++)
            {
                if (i == 0)
                {
                    // 第一筆沒有昨日收盤價, TR = 高 - 低
                    trList.Add(highs[i] - lows[i]);
                }
                else
                {
                    decimal highLow = highs[i] - lows[i];
                    decimal highPrevClose = Math.Abs(highs[i] - closes[i - 1]);
                    decimal lowPrevClose = Math.Abs(lows[i] - closes[i - 1]);
                    decimal tr = Math.Max(highLow, Math.Max(highPrevClose, lowPrevClose));
                    trList.Add(tr);
                }

                if (i < period - 1)
                {
                    // 資料不足一個週期, 回傳 null
                    atrList.Add(null);
                }
                else
                {
                    // 計算 TR 的 N 期平均
                    decimal sumTR = trList.Skip(i - period + 1).Take(period).Sum();
                    atrList.Add(sumTR / period);
                }
            }
            return atrList;
        }
    }
}