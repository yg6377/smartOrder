namespace SampleCodeTKU
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.DGV_MSG = new System.Windows.Forms.DataGridView();
            this.SEQ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSeqno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MSG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1LoginID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2Password = new System.Windows.Forms.TextBox();
            this.button1Login = new System.Windows.Forms.Button();
            this.buttonEnterMonitorLONG = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.StockList = new System.Windows.Forms.ListBox();
            this.RequestStockListBtn = new System.Windows.Forms.Button();
            this.MarketNo_txt = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textbstrCommentOrder = new System.Windows.Forms.TextBox();
            this.btnSendStockSocketOrder = new System.Windows.Forms.Button();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.boxBidAsk = new System.Windows.Forms.ComboBox();
            this.txtStockNo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.textbstrCommentCancel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnSendStockSocketAlter = new System.Windows.Forms.Button();
            this.txtCancelSeqNo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.listMessage = new System.Windows.Forms.ListBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.richTextBoxSMA = new System.Windows.Forms.RichTextBox();
            this.buttonCalculateSMA = new System.Windows.Forms.Button();
            this.textBoxSMAperiod = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxSMAStockNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.btnSocketOrderHistoryReport = new System.Windows.Forms.Button();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.buttonClearKlineData = new System.Windows.Forms.Button();
            this.boxOutType_ByDate = new System.Windows.Forms.ComboBox();
            this.boxKLine_ByDate = new System.Windows.Forms.ComboBox();
            this.txtKLine_ByDate = new System.Windows.Forms.TextBox();
            this.txtMinuteNumber = new System.Windows.Forms.TextBox();
            this.label59 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.btnKLineAMByDate = new System.Windows.Forms.Button();
            this.txtEndDate = new System.Windows.Forms.TextBox();
            this.txtStartDate = new System.Windows.Forms.TextBox();
            this.listKLine = new System.Windows.Forms.ListBox();
            this.groupBox14 = new System.Windows.Forms.GroupBox();
            this.textBoxD = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.textBoxK = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.richTextBoxKD = new System.Windows.Forms.RichTextBox();
            this.buttonCalculateKD = new System.Windows.Forms.Button();
            this.textBoxRSVPeriod = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.textBoxKDStockNo = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_MSG)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.groupBox14.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGV_MSG
            // 
            this.DGV_MSG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_MSG.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SEQ,
            this.ColSeqno,
            this.MSG});
            this.DGV_MSG.Location = new System.Drawing.Point(0, 132);
            this.DGV_MSG.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DGV_MSG.Name = "DGV_MSG";
            this.DGV_MSG.ReadOnly = true;
            this.DGV_MSG.RowHeadersWidth = 51;
            this.DGV_MSG.RowTemplate.Height = 24;
            this.DGV_MSG.Size = new System.Drawing.Size(1173, 368);
            this.DGV_MSG.TabIndex = 66;
            // 
            // SEQ
            // 
            this.SEQ.HeaderText = "SEQ";
            this.SEQ.MinimumWidth = 6;
            this.SEQ.Name = "SEQ";
            this.SEQ.ReadOnly = true;
            this.SEQ.Visible = false;
            this.SEQ.Width = 125;
            // 
            // ColSeqno
            // 
            this.ColSeqno.HeaderText = "訊息序號";
            this.ColSeqno.MinimumWidth = 6;
            this.ColSeqno.Name = "ColSeqno";
            this.ColSeqno.ReadOnly = true;
            this.ColSeqno.Width = 80;
            // 
            // MSG
            // 
            this.MSG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MSG.HeaderText = "訊息";
            this.MSG.MinimumWidth = 6;
            this.MSG.Name = "MSG";
            this.MSG.ReadOnly = true;
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.button8.Location = new System.Drawing.Point(0, 41);
            this.button8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(217, 60);
            this.button8.TabIndex = 74;
            this.button8.Text = "智慧單-1 觸價單";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.button9.Location = new System.Drawing.Point(240, 41);
            this.button9.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(242, 60);
            this.button9.TabIndex = 75;
            this.button9.Text = "智慧單-2 移動停損單";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button10
            // 
            this.button10.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.button10.Location = new System.Drawing.Point(505, 41);
            this.button10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(195, 60);
            this.button10.TabIndex = 76;
            this.button10.Text = "智慧單-3 當沖單";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button11
            // 
            this.button11.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.button11.Location = new System.Drawing.Point(728, 41);
            this.button11.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(212, 60);
            this.button11.TabIndex = 77;
            this.button11.Text = "智慧單 全部 Demo";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.button12.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.button12.Location = new System.Drawing.Point(964, 41);
            this.button12.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(184, 60);
            this.button12.TabIndex = 78;
            this.button12.Text = "回測 Demo";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.DGV_MSG);
            this.groupBox1.Controls.Add(this.button12);
            this.groupBox1.Controls.Add(this.button8);
            this.groupBox1.Controls.Add(this.button11);
            this.groupBox1.Controls.Add(this.button9);
            this.groupBox1.Controls.Add(this.button10);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(18, 397);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1197, 520);
            this.groupBox1.TabIndex = 79;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "智慧單 模組 Demo (鄭潤杰)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(10, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 25);
            this.label1.TabIndex = 80;
            this.label1.Text = "登入ID";
            // 
            // textBox1LoginID
            // 
            this.textBox1LoginID.Location = new System.Drawing.Point(15, 71);
            this.textBox1LoginID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox1LoginID.Name = "textBox1LoginID";
            this.textBox1LoginID.Size = new System.Drawing.Size(148, 38);
            this.textBox1LoginID.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(192, 36);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 25);
            this.label2.TabIndex = 82;
            this.label2.Text = "密碼";
            // 
            // textBox2Password
            // 
            this.textBox2Password.Location = new System.Drawing.Point(198, 71);
            this.textBox2Password.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox2Password.Name = "textBox2Password";
            this.textBox2Password.PasswordChar = '*';
            this.textBox2Password.Size = new System.Drawing.Size(148, 38);
            this.textBox2Password.TabIndex = 83;
            // 
            // button1Login
            // 
            this.button1Login.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1Login.Location = new System.Drawing.Point(382, 71);
            this.button1Login.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1Login.Name = "button1Login";
            this.button1Login.Size = new System.Drawing.Size(112, 42);
            this.button1Login.TabIndex = 84;
            this.button1Login.Text = "登入";
            this.button1Login.UseVisualStyleBackColor = true;
            this.button1Login.Click += new System.EventHandler(this.button1Login_Click_1);
            // 
            // buttonEnterMonitorLONG
            // 
            this.buttonEnterMonitorLONG.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonEnterMonitorLONG.Location = new System.Drawing.Point(505, 71);
            this.buttonEnterMonitorLONG.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonEnterMonitorLONG.Name = "buttonEnterMonitorLONG";
            this.buttonEnterMonitorLONG.Size = new System.Drawing.Size(112, 42);
            this.buttonEnterMonitorLONG.TabIndex = 85;
            this.buttonEnterMonitorLONG.Text = "連線";
            this.buttonEnterMonitorLONG.UseVisualStyleBackColor = true;
            this.buttonEnterMonitorLONG.Click += new System.EventHandler(this.buttonEnterMonitorLONG_Click_1);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(198, 125);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(427, 220);
            this.richTextBox1.TabIndex = 86;
            this.richTextBox1.Text = "";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.richTextBox1);
            this.groupBox2.Controls.Add(this.textBox1LoginID);
            this.groupBox2.Controls.Add(this.buttonEnterMonitorLONG);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.button1Login);
            this.groupBox2.Controls.Add(this.textBox2Password);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(18, 18);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(659, 355);
            this.groupBox2.TabIndex = 87;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "登入介面";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.StockList);
            this.groupBox3.Controls.Add(this.RequestStockListBtn);
            this.groupBox3.Controls.Add(this.MarketNo_txt);
            this.groupBox3.Controls.Add(this.label42);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox3.Location = new System.Drawing.Point(701, 18);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Size = new System.Drawing.Size(693, 354);
            this.groupBox3.TabIndex = 88;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "行情處理";
            // 
            // StockList
            // 
            this.StockList.FormattingEnabled = true;
            this.StockList.HorizontalScrollbar = true;
            this.StockList.ItemHeight = 30;
            this.StockList.Location = new System.Drawing.Point(0, 125);
            this.StockList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.StockList.Name = "StockList";
            this.StockList.ScrollAlwaysVisible = true;
            this.StockList.Size = new System.Drawing.Size(723, 244);
            this.StockList.TabIndex = 89;
            // 
            // RequestStockListBtn
            // 
            this.RequestStockListBtn.Location = new System.Drawing.Point(231, 36);
            this.RequestStockListBtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RequestStockListBtn.Name = "RequestStockListBtn";
            this.RequestStockListBtn.Size = new System.Drawing.Size(234, 38);
            this.RequestStockListBtn.TabIndex = 89;
            this.RequestStockListBtn.Text = "RequestStockList";
            this.RequestStockListBtn.UseVisualStyleBackColor = true;
            this.RequestStockListBtn.Click += new System.EventHandler(this.RequestStockListBtn_Click_1);
            // 
            // MarketNo_txt
            // 
            this.MarketNo_txt.Location = new System.Drawing.Point(147, 36);
            this.MarketNo_txt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MarketNo_txt.Name = "MarketNo_txt";
            this.MarketNo_txt.Size = new System.Drawing.Size(58, 38);
            this.MarketNo_txt.TabIndex = 90;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(9, 36);
            this.label42.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(130, 30);
            this.label42.TabIndex = 89;
            this.label42.Text = "MarketNo";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.label4);
            this.groupBox7.Controls.Add(this.textbstrCommentOrder);
            this.groupBox7.Controls.Add(this.btnSendStockSocketOrder);
            this.groupBox7.Controls.Add(this.txtQty);
            this.groupBox7.Controls.Add(this.txtPrice);
            this.groupBox7.Controls.Add(this.boxBidAsk);
            this.groupBox7.Controls.Add(this.txtStockNo);
            this.groupBox7.Controls.Add(this.label6);
            this.groupBox7.Controls.Add(this.label5);
            this.groupBox7.Controls.Add(this.label9);
            this.groupBox7.Controls.Add(this.label10);
            this.groupBox7.Location = new System.Drawing.Point(18, 926);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox7.Size = new System.Drawing.Size(926, 120);
            this.groupBox7.TabIndex = 90;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "證券新單";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(471, 35);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 18);
            this.label4.TabIndex = 10;
            this.label4.Text = "自定義欄位";
            // 
            // textbstrCommentOrder
            // 
            this.textbstrCommentOrder.Location = new System.Drawing.Point(474, 64);
            this.textbstrCommentOrder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textbstrCommentOrder.Name = "textbstrCommentOrder";
            this.textbstrCommentOrder.Size = new System.Drawing.Size(72, 29);
            this.textbstrCommentOrder.TabIndex = 9;
            this.textbstrCommentOrder.TextChanged += new System.EventHandler(this.textbstrCommentOrder_TextChanged);
            // 
            // btnSendStockSocketOrder
            // 
            this.btnSendStockSocketOrder.Location = new System.Drawing.Point(557, 58);
            this.btnSendStockSocketOrder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSendStockSocketOrder.Name = "btnSendStockSocketOrder";
            this.btnSendStockSocketOrder.Size = new System.Drawing.Size(228, 36);
            this.btnSendStockSocketOrder.TabIndex = 8;
            this.btnSendStockSocketOrder.Text = "SendStockSocketOrder";
            this.btnSendStockSocketOrder.UseVisualStyleBackColor = true;
            this.btnSendStockSocketOrder.Click += new System.EventHandler(this.btnSendStockSocketOrder_Click_1);
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(367, 64);
            this.txtQty.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(72, 29);
            this.txtQty.TabIndex = 6;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(230, 64);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(109, 29);
            this.txtPrice.TabIndex = 5;
            this.txtPrice.TextChanged += new System.EventHandler(this.txtPrice_TextChanged);
            // 
            // boxBidAsk
            // 
            this.boxBidAsk.FormattingEnabled = true;
            this.boxBidAsk.Items.AddRange(new object[] {
            "買",
            "賣"});
            this.boxBidAsk.Location = new System.Drawing.Point(130, 67);
            this.boxBidAsk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.boxBidAsk.Name = "boxBidAsk";
            this.boxBidAsk.Size = new System.Drawing.Size(72, 26);
            this.boxBidAsk.TabIndex = 2;
            this.boxBidAsk.SelectedIndexChanged += new System.EventHandler(this.boxBidAsk_SelectedIndexChanged);
            // 
            // txtStockNo
            // 
            this.txtStockNo.Location = new System.Drawing.Point(28, 67);
            this.txtStockNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtStockNo.MaxLength = 8;
            this.txtStockNo.Name = "txtStockNo";
            this.txtStockNo.Size = new System.Drawing.Size(94, 29);
            this.txtStockNo.TabIndex = 1;
            this.txtStockNo.Text = "6005";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(364, 35);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "委託量";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(228, 35);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "委託價";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(132, 35);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 18);
            this.label9.TabIndex = 1;
            this.label9.Text = "買賣別";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(28, 35);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 18);
            this.label10.TabIndex = 0;
            this.label10.Text = "商品代碼";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.textbstrCommentCancel);
            this.groupBox6.Controls.Add(this.label7);
            this.groupBox6.Controls.Add(this.btnSendStockSocketAlter);
            this.groupBox6.Controls.Add(this.txtCancelSeqNo);
            this.groupBox6.Controls.Add(this.label8);
            this.groupBox6.Location = new System.Drawing.Point(18, 1056);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox6.Size = new System.Drawing.Size(926, 62);
            this.groupBox6.TabIndex = 35;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "證券刪單";
            // 
            // textbstrCommentCancel
            // 
            this.textbstrCommentCancel.Location = new System.Drawing.Point(474, 17);
            this.textbstrCommentCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textbstrCommentCancel.Name = "textbstrCommentCancel";
            this.textbstrCommentCancel.Size = new System.Drawing.Size(72, 29);
            this.textbstrCommentCancel.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(364, 25);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 18);
            this.label7.TabIndex = 11;
            this.label7.Text = "自定義欄位";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // btnSendStockSocketAlter
            // 
            this.btnSendStockSocketAlter.Location = new System.Drawing.Point(557, 17);
            this.btnSendStockSocketAlter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSendStockSocketAlter.Name = "btnSendStockSocketAlter";
            this.btnSendStockSocketAlter.Size = new System.Drawing.Size(228, 26);
            this.btnSendStockSocketAlter.TabIndex = 5;
            this.btnSendStockSocketAlter.Text = "SendStockSocketAlter";
            this.btnSendStockSocketAlter.UseVisualStyleBackColor = true;
            this.btnSendStockSocketAlter.Click += new System.EventHandler(this.btnSendStockSocketAlter_Click);
            // 
            // txtCancelSeqNo
            // 
            this.txtCancelSeqNo.Location = new System.Drawing.Point(118, 18);
            this.txtCancelSeqNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCancelSeqNo.Name = "txtCancelSeqNo";
            this.txtCancelSeqNo.Size = new System.Drawing.Size(221, 29);
            this.txtCancelSeqNo.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 25);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 18);
            this.label8.TabIndex = 3;
            this.label8.Text = "委託序號";
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.listMessage);
            this.groupBox9.Location = new System.Drawing.Point(982, 937);
            this.groupBox9.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox9.Size = new System.Drawing.Size(609, 266);
            this.groupBox9.TabIndex = 91;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "回報";
            // 
            // listMessage
            // 
            this.listMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listMessage.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listMessage.FormattingEnabled = true;
            this.listMessage.HorizontalExtent = 20000;
            this.listMessage.HorizontalScrollbar = true;
            this.listMessage.ItemHeight = 25;
            this.listMessage.Location = new System.Drawing.Point(8, 24);
            this.listMessage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listMessage.Name = "listMessage";
            this.listMessage.ScrollAlwaysVisible = true;
            this.listMessage.Size = new System.Drawing.Size(590, 204);
            this.listMessage.TabIndex = 13;
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.richTextBoxSMA);
            this.groupBox11.Controls.Add(this.buttonCalculateSMA);
            this.groupBox11.Controls.Add(this.textBoxSMAperiod);
            this.groupBox11.Controls.Add(this.label11);
            this.groupBox11.Controls.Add(this.textBoxSMAStockNo);
            this.groupBox11.Controls.Add(this.label3);
            this.groupBox11.Location = new System.Drawing.Point(1420, 18);
            this.groupBox11.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox11.Size = new System.Drawing.Size(704, 345);
            this.groupBox11.TabIndex = 92;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "簡單移動平均線計算";
            // 
            // richTextBoxSMA
            // 
            this.richTextBoxSMA.Location = new System.Drawing.Point(0, 125);
            this.richTextBoxSMA.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBoxSMA.Name = "richTextBoxSMA";
            this.richTextBoxSMA.Size = new System.Drawing.Size(635, 220);
            this.richTextBoxSMA.TabIndex = 37;
            this.richTextBoxSMA.Text = "";
            // 
            // buttonCalculateSMA
            // 
            this.buttonCalculateSMA.Location = new System.Drawing.Point(261, 66);
            this.buttonCalculateSMA.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonCalculateSMA.Name = "buttonCalculateSMA";
            this.buttonCalculateSMA.Size = new System.Drawing.Size(307, 28);
            this.buttonCalculateSMA.TabIndex = 36;
            this.buttonCalculateSMA.Text = "CalculateSMA";
            this.buttonCalculateSMA.UseVisualStyleBackColor = true;
            this.buttonCalculateSMA.Click += new System.EventHandler(this.buttonCalculateSMA_Click);
            // 
            // textBoxSMAperiod
            // 
            this.textBoxSMAperiod.Location = new System.Drawing.Point(118, 66);
            this.textBoxSMAperiod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxSMAperiod.Name = "textBoxSMAperiod";
            this.textBoxSMAperiod.Size = new System.Drawing.Size(103, 29);
            this.textBoxSMAperiod.TabIndex = 35;
            this.textBoxSMAperiod.Text = "5";
            this.textBoxSMAperiod.TextChanged += new System.EventHandler(this.textBoxSMAperiod_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(115, 36);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(116, 18);
            this.label11.TabIndex = 34;
            this.label11.Text = "指定幾日均線";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // textBoxSMAStockNo
            // 
            this.textBoxSMAStockNo.Location = new System.Drawing.Point(12, 65);
            this.textBoxSMAStockNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxSMAStockNo.Name = "textBoxSMAStockNo";
            this.textBoxSMAStockNo.Size = new System.Drawing.Size(77, 29);
            this.textBoxSMAStockNo.TabIndex = 33;
            this.textBoxSMAStockNo.Text = "6005";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 36);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 18);
            this.label3.TabIndex = 32;
            this.label3.Text = "商品代號";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.btnSocketOrderHistoryReport);
            this.groupBox8.Location = new System.Drawing.Point(18, 1128);
            this.groupBox8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox8.Size = new System.Drawing.Size(926, 62);
            this.groupBox8.TabIndex = 79;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "今日下單紀錄查詢";
            // 
            // btnSocketOrderHistoryReport
            // 
            this.btnSocketOrderHistoryReport.Location = new System.Drawing.Point(12, 19);
            this.btnSocketOrderHistoryReport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSocketOrderHistoryReport.Name = "btnSocketOrderHistoryReport";
            this.btnSocketOrderHistoryReport.Size = new System.Drawing.Size(267, 35);
            this.btnSocketOrderHistoryReport.TabIndex = 5;
            this.btnSocketOrderHistoryReport.Text = "查詢";
            this.btnSocketOrderHistoryReport.UseVisualStyleBackColor = true;
            this.btnSocketOrderHistoryReport.Click += new System.EventHandler(this.btnSocketOrderHistoryReport_Click_1);
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.buttonClearKlineData);
            this.groupBox10.Controls.Add(this.boxOutType_ByDate);
            this.groupBox10.Controls.Add(this.boxKLine_ByDate);
            this.groupBox10.Controls.Add(this.txtKLine_ByDate);
            this.groupBox10.Controls.Add(this.txtMinuteNumber);
            this.groupBox10.Controls.Add(this.label59);
            this.groupBox10.Controls.Add(this.label47);
            this.groupBox10.Controls.Add(this.label46);
            this.groupBox10.Controls.Add(this.btnKLineAMByDate);
            this.groupBox10.Controls.Add(this.txtEndDate);
            this.groupBox10.Controls.Add(this.txtStartDate);
            this.groupBox10.Controls.Add(this.listKLine);
            this.groupBox10.Location = new System.Drawing.Point(1224, 382);
            this.groupBox10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox10.Size = new System.Drawing.Size(933, 415);
            this.groupBox10.TabIndex = 93;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "歷史K線";
            // 
            // buttonClearKlineData
            // 
            this.buttonClearKlineData.Location = new System.Drawing.Point(441, 115);
            this.buttonClearKlineData.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonClearKlineData.Name = "buttonClearKlineData";
            this.buttonClearKlineData.Size = new System.Drawing.Size(155, 35);
            this.buttonClearKlineData.TabIndex = 38;
            this.buttonClearKlineData.Text = "手動清除K線資料";
            this.buttonClearKlineData.UseVisualStyleBackColor = true;
            // 
            // boxOutType_ByDate
            // 
            this.boxOutType_ByDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.boxOutType_ByDate.FormattingEnabled = true;
            this.boxOutType_ByDate.Items.AddRange(new object[] {
            "0 = 舊版輸出格式",
            "1 = 新版輸出格式"});
            this.boxOutType_ByDate.Location = new System.Drawing.Point(132, 72);
            this.boxOutType_ByDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.boxOutType_ByDate.Name = "boxOutType_ByDate";
            this.boxOutType_ByDate.Size = new System.Drawing.Size(295, 26);
            this.boxOutType_ByDate.TabIndex = 34;
            // 
            // boxKLine_ByDate
            // 
            this.boxKLine_ByDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.boxKLine_ByDate.FormattingEnabled = true;
            this.boxKLine_ByDate.Items.AddRange(new object[] {
            "0 = 分鐘線",
            "1(無)",
            "2(無)",
            "3(無)",
            "4 = 日線",
            "5 = 週線",
            "6 = 月線"});
            this.boxKLine_ByDate.Location = new System.Drawing.Point(132, 26);
            this.boxKLine_ByDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.boxKLine_ByDate.Name = "boxKLine_ByDate";
            this.boxKLine_ByDate.Size = new System.Drawing.Size(295, 26);
            this.boxKLine_ByDate.TabIndex = 33;
            // 
            // txtKLine_ByDate
            // 
            this.txtKLine_ByDate.Location = new System.Drawing.Point(31, 69);
            this.txtKLine_ByDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtKLine_ByDate.Name = "txtKLine_ByDate";
            this.txtKLine_ByDate.Size = new System.Drawing.Size(93, 29);
            this.txtKLine_ByDate.TabIndex = 32;
            this.txtKLine_ByDate.Text = "6005";
            // 
            // txtMinuteNumber
            // 
            this.txtMinuteNumber.Location = new System.Drawing.Point(442, 66);
            this.txtMinuteNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMinuteNumber.Name = "txtMinuteNumber";
            this.txtMinuteNumber.Size = new System.Drawing.Size(103, 29);
            this.txtMinuteNumber.TabIndex = 31;
            this.txtMinuteNumber.Text = "5";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(438, 26);
            this.label59.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(208, 18);
            this.label59.TabIndex = 30;
            this.label59.Text = "MinuteNumber(指定幾分K)";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(657, 72);
            this.label47.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(67, 18);
            this.label47.TabIndex = 29;
            this.label47.Text = "EndDate";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(657, 26);
            this.label46.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(74, 18);
            this.label46.TabIndex = 28;
            this.label46.Text = "StartDate";
            // 
            // btnKLineAMByDate
            // 
            this.btnKLineAMByDate.Location = new System.Drawing.Point(660, 115);
            this.btnKLineAMByDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnKLineAMByDate.Name = "btnKLineAMByDate";
            this.btnKLineAMByDate.Size = new System.Drawing.Size(251, 33);
            this.btnKLineAMByDate.TabIndex = 27;
            this.btnKLineAMByDate.Text = "SKQuoteLib_ReqKLineAMByDate";
            this.btnKLineAMByDate.UseVisualStyleBackColor = true;
            this.btnKLineAMByDate.Click += new System.EventHandler(this.btnKLineAMByDate_Click);
            // 
            // txtEndDate
            // 
            this.txtEndDate.Location = new System.Drawing.Point(756, 67);
            this.txtEndDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEndDate.Name = "txtEndDate";
            this.txtEndDate.Size = new System.Drawing.Size(148, 29);
            this.txtEndDate.TabIndex = 26;
            this.txtEndDate.Text = "20260401";
            // 
            // txtStartDate
            // 
            this.txtStartDate.Location = new System.Drawing.Point(756, 18);
            this.txtStartDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtStartDate.Name = "txtStartDate";
            this.txtStartDate.Size = new System.Drawing.Size(148, 29);
            this.txtStartDate.TabIndex = 25;
            this.txtStartDate.Text = "20260223";
            // 
            // listKLine
            // 
            this.listKLine.Font = new System.Drawing.Font("新細明體", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listKLine.FormattingEnabled = true;
            this.listKLine.ItemHeight = 26;
            this.listKLine.Location = new System.Drawing.Point(9, 158);
            this.listKLine.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listKLine.Name = "listKLine";
            this.listKLine.Size = new System.Drawing.Size(901, 238);
            this.listKLine.TabIndex = 24;
            // 
            // groupBox14
            // 
            this.groupBox14.Controls.Add(this.textBoxD);
            this.groupBox14.Controls.Add(this.label18);
            this.groupBox14.Controls.Add(this.textBoxK);
            this.groupBox14.Controls.Add(this.label19);
            this.groupBox14.Controls.Add(this.richTextBoxKD);
            this.groupBox14.Controls.Add(this.buttonCalculateKD);
            this.groupBox14.Controls.Add(this.textBoxRSVPeriod);
            this.groupBox14.Controls.Add(this.label16);
            this.groupBox14.Controls.Add(this.textBoxKDStockNo);
            this.groupBox14.Controls.Add(this.label17);
            this.groupBox14.Location = new System.Drawing.Point(1600, 807);
            this.groupBox14.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox14.Name = "groupBox14";
            this.groupBox14.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox14.Size = new System.Drawing.Size(550, 396);
            this.groupBox14.TabIndex = 94;
            this.groupBox14.TabStop = false;
            this.groupBox14.Text = "KD 黃金交叉、死亡交叉買賣訊號";
            // 
            // textBoxD
            // 
            this.textBoxD.Location = new System.Drawing.Point(127, 122);
            this.textBoxD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxD.Name = "textBoxD";
            this.textBoxD.Size = new System.Drawing.Size(103, 29);
            this.textBoxD.TabIndex = 47;
            this.textBoxD.Text = "3";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(125, 97);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(92, 18);
            this.label18.TabIndex = 46;
            this.label18.Text = "D平滑參數";
            // 
            // textBoxK
            // 
            this.textBoxK.Location = new System.Drawing.Point(9, 122);
            this.textBoxK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxK.Name = "textBoxK";
            this.textBoxK.Size = new System.Drawing.Size(103, 29);
            this.textBoxK.TabIndex = 45;
            this.textBoxK.Text = "3";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(6, 97);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(92, 18);
            this.label19.TabIndex = 44;
            this.label19.Text = "K平滑參數";
            // 
            // richTextBoxKD
            // 
            this.richTextBoxKD.Location = new System.Drawing.Point(0, 154);
            this.richTextBoxKD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBoxKD.Name = "richTextBoxKD";
            this.richTextBoxKD.Size = new System.Drawing.Size(530, 185);
            this.richTextBoxKD.TabIndex = 43;
            this.richTextBoxKD.Text = "";
            // 
            // buttonCalculateKD
            // 
            this.buttonCalculateKD.Location = new System.Drawing.Point(255, 53);
            this.buttonCalculateKD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonCalculateKD.Name = "buttonCalculateKD";
            this.buttonCalculateKD.Size = new System.Drawing.Size(287, 35);
            this.buttonCalculateKD.TabIndex = 42;
            this.buttonCalculateKD.Text = "CalculateKD";
            this.buttonCalculateKD.UseVisualStyleBackColor = true;
            this.buttonCalculateKD.Click += new System.EventHandler(this.buttonCalculateKD_Click);
            // 
            // textBoxRSVPeriod
            // 
            this.textBoxRSVPeriod.Location = new System.Drawing.Point(127, 55);
            this.textBoxRSVPeriod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxRSVPeriod.Name = "textBoxRSVPeriod";
            this.textBoxRSVPeriod.Size = new System.Drawing.Size(103, 29);
            this.textBoxRSVPeriod.TabIndex = 41;
            this.textBoxRSVPeriod.Text = "9";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(125, 30);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(116, 18);
            this.label16.TabIndex = 40;
            this.label16.Text = "RSV期間(>=9)";
            // 
            // textBoxKDStockNo
            // 
            this.textBoxKDStockNo.Location = new System.Drawing.Point(9, 55);
            this.textBoxKDStockNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxKDStockNo.Name = "textBoxKDStockNo";
            this.textBoxKDStockNo.Size = new System.Drawing.Size(103, 29);
            this.textBoxKDStockNo.TabIndex = 39;
            this.textBoxKDStockNo.Text = "6005";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(6, 30);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(80, 18);
            this.label17.TabIndex = 38;
            this.label17.Text = "商品代號";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2164, 1266);
            this.Controls.Add(this.groupBox14);
            this.Controls.Add(this.groupBox10);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox11);
            this.Controls.Add(this.groupBox9);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "智慧單 + 回測 Demo - 鄭潤杰 / 劉居宸";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_MSG)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.groupBox14.ResumeLayout(false);
            this.groupBox14.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGV_MSG;
        private System.Windows.Forms.DataGridViewTextBoxColumn SEQ;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSeqno;
        private System.Windows.Forms.DataGridViewTextBoxColumn MSG;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1LoginID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2Password;
        private System.Windows.Forms.Button button1Login;
        private System.Windows.Forms.Button buttonEnterMonitorLONG;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox MarketNo_txt;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Button RequestStockListBtn;
        private System.Windows.Forms.ListBox StockList;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textbstrCommentOrder;
        private System.Windows.Forms.Button btnSendStockSocketOrder;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.ComboBox boxBidAsk;
        private System.Windows.Forms.TextBox txtStockNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TextBox textbstrCommentCancel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnSendStockSocketAlter;
        private System.Windows.Forms.TextBox txtCancelSeqNo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.ListBox listMessage;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.RichTextBox richTextBoxSMA;
        private System.Windows.Forms.Button buttonCalculateSMA;
        private System.Windows.Forms.TextBox textBoxSMAperiod;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxSMAStockNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.Button btnSocketOrderHistoryReport;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.Button buttonClearKlineData;
        private System.Windows.Forms.ComboBox boxOutType_ByDate;
        private System.Windows.Forms.ComboBox boxKLine_ByDate;
        private System.Windows.Forms.TextBox txtKLine_ByDate;
        private System.Windows.Forms.TextBox txtMinuteNumber;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Button btnKLineAMByDate;
        private System.Windows.Forms.TextBox txtEndDate;
        private System.Windows.Forms.TextBox txtStartDate;
        private System.Windows.Forms.ListBox listKLine;
        private System.Windows.Forms.GroupBox groupBox14;
        private System.Windows.Forms.TextBox textBoxD;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox textBoxK;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.RichTextBox richTextBoxKD;
        private System.Windows.Forms.Button buttonCalculateKD;
        private System.Windows.Forms.TextBox textBoxRSVPeriod;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox textBoxKDStockNo;
        private System.Windows.Forms.Label label17;
    }
}
