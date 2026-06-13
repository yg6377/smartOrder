using SampleCodeTKU.SmartOrder;
using SKCOMLib;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SampleCodeTKU
{
    public partial class Form1 : Form
    {
        //登入與報價連線命名-Wen
        int m_nCode;
        SKCenterLib m_pSKCenter;
        SKQuoteLib m_SKQuote;

        //下單命名
        SKOrderLib m_SKOrder;
        string m_strUserID = "";
        Dictionary<string, SortedDictionary<DateTime, KLine>> m_KLineData;

        //處理登入結果訊息-Wen
        void OnLoginMessage(string strUserID, string strStatusCode, string strMessage)
        {
            if (strStatusCode == "0")//成功
            {
                richTextBox1.AppendText("[OnLoginMessage]登入成功!" + "\n");
                m_strUserID = strUserID;
            }
            else
            {
                richTextBox1.AppendText("[OnLoginMessage]登入失敗!狀態碼： " + strStatusCode + "錯誤訊息： " + strMessage + "\n");
            }
        }
        //監控報價連線狀態-Wen
        void m_SKQuoteLib_OnConnection(int nKind, int nCode)
        {
            // 使用 InvokeRequired 確保跨執行緒存取 UI 安全，避免網路狀態頻繁切換時當機
            if (this.InvokeRequired)
            {
                this.Invoke(new MethodInvoker(() => m_SKQuoteLib_OnConnection(nKind, nCode)));
                return;
            }

            try
            {
                string statusMsg = "";

                if (nKind == 3001)
                {
                    statusMsg = "[OnConnection]連線中(尚未完成連線): " + nKind;
                }
                else if (nKind == 3002)
                {
                    statusMsg = "[OnConnection]斷線: " + nKind;
                }
                else if (nKind == 3003)
                {
                    statusMsg = "[OnConnection]連線完成(下載完商品檔): " + nKind;
                }
                else if (nKind == 3033)//異常
                {
                    statusMsg = "[OnConnection]與報價主機發生異常斷線: " + nKind;
                }
                else
                {
                    statusMsg = "[OnConnection]連線狀態事件失敗: " + nKind;
                }

                // 確保 richTextBox1 不會因為網路狀態頻繁輸出而過載
                if (richTextBox1.Lines.Length > 1000) richTextBox1.Clear();

                richTextBox1.AppendText(statusMsg + "\n");

                // 自動捲動到底部
                richTextBox1.SelectionStart = richTextBox1.Text.Length;
                richTextBox1.ScrollToCaret();
            }
            catch (Exception ex)
            {
                // 捕捉可能的例外，避免因為 UI 元件已釋放(視窗關閉中)導致的崩潰
                System.Diagnostics.Debug.WriteLine("連線事件處理異常: " + ex.Message);
            }
        }
        //接收商品清單資料-Wen
        void m_SKQuoteLib_OnNotifyCommodityListWithTypeNo(short sMarketNo, string bstrStockListData)
        {
            if (string.IsNullOrWhiteSpace(bstrStockListData))
                return;


            // Split by %
            string[] parts = bstrStockListData.Split('%');

            if (parts.Length < 4)
                return;

            string marketId = parts[1].Trim();
            string categoryName = parts[2].Trim();
            string stockString = parts[3].Trim();

            // 顯示分類
            StockList.Items.Add($"[{marketId}] {categoryName}");

            // 股票清單
            string[] stocks = stockString.Split(';');

            foreach (string stock in stocks)
            {
                if (string.IsNullOrWhiteSpace(stock))
                    continue;

                string[] stockParts = stock.Split(',');

                if (stockParts.Length < 2)
                    continue;

                string code = stockParts[0].Trim();
                string name = stockParts[1].Trim();

                StockList.Items.Add($"    {code}  {name}");
            }
        }
        public class KLine
        {
            public string StockNo { get; set; }
            public DateTime Time { get; set; }
            public double Open { get; set; }
            public double High { get; set; }
            public double Low { get; set; }
            public double Close { get; set; }
            public double Volume { get; set; }
        }


        //智慧單命名
        public static ConcurrentQueue<string> DGVQueue = new ConcurrentQueue<string>();// DataGridView 訊息顯示佇列
        public static ManualResetEvent DGVQueueEvent = new ManualResetEvent(false);

        public Form1()
        {
            InitializeComponent();
            m_pSKCenter = new SKCenterLib();// 建立 SKCenterLib 物件，用來處理登入與帳號相關功能
            m_SKQuote = new SKQuoteLib();// 建立 SKQuoteLib 物件，用來處理報價連線與市場資料
            m_SKOrder = new SKOrderLib();// 建立 SKOrderLib 物件，用來處理下單功能-仁靖


            m_pSKCenter.OnLoginMessage += new _ISKCenterLibEvents_OnLoginMessageEventHandler(this.OnLoginMessage);
            // 註冊登入結果事件，當登入成功或失敗時會呼叫 OnLoginMessage
            m_SKQuote.OnConnection += new _ISKQuoteLibEvents_OnConnectionEventHandler(m_SKQuoteLib_OnConnection);
            // 註冊報價連線狀態事件，連線過程（連線中/完成/斷線）會觸發 m_SKQuoteLib_OnConnection
            m_SKQuote.OnNotifyCommodityListWithTypeNo += new _ISKQuoteLibEvents_OnNotifyCommodityListWithTypeNoEventHandler(m_SKQuoteLib_OnNotifyCommodityListWithTypeNo);
            // 註冊商品清單回傳事件，呼叫 RequestStockList 後會在這裡接收股票列表資料

            //下單事件註冊-仁靖
            m_SKOrder.OnSocketOrderReport += new _ISKOrderLibEvents_OnSocketOrderReportEventHandler(m_SKOrderLib_OnSocketOrderReport);
            m_SKOrder.OnSocketOrderFailed += new _ISKOrderLibEvents_OnSocketOrderFailedEventHandler(m_SKOrderLib_OnSocketOrderFailed);
            m_SKOrder.OnSocketFulfillReport += new _ISKOrderLibEvents_OnSocketFulfillReportEventHandler(m_SKOrderLib_OnSocketFulfillReport);
            m_SKOrder.OnSocketOrderHistoryReport += new _ISKOrderLibEvents_OnSocketOrderHistoryReportEventHandler(m_SKOrderLib_OnSocketOrderHistoryReport);

            //kline
            m_SKQuote.OnNotifyKLineData += new _ISKQuoteLibEvents_OnNotifyKLineDataEventHandler(m_SKQuoteLib_OnNotifyKLineData);
            m_KLineData = new Dictionary<string, SortedDictionary<DateTime, KLine>>();


        }
        //登入按鈕觸發-Wen
        private void button1Login_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 基本防呆
                if (string.IsNullOrWhiteSpace(textBox1LoginID.Text))
                {
                    MessageBox.Show("請輸入帳號");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox2Password.Text))
                {
                    MessageBox.Show("請輸入密碼");
                    return;
                }

                int nSeqId = 0;

                m_nCode = m_pSKCenter.SKCenterLib_SocketLogin(
                    ref nSeqId,
                    textBox1LoginID.Text.Trim().ToUpper(),
                    textBox2Password.Text.Trim()
                );

                if (m_nCode == 0)
                {
                    m_strUserID = textBox1LoginID.Text.Trim().ToUpper(); // 建議登入成功順便存
                    richTextBox1.AppendText("[SKCenterLib_SocketLogin] 呼叫登入成功\n");
                }
                else
                {
                    richTextBox1.AppendText(
                        "[SKCenterLib_SocketLogin] 呼叫登入函式失敗!錯誤代碼:" + m_nCode + "\n"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("登入發生未預期錯誤：" + ex.Message);

                richTextBox1.AppendText(
                    "[Exception][Login] 發生例外：" + ex.ToString() + "\n"
                );
            }
        }
        //開始報價連線-Wen
        private void buttonEnterMonitorLONG_Click_1(object sender, EventArgs e)
        {
            m_nCode = m_SKQuote.SKQuoteLib_EnterMonitorLONG();
            if (m_nCode == 0)
            {
                richTextBox1.AppendText(textBox1LoginID.Text.Trim() + "[SKQuoteLib_EnterMonitorLONG]呼叫連線函式成功" + "\n");
            }
            else
            {
                richTextBox1.AppendText(textBox1LoginID.Text.Trim() + "[SKQuoteLib_EnterMonitorLONG]呼叫連線函式失敗" + m_nCode + "\n");
            }
        }
        //請求股票清單-Wen
        private void RequestStockListBtn_Click_1(object sender, EventArgs e)
        {
            StockList.Items.Clear();
            if (!short.TryParse(MarketNo_txt.Text.Trim(), out short sMarketNo))
            {
                MessageBox.Show("市場代碼格式錯誤");
                return;
            }

            m_nCode = m_SKQuote.SKQuoteLib_RequestStockList(sMarketNo);
            richTextBox1.AppendText("[SKQuoteLib_RequestStockList]" + m_nCode + "\n");
        }
        //簡單移動平均線計算-Wen
        public static List<double?> CalculateSMA(List<double> prices, int period)
        {
            List<double?> sma = new List<double?>(prices.Count);

            if (prices == null || prices.Count == 0 || period <= 0)
                return sma;

            double sum = 0;

            for (int i = 0; i < prices.Count; i++)
            {
                double price = prices[i];
                sum += price;

                if (i >= period)
                {
                    sum -= prices[i - period];
                }

                if (i < period - 1)
                {
                    sma.Add(null);
                }
                else
                {
                    sma.Add(sum / period);
                }
            }

            return sma;
        }






        // 下單
        private void btnSendStockSocketOrder_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (m_strUserID == "")
                {
                    MessageBox.Show("請先登入");
                    return;
                }

                string strStockNo;
                int nBidAsk;
                string strPrice;
                int nQty;
                string strComment;

                if (txtStockNo.Text.Trim() == "")
                {
                    MessageBox.Show("請輸入商品代碼");
                    return;
                }
                strStockNo = txtStockNo.Text.Trim();

                if (boxBidAsk.SelectedIndex < 0)
                {
                    MessageBox.Show("請選擇買賣別");
                    return;
                }
                nBidAsk = boxBidAsk.SelectedIndex;

                double dPrice = 0.0;
                if (double.TryParse(txtPrice.Text.Trim(), out dPrice) == false)
                {
                    MessageBox.Show("委託價請輸入數字");
                    return;
                }
                strPrice = txtPrice.Text.Trim();

                if (int.TryParse(txtQty.Text.Trim(), out nQty) == false)
                {
                    MessageBox.Show("委託量請輸入數字");
                    return;
                }

                strComment = textbstrCommentOrder.Text;

                int nSeqId = 0;
                m_nCode = m_SKOrder.SendStockSocketOrder(
                    ref nSeqId,
                    m_strUserID,
                    strStockNo,
                    nBidAsk,
                    strPrice,
                    nQty,
                    strComment
                );

                if (m_nCode == 0)
                {
                    richTextBox1.AppendText("[SendStockSocketOrder]" + m_strUserID + " 呼叫下單函式\n");
                }
                else
                {
                    richTextBox1.AppendText("[SendStockSocketOrder]" + m_strUserID + " 呼叫下單函式失敗!錯誤代碼:" + m_nCode + "\n");
                }
            }
            catch (Exception ex)
            {
                // UI 不要直接炸掉
                MessageBox.Show("發生未預期錯誤：" + ex.Message);

                richTextBox1.AppendText(
                    "[Exception]" + m_strUserID + " 下單流程發生例外：" + ex.ToString() + "\n"
                );
            }
        }
        // 刪單
        private void btnSendStockSocketAlter_Click(object sender, EventArgs e)
        {
            if (m_strUserID == "")
            {
                MessageBox.Show("請先登入");
                return;
            }

            string strCancelSeqNo;
            string strComment;

            if (txtCancelSeqNo.Text.Trim() == "")
            {
                MessageBox.Show("請輸入序號");
                return;
            }
            strCancelSeqNo = txtCancelSeqNo.Text.Trim();

            strComment = textbstrCommentCancel.Text;

            int nSeqId = 0;
            m_nCode = m_SKOrder.SendStockSocketAlter(ref nSeqId, m_strUserID, strCancelSeqNo, strComment);

            if (m_nCode == 0)
            {
                richTextBox1.AppendText("[SendStockSocketAlter]" + m_strUserID + " 呼叫刪單函式" + "\n");
            }
            else
            {
                richTextBox1.AppendText("[SendStockSocketAlter]" + m_strUserID + " 呼叫刪單函式失敗!錯誤代碼:" + m_nCode + "\n");
            }
        }
        // 歷史委託查詢
        private void btnSocketOrderHistoryReport_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(m_strUserID))
            {
                MessageBox.Show("請先登入");
                return;
            }
            listMessage.Items.Clear();
            m_nCode = m_SKOrder.SocketOrderHistoryReport(m_strUserID);
            if (m_nCode == 0)
            {
                richTextBox1.AppendText("[SocketOrderHistoryReport]" + m_strUserID + " 呼叫今日下單查詢函式" + "\n");
            }
            else
            {
                richTextBox1.AppendText("[SocketOrderHistoryReport]" + m_strUserID + " 呼叫今日下單查詢函式失敗!錯誤代碼:" + m_nCode + "\n");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 啟動背景執行緒處理 DGV 訊息顯示
            Thread threadA1 = new Thread(new ThreadStart(this.GridViewMainControl));
            threadA1.IsBackground = true;
            threadA1.Start();
        }
        // 接收下單/刪單成功回報，並顯示於 listMessage
        void m_SKOrderLib_OnSocketOrderReport(int nSeqId, string bstrUserID, string bstrStockNo, int nSide, string bstrPrice, int nQty, string bstrClientOrderId, string bstrComment, int nStatus, string bstrCreateTime)
        {
            string strData = "[" + nSeqId + "]" + bstrUserID + "," + bstrStockNo + "," + nSide + "," + bstrPrice + "," + nQty + "," + bstrClientOrderId + "," + bstrComment + "," + nStatus + "," + bstrCreateTime;
            if (nStatus == 0)
            {
                strData = "[新單委託成功]" + strData;
            }
            else
            {
                strData = "[刪單委託成功]" + strData;
            }
            listMessage.Items.Add(strData);
        }
        // 接收委託失敗回報
        void m_SKOrderLib_OnSocketOrderFailed(int nSeqId, string bstrUserID, string bstrStatusCode, string bstrMessage)
        {
            string strData = "[" + nSeqId + "]" + bstrUserID + "," + bstrStatusCode + "," + bstrMessage;
            strData = "[委託失敗]" + strData;
            listMessage.Items.Add(strData);
        }
        // 接收成交回報資料
        void m_SKOrderLib_OnSocketFulfillReport(string bstrUserID, string bstrStockNo, int nSide, string bstrPrice, int nQty, string bstrClientOrderId, string bstrComment, string bstrCreateTime, string bstrDealTime)
        {
            string strData = "[" + bstrClientOrderId + "]" + bstrUserID + "," + bstrStockNo + "," + nSide + "," + bstrPrice + "," + nQty + "," + bstrClientOrderId + "," + bstrComment + "," + bstrCreateTime + "," + bstrDealTime;
            strData = "[成交]" + strData;
            listMessage.Items.Add(strData);
        }
        // 接收今日委託/刪單/成交歷史紀錄回報
        void m_SKOrderLib_OnSocketOrderHistoryReport(int nSeqId, string bstrUserID, string bstrStockNo, int nSide, string bstrPrice, int nQty, string bstrClientOrderId, string bstrComment, int nStatus, string bstrCreateTime)
        {
            string strData = "[" + nSeqId + "]" + bstrUserID + "," + bstrStockNo + "," + nSide + "," + bstrPrice + "," + nQty + "," + bstrClientOrderId + "," + bstrComment + "," + bstrCreateTime;
            if (nStatus == 0)
            {
                strData = "[今日新單紀錄]" + strData;
            }
            else if (nStatus == 1)
            {
                strData = "[今日刪單紀錄]" + strData;
            }
            else if (nStatus == 2)
            {
                strData = "[今日成交紀錄]" + strData;
            }
            else
            {
                strData = "[今日紀錄結尾]" + strData;
            }
            listMessage.Items.Add(strData);
        }
        // 接收 KLine 資料回報，並解析存入 klines 字典
        void m_SKQuoteLib_OnNotifyKLineData(string bstrStockNo, string bstrData)
        {
            listKLine.Items.Add("[OnNotifyKLineData]" + bstrData);
            KLine kline = ParseKLine(bstrStockNo, bstrData);
            if (kline == null)
                return;
            if (!m_KLineData.ContainsKey(bstrStockNo))
            {
                m_KLineData[bstrStockNo] = new SortedDictionary<DateTime, KLine>();
            }
            var dict = m_KLineData[bstrStockNo];
            dict[kline.Time] = kline; // 自動覆蓋重複
        }


        #region GridViewMain 畫面控制 GridViewMainControl()
        public void GridViewMainControl()
        {
            int MsgCount = 0; // 目前訊息筆數
            string strMessage;

            while (true)
            {
                if (Form1.DGVQueue.Count > 0)
                {
                    try
                    {
                        if (DGVQueue.TryDequeue(out strMessage))
                        {
                            MsgCount++;
                            object[] aryMessage = new object[] { MsgCount, DGV_MSG.Rows.Count, strMessage };
                            SetControlDataGridViewMain(aryMessage);
                        }
                    }
                    catch (Exception exc)
                    {

                    }
                }
                else
                {
                    DGVQueueEvent.Reset();
                    DGVQueueEvent.WaitOne();
                }
            }
        }

        delegate void SetDataGridViewMainCallback(object[] myMessage);
        public void SetControlDataGridViewMain(object[] myMessage)
        {
            try
            {
                // 跨執行緒委派
                if (DGV_MSG.InvokeRequired)
                {
                    SetDataGridViewMainCallback d = new SetDataGridViewMainCallback(SetControlDataGridViewMain);
                    this.Invoke(d, new object[] { myMessage });
                }
                else
                {
                    DGV_MSG.Rows.Add(new object[] { myMessage[0], myMessage[1], myMessage[2] });
                    DGV_MSG.ClearSelection();
                    DGV_MSG.Sort(DGV_MSG.Columns[0], System.ComponentModel.ListSortDirection.Descending); // 大到小排序
                }
            }
            catch (Exception exc)
            {

            }
        }
        #endregion

        // 提供其他模組呼叫的訊息新增方法
        public static void AddMessage(string message)
        {
            Form1.DGVQueue.Enqueue(message);
            if (!Form1.DGVQueueEvent.WaitOne(0))
            {
                Form1.DGVQueueEvent.Set();
            }
        }
        // 解析 KLine 資料字串，支援舊格式和新格式
        public static KLine ParseKLine(string stockNo, string data)
        {
            var parts = data.Split(',');
            if (parts.Length < 6)
                return null;
            DateTime time;
            double open, high, low, close, volume;
            if (parts[1].Contains(":"))
            {
                string dateStr = parts[0].Trim();
                string timeStr = parts[1].Trim();
                time = DateTime.Parse($"{dateStr} {timeStr}");
                open = ParsePrice(parts[2]);
                high = ParsePrice(parts[3]);
                low = ParsePrice(parts[4]);
                close = ParsePrice(parts[5]);
                volume = double.Parse(parts[6]);
            }
            else
            {
                time = DateTime.Parse(parts[0].Trim());
                open = ParsePrice(parts[1]);
                high = ParsePrice(parts[2]);
                low = ParsePrice(parts[3]);
                close = ParsePrice(parts[4]);
                volume = double.Parse(parts[5]);
            }
            return new KLine
            {
                StockNo = stockNo,
                Time = time,
                Open = open,
                High = high,
                Low = low,
                Close = close,
                Volume = volume
            };
        }
        // 解析價格字串kline
        private static double ParsePrice(string value)
        {
            value = value.Trim();
            double price = double.Parse(value);
            // 如果沒有小數點，可能是舊格式
            if (!value.Contains("."))
            {
                price /= 100.0;
            }
            return price;
        }



        // ===== 智慧單 Demo (鄭潤杰) =====

        private void button8_Click(object sender, EventArgs e)
        {
            #region 智慧單-1 觸價單
            DGV_MSG.Rows.Clear();
            SmartOrderDemo.RunDemo_TouchPrice(Form1.AddMessage);
            #endregion
        }

        private void button9_Click(object sender, EventArgs e)
        {
            #region 智慧單-2 移動停損單
            DGV_MSG.Rows.Clear();
            SmartOrderDemo.RunDemo_TrailingStop(Form1.AddMessage);
            #endregion
        }

        private void button10_Click(object sender, EventArgs e)
        {
            #region 智慧單-3 當沖單
            DGV_MSG.Rows.Clear();
            SmartOrderDemo.RunDemo_DayTrade(Form1.AddMessage);
            #endregion
        }

        private void button11_Click(object sender, EventArgs e)
        {
            #region 智慧單 全部Demo
            DGV_MSG.Rows.Clear();
            SmartOrderDemo.RunAllDemos(Form1.AddMessage);
            #endregion
        }

        // ===== 回測 Demo (劉居宸) =====
        private void button12_Click(object sender, EventArgs e)
        {
            DGV_MSG.Rows.Clear();

            // 確保這裡的路徑與 BacktesterDemo 的 namespace 一致
            SampleCodeTKU.SmartOrder.BacktesterDemo.RunDemo(
                msg => Form1.AddMessage(msg)
            );
        }

        // ===== 技術指標計算SMA-WEN=====
        private async void buttonCalculateSMA_Click(object sender, EventArgs e)
        {
            string stockNo = textBoxSMAStockNo.Text.Trim();

            // 檢查商品代號
            if (string.IsNullOrEmpty(stockNo))
            {
                MessageBox.Show("請輸入商品代號");
                return;
            }

            // 檢查 period 是否為整數
            if (!int.TryParse(textBoxSMAperiod.Text, out int period))
            {
                MessageBox.Show("請輸入正確的 SMA 週期");
                return;
            }

            // 檢查 period 合法
            if (period <= 0)
            {
                MessageBox.Show("SMA 週期必須大於 0");
                return;
            }

            // 檢查是否有該商品資料
            if (!m_KLineData.ContainsKey(stockNo))
            {
                MessageBox.Show($"沒有 {stockNo} 的K線資料");
                return;
            }

            var klines = m_KLineData[stockNo];

            if (klines == null || klines.Count == 0)
            {
                MessageBox.Show("K線資料為空");
                return;
            }

            // 檢查資料是否足夠
            if (klines.Count < period)
            {
                MessageBox.Show($"K線資料不足，目前只有 {klines.Count} 筆");
                return;
            }

            // 取得收盤價
            var closes = klines.Values.Select(x => x.Close).ToList();

            // 計算 SMA
            var sma = CalculateSMA(closes, period);

            richTextBoxSMA.Clear();

            var klineList = klines.Values.ToList();

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < sma.Count; i++)
            {
                if (sma[i] == null)
                    continue;

                int startIndex = i - period + 1;

                DateTime startTime = klineList[startIndex].Time;
                DateTime endTime = klineList[i].Time;

                double value = sma[i].Value;

                sb.AppendLine($"{startTime:yyyy/MM/dd HH:mm} ~ {endTime:yyyy/MM/dd HH:mm}  SMA({period}) = {value:F2}");
            }

            richTextBoxSMA.Text = sb.ToString();
        }
        // 歷史K線查詢-WEN
        private void btnKLineAMByDate_Click(object sender, EventArgs e)
        {
            try
            {
                listKLine.Items.Clear();

                // 防呆：K線類型
                if (boxKLine_ByDate.SelectedIndex < 0)
                {
                    MessageBox.Show("請選擇KLine類型");
                    return;
                }
                short sKLineType = (short)boxKLine_ByDate.SelectedIndex;

                // 防呆：輸出格式
                if (boxOutType_ByDate.SelectedIndex < 0)
                {
                    MessageBox.Show("請選擇輸出格式類型");
                    return;
                }
                short sOutType = (short)boxOutType_ByDate.SelectedIndex;

                // 分鐘數
                short sMinuteNumber = 0;
                if (!short.TryParse(txtMinuteNumber.Text.Trim(), out sMinuteNumber))
                {
                    sMinuteNumber = 0;
                }

                // 日期基本檢查（避免空值）
                if (string.IsNullOrWhiteSpace(txtKLine_ByDate.Text) ||
                    string.IsNullOrWhiteSpace(txtStartDate.Text) ||
                    string.IsNullOrWhiteSpace(txtEndDate.Text))
                {
                    MessageBox.Show("請輸入完整日期與商品代碼");
                    return;
                }

                m_nCode = m_SKQuote.SKQuoteLib_ReqKLineAMByDate(
                    txtKLine_ByDate.Text.Trim(),
                    sKLineType,
                    sOutType,
                    txtStartDate.Text.Trim(),
                    txtEndDate.Text.Trim(),
                    sMinuteNumber
                );

                if (m_nCode == 0)
                {
                    richTextBox1.AppendText(
                        "[SKQuoteLib_ReqKLineAMByDate] " + m_strUserID + " 呼叫歷史K線查詢成功\n"
                    );
                }
                else
                {
                    richTextBox1.AppendText(
                        "[SKQuoteLib_ReqKLineAMByDate] " + m_strUserID + " 呼叫失敗!錯誤代碼:" + m_nCode + "\n"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("K線查詢發生未預期錯誤：" + ex.Message);

                richTextBox1.AppendText(
                    "[Exception][KLineAMByDate] " + ex.ToString() + "\n"
                );
            }
        }
        //============ KD 指標計算 =============
        public class KDResult
        {
            public DateTime Time { get; set; }
            public double? RSV { get; set; }
            public double? K { get; set; }
            public double? D { get; set; }
            public string Signal { get; set; }
        }
        // KD 指標計算核心方法，接受 K 線資料和參數，回傳包含 RSV、K、D 和交易訊號的結果列表
        public List<KDResult> CalculateKD(List<KLine> klines, int rsvPeriod, int kPeriod, int dPeriod)
        {
            List<KDResult> results = new List<KDResult>();

            double prevK = 50;
            double prevD = 50;

            for (int i = 0; i < klines.Count; i++)
            {
                if (i < rsvPeriod - 1)
                {
                    results.Add(new KDResult
                    {
                        Time = klines[i].Time
                    });
                    continue;
                }

                var window = klines.Skip(i - rsvPeriod + 1).Take(rsvPeriod);

                double highest = window.Max(x => x.High);
                double lowest = window.Min(x => x.Low);
                double close = klines[i].Close;

                double rsv = (highest == lowest) ? 0 : (close - lowest) / (highest - lowest) * 100;

                // 可調整權重
                double k = ((kPeriod - 1.0) / kPeriod) * prevK + (1.0 / kPeriod) * rsv;
                double d = ((dPeriod - 1.0) / dPeriod) * prevD + (1.0 / dPeriod) * k;

                string signal = null;

                if (results.Count > 0)
                {
                    var prev = results.Last();

                    if (prev.K.HasValue && prev.D.HasValue)
                    {
                        if (prev.K < prev.D && k > d)
                            signal = "GoldenCross";
                        else if (prev.K > prev.D && k < d)
                            signal = "DeathCross";
                    }
                }

                results.Add(new KDResult
                {
                    Time = klines[i].Time,
                    RSV = rsv,
                    K = k,
                    D = d,
                    Signal = signal
                });

                prevK = k;
                prevD = d;
            }

            return results;
        }
        // KD 指標計算
        private void buttonCalculateKD_Click(object sender, EventArgs e)
        {
            string stockNo = textBoxKDStockNo.Text.Trim();

            if (string.IsNullOrEmpty(stockNo))
            {
                MessageBox.Show("請輸入商品代號");
                return;
            }

            if (!int.TryParse(textBoxRSVPeriod.Text, out int rsvPeriod) || rsvPeriod <= 0)
            {
                MessageBox.Show("請輸入正確的 RSV 期間");
                return;
            }

            if (!int.TryParse(textBoxK.Text, out int kPeriod) || kPeriod <= 0)
            {
                MessageBox.Show("請輸入正確的 K 平滑參數");
                return;
            }

            if (!int.TryParse(textBoxD.Text, out int dPeriod) || dPeriod <= 0)
            {
                MessageBox.Show("請輸入正確的 D 平滑參數");
                return;
            }

            if (!m_KLineData.ContainsKey(stockNo))
            {
                MessageBox.Show($"沒有 {stockNo} 的K線資料");
                return;
            }

            var klines = m_KLineData[stockNo].Values.ToList();

            if (klines.Count < rsvPeriod)
            {
                MessageBox.Show($"K線資料不足，至少需要 {rsvPeriod} 筆");
                return;
            }

            var results = CalculateKD(klines, rsvPeriod, kPeriod, dPeriod);

            StringBuilder sb = new StringBuilder();

            foreach (var r in results)
            {
                if (!r.K.HasValue) continue;

                sb.AppendLine($"{r.Time:yyyy/MM/dd}  RSV={r.RSV:F2}  K={r.K:F2}  D={r.D:F2}  {r.Signal}");
            }

            richTextBoxKD.Text = sb.ToString();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSMAperiod_TextChanged(object sender, EventArgs e)
        {

        }

        private void boxBidAsk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void textbstrCommentOrder_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}