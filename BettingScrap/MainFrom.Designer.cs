using System.Threading.Tasks;

namespace BettingScrap
{
    partial class MainFrom
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.newsLView = new System.Windows.Forms.ListView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pgiBalLb = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.myplLb = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.creditLb = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.userLb = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dividendLview = new System.Windows.Forms.ListView();
            this.marketLview = new System.Windows.Forms.ListView();
            this.label2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.matchLView = new System.Windows.Forms.ListView();
            this.unmatchLView = new System.Windows.Forms.ListView();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.presetBtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.betaryTimer = new System.Windows.Forms.Timer(this.components);
            this.eataryTimer = new System.Windows.Forms.Timer(this.components);
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.autoTimer = new System.Windows.Forms.Timer(this.components);
            this.horseChk = new System.Windows.Forms.CheckBox();
            this.harnessChk = new System.Windows.Forms.CheckBox();
            this.dogChk = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.filterTxt = new System.Windows.Forms.TextBox();
            this.betcancelRd = new System.Windows.Forms.RadioButton();
            this.eatcancelRd = new System.Windows.Forms.RadioButton();
            this.allcancelRd = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.testBtn = new System.Windows.Forms.Button();
            this.filebetLbx = new System.Windows.Forms.ListBox();
            this.responsLbx = new System.Windows.Forms.ListBox();
            this.statusLbx = new System.Windows.Forms.ListBox();
            this.pgiPbx = new System.Windows.Forms.PictureBox();
            this.marketLb = new System.Windows.Forms.Label();
            this.codeLb = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ccrateTxt = new System.Windows.Forms.TextBox();
            this.btn70 = new System.Windows.Forms.Button();
            this.btn30 = new System.Windows.Forms.Button();
            this.cbinfoOpt = new System.Windows.Forms.RadioButton();
            this.pgiinfoOpt = new System.Windows.Forms.RadioButton();
            this.cbGbx = new System.Windows.Forms.GroupBox();
            this.pgiGbx = new System.Windows.Forms.GroupBox();
            this.clearBetsBtn = new System.Windows.Forms.Button();
            this.availableTraceLview = new System.Windows.Forms.ListView();
            this.quePlcBetBtn = new System.Windows.Forms.Button();
            this.queueBetBtn = new System.Windows.Forms.Button();
            this.stakeTxt = new System.Windows.Forms.TextBox();
            this.runnerNTxt = new System.Windows.Forms.TextBox();
            this.confirmIDsLbx = new System.Windows.Forms.ListBox();
            this.subBetLbx = new System.Windows.Forms.ListBox();
            this.queuedBetLbx = new System.Windows.Forms.ListBox();
            this.label15 = new System.Windows.Forms.Label();
            this.poolLbx = new System.Windows.Forms.ListBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.raceNLb = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.preEatBtn = new System.Windows.Forms.Button();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.PGIBalanceTm = new System.Windows.Forms.Timer(this.components);
            this.button2 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.ccrsaveBtn = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.chk_dollerfive = new System.Windows.Forms.CheckBox();
            this.transactionHBtn = new System.Windows.Forms.Button();
            this.btn_bet_cancel = new System.Windows.Forms.Button();
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pgiPbx)).BeginInit();
            this.cbGbx.SuspendLayout();
            this.pgiGbx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).BeginInit();
            this.SuspendLayout();
            // 
            // newsLView
            // 
            this.newsLView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newsLView.GridLines = true;
            this.newsLView.HideSelection = false;
            this.newsLView.Location = new System.Drawing.Point(1256, 2);
            this.newsLView.Name = "newsLView";
            this.newsLView.Size = new System.Drawing.Size(632, 61);
            this.newsLView.TabIndex = 21;
            this.newsLView.UseCompatibleStateImageBehavior = false;
            this.newsLView.View = System.Windows.Forms.View.Details;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.pgiBalLb);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.myplLb);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.creditLb);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.userLb);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(1041, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(208, 109);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Account Info";
            // 
            // pgiBalLb
            // 
            this.pgiBalLb.AutoSize = true;
            this.pgiBalLb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pgiBalLb.Location = new System.Drawing.Point(109, 90);
            this.pgiBalLb.Name = "pgiBalLb";
            this.pgiBalLb.Size = new System.Drawing.Size(0, 16);
            this.pgiBalLb.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "PGI Bal :";
            // 
            // myplLb
            // 
            this.myplLb.AutoSize = true;
            this.myplLb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.myplLb.Location = new System.Drawing.Point(109, 67);
            this.myplLb.Name = "myplLb";
            this.myplLb.Size = new System.Drawing.Size(0, 16);
            this.myplLb.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(37, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "My P/L : ";
            // 
            // creditLb
            // 
            this.creditLb.AutoSize = true;
            this.creditLb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.creditLb.Location = new System.Drawing.Point(109, 45);
            this.creditLb.Name = "creditLb";
            this.creditLb.Size = new System.Drawing.Size(0, 16);
            this.creditLb.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(43, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Credit : ";
            // 
            // userLb
            // 
            this.userLb.AutoSize = true;
            this.userLb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userLb.Location = new System.Drawing.Point(109, 22);
            this.userLb.Name = "userLb";
            this.userLb.Size = new System.Drawing.Size(0, 16);
            this.userLb.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Username : ";
            // 
            // dividendLview
            // 
            this.dividendLview.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.dividendLview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dividendLview.CheckBoxes = true;
            this.dividendLview.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dividendLview.FullRowSelect = true;
            this.dividendLview.GridLines = true;
            this.dividendLview.HideSelection = false;
            this.dividendLview.HotTracking = true;
            this.dividendLview.HoverSelection = true;
            this.dividendLview.Location = new System.Drawing.Point(1256, 117);
            this.dividendLview.Name = "dividendLview";
            this.dividendLview.Size = new System.Drawing.Size(632, 529);
            this.dividendLview.TabIndex = 19;
            this.dividendLview.UseCompatibleStateImageBehavior = false;
            this.dividendLview.View = System.Windows.Forms.View.Details;
            this.dividendLview.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.dividendLview_ColumnClick);
            this.dividendLview.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dividendLview_MouseClick);
            // 
            // marketLview
            // 
            this.marketLview.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.marketLview.AutoArrange = false;
            this.marketLview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.marketLview.GridLines = true;
            this.marketLview.HideSelection = false;
            this.marketLview.Location = new System.Drawing.Point(1041, 117);
            this.marketLview.MultiSelect = false;
            this.marketLview.Name = "marketLview";
            this.marketLview.Size = new System.Drawing.Size(212, 529);
            this.marketLview.TabIndex = 16;
            this.marketLview.UseCompatibleStateImageBehavior = false;
            this.marketLview.View = System.Windows.Forms.View.Details;
            this.marketLview.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.marketLview_MouseDoubleClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 16);
            this.label2.TabIndex = 25;
            this.label2.Text = "Filter : ";
            // 
            // timer1
            // 
            this.timer1.Interval = 5000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // matchLView
            // 
            this.matchLView.GridLines = true;
            this.matchLView.HideSelection = false;
            this.matchLView.Location = new System.Drawing.Point(1, 32);
            this.matchLView.Name = "matchLView";
            this.matchLView.Size = new System.Drawing.Size(308, 296);
            this.matchLView.TabIndex = 31;
            this.matchLView.UseCompatibleStateImageBehavior = false;
            this.matchLView.View = System.Windows.Forms.View.Details;
            // 
            // unmatchLView
            // 
            this.unmatchLView.GridLines = true;
            this.unmatchLView.HideSelection = false;
            this.unmatchLView.Location = new System.Drawing.Point(309, 32);
            this.unmatchLView.Name = "unmatchLView";
            this.unmatchLView.Size = new System.Drawing.Size(324, 296);
            this.unmatchLView.TabIndex = 32;
            this.unmatchLView.UseCompatibleStateImageBehavior = false;
            this.unmatchLView.View = System.Windows.Forms.View.Details;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(185, 14);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 16);
            this.label8.TabIndex = 33;
            this.label8.Text = "Matched Infomation";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(488, 14);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(144, 16);
            this.label9.TabIndex = 34;
            this.label9.Text = "Unmatched Information";
            // 
            // presetBtn
            // 
            this.presetBtn.Location = new System.Drawing.Point(23, 53);
            this.presetBtn.Name = "presetBtn";
            this.presetBtn.Size = new System.Drawing.Size(165, 23);
            this.presetBtn.TabIndex = 35;
            this.presetBtn.Text = "Tools";
            this.presetBtn.UseVisualStyleBackColor = true;
            this.presetBtn.Click += new System.EventHandler(this.presetBtn_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Orange;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button1.Location = new System.Drawing.Point(1627, 658);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 23);
            this.button1.TabIndex = 36;
            this.button1.Text = "Delete Eat";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Olive;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button3.Location = new System.Drawing.Point(1439, 658);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 37;
            this.button3.Text = "Delete Bet";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Red;
            this.button4.Location = new System.Drawing.Point(1533, 658);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 38;
            this.button4.Text = "Delete All";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // betaryTimer
            // 
            this.betaryTimer.Interval = 500;
            this.betaryTimer.Tick += new System.EventHandler(this.betaryTimer_Tick);
            // 
            // eataryTimer
            // 
            this.eataryTimer.Interval = 500;
            this.eataryTimer.Tick += new System.EventHandler(this.eataryTimer_Tick);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(24, 30);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(67, 17);
            this.checkBox1.TabIndex = 39;
            this.checkBox1.Text = "Auto Bet";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(121, 30);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(67, 17);
            this.checkBox2.TabIndex = 40;
            this.checkBox2.Text = "Auto Eat";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // autoTimer
            // 
            this.autoTimer.Interval = 1000;
            this.autoTimer.Tick += new System.EventHandler(this.autoTimer_Tick);
            // 
            // horseChk
            // 
            this.horseChk.AutoSize = true;
            this.horseChk.Checked = true;
            this.horseChk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.horseChk.Location = new System.Drawing.Point(8, 19);
            this.horseChk.Name = "horseChk";
            this.horseChk.Size = new System.Drawing.Size(54, 17);
            this.horseChk.TabIndex = 41;
            this.horseChk.Text = "Horse";
            this.horseChk.UseVisualStyleBackColor = true;
            this.horseChk.CheckedChanged += new System.EventHandler(this.horseChk_CheckedChanged);
            // 
            // harnessChk
            // 
            this.harnessChk.AutoSize = true;
            this.harnessChk.Checked = true;
            this.harnessChk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.harnessChk.Location = new System.Drawing.Point(68, 19);
            this.harnessChk.Name = "harnessChk";
            this.harnessChk.Size = new System.Drawing.Size(65, 17);
            this.harnessChk.TabIndex = 42;
            this.harnessChk.Text = "Harness";
            this.harnessChk.UseVisualStyleBackColor = true;
            this.harnessChk.CheckedChanged += new System.EventHandler(this.harnessChk_CheckedChanged);
            // 
            // dogChk
            // 
            this.dogChk.AutoSize = true;
            this.dogChk.Checked = true;
            this.dogChk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.dogChk.Location = new System.Drawing.Point(141, 19);
            this.dogChk.Name = "dogChk";
            this.dogChk.Size = new System.Drawing.Size(46, 17);
            this.dogChk.TabIndex = 43;
            this.dogChk.Text = "Dog";
            this.dogChk.UseVisualStyleBackColor = true;
            this.dogChk.CheckedChanged += new System.EventHandler(this.dogChk_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.harnessChk);
            this.groupBox2.Controls.Add(this.dogChk);
            this.groupBox2.Controls.Add(this.horseChk);
            this.groupBox2.Controls.Add(this.filterTxt);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(1042, 652);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(208, 74);
            this.groupBox2.TabIndex = 44;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filter";
            // 
            // filterTxt
            // 
            this.filterTxt.Location = new System.Drawing.Point(51, 45);
            this.filterTxt.Name = "filterTxt";
            this.filterTxt.Size = new System.Drawing.Size(151, 20);
            this.filterTxt.TabIndex = 22;
            // 
            // betcancelRd
            // 
            this.betcancelRd.AutoSize = true;
            this.betcancelRd.Location = new System.Drawing.Point(24, 26);
            this.betcancelRd.Name = "betcancelRd";
            this.betcancelRd.Size = new System.Drawing.Size(41, 17);
            this.betcancelRd.TabIndex = 45;
            this.betcancelRd.TabStop = true;
            this.betcancelRd.Text = "Bet";
            this.betcancelRd.UseVisualStyleBackColor = true;
            // 
            // eatcancelRd
            // 
            this.eatcancelRd.AutoSize = true;
            this.eatcancelRd.Location = new System.Drawing.Point(82, 26);
            this.eatcancelRd.Name = "eatcancelRd";
            this.eatcancelRd.Size = new System.Drawing.Size(41, 17);
            this.eatcancelRd.TabIndex = 46;
            this.eatcancelRd.TabStop = true;
            this.eatcancelRd.Text = "Eat";
            this.eatcancelRd.UseVisualStyleBackColor = true;
            // 
            // allcancelRd
            // 
            this.allcancelRd.AutoSize = true;
            this.allcancelRd.Location = new System.Drawing.Point(140, 26);
            this.allcancelRd.Name = "allcancelRd";
            this.allcancelRd.Size = new System.Drawing.Size(36, 17);
            this.allcancelRd.TabIndex = 47;
            this.allcancelRd.TabStop = true;
            this.allcancelRd.Text = "All";
            this.allcancelRd.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.betcancelRd);
            this.groupBox3.Controls.Add(this.allcancelRd);
            this.groupBox3.Controls.Add(this.eatcancelRd);
            this.groupBox3.Location = new System.Drawing.Point(1041, 820);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(208, 63);
            this.groupBox3.TabIndex = 48;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Auto Delete option";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.checkBox1);
            this.groupBox4.Controls.Add(this.checkBox2);
            this.groupBox4.Controls.Add(this.presetBtn);
            this.groupBox4.Location = new System.Drawing.Point(1041, 729);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(208, 85);
            this.groupBox4.TabIndex = 49;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Auto option";
            // 
            // testBtn
            // 
            this.testBtn.Location = new System.Drawing.Point(1042, 951);
            this.testBtn.Name = "testBtn";
            this.testBtn.Size = new System.Drawing.Size(207, 23);
            this.testBtn.TabIndex = 50;
            this.testBtn.Text = "Submit PGI";
            this.testBtn.UseVisualStyleBackColor = true;
            this.testBtn.Click += new System.EventHandler(this.testBtn_Click);
            // 
            // filebetLbx
            // 
            this.filebetLbx.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filebetLbx.FormattingEnabled = true;
            this.filebetLbx.HorizontalScrollbar = true;
            this.filebetLbx.ItemHeight = 16;
            this.filebetLbx.Location = new System.Drawing.Point(13, 725);
            this.filebetLbx.Name = "filebetLbx";
            this.filebetLbx.Size = new System.Drawing.Size(233, 260);
            this.filebetLbx.TabIndex = 51;
            // 
            // responsLbx
            // 
            this.responsLbx.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.responsLbx.FormattingEnabled = true;
            this.responsLbx.HorizontalScrollbar = true;
            this.responsLbx.ItemHeight = 16;
            this.responsLbx.Location = new System.Drawing.Point(252, 725);
            this.responsLbx.Name = "responsLbx";
            this.responsLbx.Size = new System.Drawing.Size(491, 260);
            this.responsLbx.TabIndex = 52;
            // 
            // statusLbx
            // 
            this.statusLbx.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusLbx.FormattingEnabled = true;
            this.statusLbx.HorizontalScrollbar = true;
            this.statusLbx.ItemHeight = 16;
            this.statusLbx.Location = new System.Drawing.Point(749, 725);
            this.statusLbx.Name = "statusLbx";
            this.statusLbx.Size = new System.Drawing.Size(276, 260);
            this.statusLbx.TabIndex = 53;
            // 
            // pgiPbx
            // 
            this.pgiPbx.BackColor = System.Drawing.Color.Red;
            this.pgiPbx.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pgiPbx.Location = new System.Drawing.Point(1041, 891);
            this.pgiPbx.Name = "pgiPbx";
            this.pgiPbx.Size = new System.Drawing.Size(19, 19);
            this.pgiPbx.TabIndex = 54;
            this.pgiPbx.TabStop = false;
            // 
            // marketLb
            // 
            this.marketLb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.marketLb.Location = new System.Drawing.Point(1067, 892);
            this.marketLb.Name = "marketLb";
            this.marketLb.Size = new System.Drawing.Size(127, 17);
            this.marketLb.TabIndex = 55;
            this.marketLb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // codeLb
            // 
            this.codeLb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.codeLb.Location = new System.Drawing.Point(1200, 892);
            this.codeLb.Name = "codeLb";
            this.codeLb.Size = new System.Drawing.Size(44, 16);
            this.codeLb.TabIndex = 56;
            this.codeLb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1084, 929);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 57;
            this.label6.Text = "CC Rate";
            // 
            // ccrateTxt
            // 
            this.ccrateTxt.Location = new System.Drawing.Point(1143, 925);
            this.ccrateTxt.Name = "ccrateTxt";
            this.ccrateTxt.Size = new System.Drawing.Size(46, 20);
            this.ccrateTxt.TabIndex = 58;
            this.ccrateTxt.Text = "5.5";
            this.ccrateTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn70
            // 
            this.btn70.Location = new System.Drawing.Point(1042, 992);
            this.btn70.Name = "btn70";
            this.btn70.Size = new System.Drawing.Size(75, 23);
            this.btn70.TabIndex = 59;
            this.btn70.Text = "70%";
            this.btn70.UseVisualStyleBackColor = true;
            this.btn70.Click += new System.EventHandler(this.btn70_Click);
            // 
            // btn30
            // 
            this.btn30.Location = new System.Drawing.Point(1174, 992);
            this.btn30.Name = "btn30";
            this.btn30.Size = new System.Drawing.Size(75, 23);
            this.btn30.TabIndex = 60;
            this.btn30.Text = "30%";
            this.btn30.UseVisualStyleBackColor = true;
            this.btn30.Click += new System.EventHandler(this.btn30_Click);
            // 
            // cbinfoOpt
            // 
            this.cbinfoOpt.AutoSize = true;
            this.cbinfoOpt.Location = new System.Drawing.Point(1740, 661);
            this.cbinfoOpt.Name = "cbinfoOpt";
            this.cbinfoOpt.Size = new System.Drawing.Size(39, 17);
            this.cbinfoOpt.TabIndex = 61;
            this.cbinfoOpt.Text = "CB";
            this.cbinfoOpt.UseVisualStyleBackColor = true;
            // 
            // pgiinfoOpt
            // 
            this.pgiinfoOpt.AutoSize = true;
            this.pgiinfoOpt.Checked = true;
            this.pgiinfoOpt.Location = new System.Drawing.Point(1789, 661);
            this.pgiinfoOpt.Name = "pgiinfoOpt";
            this.pgiinfoOpt.Size = new System.Drawing.Size(60, 17);
            this.pgiinfoOpt.TabIndex = 62;
            this.pgiinfoOpt.TabStop = true;
            this.pgiinfoOpt.Text = "PGI EX";
            this.pgiinfoOpt.UseVisualStyleBackColor = true;
            // 
            // cbGbx
            // 
            this.cbGbx.Controls.Add(this.matchLView);
            this.cbGbx.Controls.Add(this.unmatchLView);
            this.cbGbx.Controls.Add(this.label9);
            this.cbGbx.Controls.Add(this.label8);
            this.cbGbx.Location = new System.Drawing.Point(1258, 687);
            this.cbGbx.Name = "cbGbx";
            this.cbGbx.Size = new System.Drawing.Size(634, 328);
            this.cbGbx.TabIndex = 63;
            this.cbGbx.TabStop = false;
            this.cbGbx.Text = "CitiBet Market Information";
            // 
            // pgiGbx
            // 
            this.pgiGbx.Controls.Add(this.clearBetsBtn);
            this.pgiGbx.Controls.Add(this.availableTraceLview);
            this.pgiGbx.Controls.Add(this.quePlcBetBtn);
            this.pgiGbx.Controls.Add(this.queueBetBtn);
            this.pgiGbx.Controls.Add(this.stakeTxt);
            this.pgiGbx.Controls.Add(this.runnerNTxt);
            this.pgiGbx.Controls.Add(this.confirmIDsLbx);
            this.pgiGbx.Controls.Add(this.subBetLbx);
            this.pgiGbx.Controls.Add(this.queuedBetLbx);
            this.pgiGbx.Controls.Add(this.label15);
            this.pgiGbx.Controls.Add(this.poolLbx);
            this.pgiGbx.Controls.Add(this.label13);
            this.pgiGbx.Controls.Add(this.label7);
            this.pgiGbx.Controls.Add(this.label11);
            this.pgiGbx.Controls.Add(this.label12);
            this.pgiGbx.Controls.Add(this.label14);
            this.pgiGbx.Controls.Add(this.raceNLb);
            this.pgiGbx.Controls.Add(this.label10);
            this.pgiGbx.Location = new System.Drawing.Point(1259, 686);
            this.pgiGbx.Name = "pgiGbx";
            this.pgiGbx.Size = new System.Drawing.Size(634, 328);
            this.pgiGbx.TabIndex = 64;
            this.pgiGbx.TabStop = false;
            this.pgiGbx.Text = "PGI Information";
            this.pgiGbx.Visible = false;
            // 
            // clearBetsBtn
            // 
            this.clearBetsBtn.Location = new System.Drawing.Point(504, 116);
            this.clearBetsBtn.Name = "clearBetsBtn";
            this.clearBetsBtn.Size = new System.Drawing.Size(75, 23);
            this.clearBetsBtn.TabIndex = 42;
            this.clearBetsBtn.Text = "Clear Bets";
            this.clearBetsBtn.UseVisualStyleBackColor = true;
            this.clearBetsBtn.Click += new System.EventHandler(this.clearBetsBtn_Click);
            // 
            // availableTraceLview
            // 
            this.availableTraceLview.HideSelection = false;
            this.availableTraceLview.Location = new System.Drawing.Point(6, 191);
            this.availableTraceLview.Name = "availableTraceLview";
            this.availableTraceLview.Size = new System.Drawing.Size(287, 94);
            this.availableTraceLview.TabIndex = 41;
            this.availableTraceLview.UseCompatibleStateImageBehavior = false;
            // 
            // quePlcBetBtn
            // 
            this.quePlcBetBtn.BackColor = System.Drawing.Color.Sienna;
            this.quePlcBetBtn.Location = new System.Drawing.Point(396, 19);
            this.quePlcBetBtn.Name = "quePlcBetBtn";
            this.quePlcBetBtn.Size = new System.Drawing.Size(75, 23);
            this.quePlcBetBtn.TabIndex = 40;
            this.quePlcBetBtn.Text = "Place Bets";
            this.quePlcBetBtn.UseVisualStyleBackColor = false;
            this.quePlcBetBtn.Click += new System.EventHandler(this.quePlcBetBtn_Click);
            // 
            // queueBetBtn
            // 
            this.queueBetBtn.BackColor = System.Drawing.Color.Sienna;
            this.queueBetBtn.Location = new System.Drawing.Point(163, 162);
            this.queueBetBtn.Name = "queueBetBtn";
            this.queueBetBtn.Size = new System.Drawing.Size(99, 23);
            this.queueBetBtn.TabIndex = 39;
            this.queueBetBtn.Text = "QUEUE BET >>";
            this.queueBetBtn.UseVisualStyleBackColor = false;
            this.queueBetBtn.Click += new System.EventHandler(this.queueBetBtn_Click);
            // 
            // stakeTxt
            // 
            this.stakeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stakeTxt.Location = new System.Drawing.Point(162, 122);
            this.stakeTxt.Name = "stakeTxt";
            this.stakeTxt.Size = new System.Drawing.Size(100, 38);
            this.stakeTxt.TabIndex = 38;
            this.stakeTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // runnerNTxt
            // 
            this.runnerNTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.runnerNTxt.Location = new System.Drawing.Point(162, 63);
            this.runnerNTxt.Name = "runnerNTxt";
            this.runnerNTxt.Size = new System.Drawing.Size(100, 38);
            this.runnerNTxt.TabIndex = 38;
            this.runnerNTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // confirmIDsLbx
            // 
            this.confirmIDsLbx.FormattingEnabled = true;
            this.confirmIDsLbx.Location = new System.Drawing.Point(451, 191);
            this.confirmIDsLbx.Name = "confirmIDsLbx";
            this.confirmIDsLbx.Size = new System.Drawing.Size(139, 95);
            this.confirmIDsLbx.TabIndex = 37;
            // 
            // subBetLbx
            // 
            this.subBetLbx.FormattingEnabled = true;
            this.subBetLbx.Location = new System.Drawing.Point(299, 190);
            this.subBetLbx.Name = "subBetLbx";
            this.subBetLbx.Size = new System.Drawing.Size(146, 95);
            this.subBetLbx.TabIndex = 37;
            // 
            // queuedBetLbx
            // 
            this.queuedBetLbx.FormattingEnabled = true;
            this.queuedBetLbx.Location = new System.Drawing.Point(299, 45);
            this.queuedBetLbx.Name = "queuedBetLbx";
            this.queuedBetLbx.Size = new System.Drawing.Size(173, 95);
            this.queuedBetLbx.TabIndex = 36;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(448, 162);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(149, 16);
            this.label15.TabIndex = 34;
            this.label15.Text = "Submit Bets Confirm IDs";
            // 
            // poolLbx
            // 
            this.poolLbx.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.poolLbx.ForeColor = System.Drawing.Color.White;
            this.poolLbx.FormattingEnabled = true;
            this.poolLbx.Items.AddRange(new object[] {
            "WN",
            "PL",
            "EX",
            "TR",
            "P3",
            "SW"});
            this.poolLbx.Location = new System.Drawing.Point(109, 62);
            this.poolLbx.Name = "poolLbx";
            this.poolLbx.Size = new System.Drawing.Size(42, 121);
            this.poolLbx.TabIndex = 35;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(296, 161);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 16);
            this.label13.TabIndex = 34;
            this.label13.Text = "Submit Bets List";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(296, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 16);
            this.label7.TabIndex = 34;
            this.label7.Text = "Queued Bets";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label11.Location = new System.Drawing.Point(50, 73);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(53, 20);
            this.label11.TabIndex = 33;
            this.label11.Text = "Pools";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(162, 104);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 16);
            this.label12.TabIndex = 33;
            this.label12.Text = "Stake";
            // 
            // label14
            // 
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(6, 33);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(32, 33);
            this.label14.TabIndex = 33;
            this.label14.Text = "R";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // raceNLb
            // 
            this.raceNLb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.raceNLb.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.raceNLb.Location = new System.Drawing.Point(37, 33);
            this.raceNLb.Name = "raceNLb";
            this.raceNLb.Size = new System.Drawing.Size(55, 33);
            this.raceNLb.TabIndex = 33;
            this.raceNLb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(94, 39);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(195, 16);
            this.label10.TabIndex = 33;
            this.label10.Text = "HK HORSE Runner Number";
            // 
            // preEatBtn
            // 
            this.preEatBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.preEatBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.preEatBtn.Location = new System.Drawing.Point(1388, 66);
            this.preEatBtn.Name = "preEatBtn";
            this.preEatBtn.Size = new System.Drawing.Size(42, 47);
            this.preEatBtn.TabIndex = 65;
            this.preEatBtn.Text = "E";
            this.preEatBtn.UseVisualStyleBackColor = false;
            this.preEatBtn.Click += new System.EventHandler(this.preEatBtn_Click);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Checked = true;
            this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox3.Location = new System.Drawing.Point(1260, 661);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(132, 17);
            this.checkBox3.TabIndex = 66;
            this.checkBox3.Text = "Upcoming Citi Markets";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // PGIBalanceTm
            // 
            this.PGIBalanceTm.Interval = 900000;
            this.PGIBalanceTm.Tick += new System.EventHandler(this.PGIBalanceTm_Tick);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(1533, 66);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(52, 46);
            this.button2.TabIndex = 67;
            this.button2.Text = "30%";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(1601, 66);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(56, 46);
            this.button5.TabIndex = 67;
            this.button5.Text = "70%";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(1667, 66);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(61, 46);
            this.button6.TabIndex = 67;
            this.button6.Text = "PG";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // ccrsaveBtn
            // 
            this.ccrsaveBtn.Location = new System.Drawing.Point(1200, 923);
            this.ccrsaveBtn.Name = "ccrsaveBtn";
            this.ccrsaveBtn.Size = new System.Drawing.Size(44, 23);
            this.ccrsaveBtn.TabIndex = 68;
            this.ccrsaveBtn.Text = "Save";
            this.ccrsaveBtn.UseVisualStyleBackColor = true;
            this.ccrsaveBtn.Click += new System.EventHandler(this.ccrsaveBtn_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.Location = new System.Drawing.Point(1436, 66);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(42, 47);
            this.button7.TabIndex = 65;
            this.button7.Text = "E1";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.preEat1Btn_Click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.Location = new System.Drawing.Point(1484, 66);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(42, 47);
            this.button8.TabIndex = 65;
            this.button8.Text = "E2";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.preEat2Btn_Click);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.Orange;
            this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button9.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button9.Location = new System.Drawing.Point(1296, 66);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(76, 47);
            this.button9.TabIndex = 36;
            this.button9.Text = "Delete Eat";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button10
            // 
            this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button10.ForeColor = System.Drawing.Color.Red;
            this.button10.Location = new System.Drawing.Point(1739, 66);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(75, 43);
            this.button10.TabIndex = 38;
            this.button10.Text = "Delete All";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button4_Click);
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Checked = true;
            this.checkBox4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox4.Location = new System.Drawing.Point(1256, 91);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(37, 17);
            this.checkBox4.TabIndex = 69;
            this.checkBox4.Text = "All";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // chk_dollerfive
            // 
            this.chk_dollerfive.AutoSize = true;
            this.chk_dollerfive.Checked = true;
            this.chk_dollerfive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_dollerfive.Location = new System.Drawing.Point(1832, 89);
            this.chk_dollerfive.Name = "chk_dollerfive";
            this.chk_dollerfive.Size = new System.Drawing.Size(38, 17);
            this.chk_dollerfive.TabIndex = 70;
            this.chk_dollerfive.Text = "$5";
            this.chk_dollerfive.UseVisualStyleBackColor = true;
            // 
            // transactionHBtn
            // 
            this.transactionHBtn.Location = new System.Drawing.Point(905, 686);
            this.transactionHBtn.Name = "transactionHBtn";
            this.transactionHBtn.Size = new System.Drawing.Size(120, 23);
            this.transactionHBtn.TabIndex = 71;
            this.transactionHBtn.Text = "Transaction History";
            this.transactionHBtn.UseVisualStyleBackColor = true;
            this.transactionHBtn.Click += new System.EventHandler(this.transactionHBtn_Click);
            // 
            // btn_bet_cancel
            // 
            this.btn_bet_cancel.Location = new System.Drawing.Point(749, 686);
            this.btn_bet_cancel.Name = "btn_bet_cancel";
            this.btn_bet_cancel.Size = new System.Drawing.Size(150, 23);
            this.btn_bet_cancel.TabIndex = 72;
            this.btn_bet_cancel.Text = "Refresh";
            this.btn_bet_cancel.UseVisualStyleBackColor = true;
            this.btn_bet_cancel.Click += new System.EventHandler(this.btn_bet_cancel_Click);
            // 
            // webView21
            // 
            this.webView21.AllowExternalDrop = true;
            this.webView21.CreationProperties = null;
            this.webView21.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView21.Location = new System.Drawing.Point(13, 12);
            this.webView21.Name = "webView21";
            this.webView21.Size = new System.Drawing.Size(1022, 660);
            this.webView21.TabIndex = 73;
            this.webView21.ZoomFactor = 1D;
            this.webView21.CoreWebView2InitializationCompleted += new System.EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs>(this.webView21_CoreWebView2InitializationCompleted);
            this.webView21.NavigationCompleted += new System.EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs>(this.webView21_NavigationCompleted);
            // 
            // MainFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 750);
            this.Controls.Add(this.webView21);
            this.Controls.Add(this.btn_bet_cancel);
            this.Controls.Add(this.transactionHBtn);
            this.Controls.Add(this.chk_dollerfive);
            this.Controls.Add(this.checkBox4);
            this.Controls.Add(this.ccrsaveBtn);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.checkBox3);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.preEatBtn);
            this.Controls.Add(this.pgiGbx);
            this.Controls.Add(this.cbGbx);
            this.Controls.Add(this.pgiinfoOpt);
            this.Controls.Add(this.cbinfoOpt);
            this.Controls.Add(this.btn30);
            this.Controls.Add(this.btn70);
            this.Controls.Add(this.ccrateTxt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.codeLb);
            this.Controls.Add(this.marketLb);
            this.Controls.Add(this.pgiPbx);
            this.Controls.Add(this.statusLbx);
            this.Controls.Add(this.responsLbx);
            this.Controls.Add(this.filebetLbx);
            this.Controls.Add(this.testBtn);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.newsLView);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dividendLview);
            this.Controls.Add(this.marketLview);
            this.Name = "MainFrom";
            this.Text = "Betting 1.1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrom_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.MainFrom_KeyPress);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pgiPbx)).EndInit();
            this.cbGbx.ResumeLayout(false);
            this.cbGbx.PerformLayout();
            this.pgiGbx.ResumeLayout(false);
            this.pgiGbx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListView newsLView;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label myplLb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label creditLb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label userLb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView dividendLview;
        private System.Windows.Forms.ListView marketLview;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ListView matchLView;
        private System.Windows.Forms.ListView unmatchLView;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button presetBtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Timer betaryTimer;
        private System.Windows.Forms.Timer eataryTimer;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Timer autoTimer;
        private System.Windows.Forms.CheckBox horseChk;
        private System.Windows.Forms.CheckBox harnessChk;
        private System.Windows.Forms.CheckBox dogChk;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton betcancelRd;
        private System.Windows.Forms.RadioButton eatcancelRd;
        private System.Windows.Forms.RadioButton allcancelRd;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button testBtn;
        private System.Windows.Forms.ListBox filebetLbx;
        private System.Windows.Forms.ListBox responsLbx;
        private System.Windows.Forms.ListBox statusLbx;
        private System.Windows.Forms.PictureBox pgiPbx;
        private System.Windows.Forms.Label marketLb;
        private System.Windows.Forms.Label codeLb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox ccrateTxt;
        private System.Windows.Forms.Button btn70;
        private System.Windows.Forms.Button btn30;
        private System.Windows.Forms.Label pgiBalLb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton cbinfoOpt;
        private System.Windows.Forms.RadioButton pgiinfoOpt;
        private System.Windows.Forms.GroupBox cbGbx;
        private System.Windows.Forms.GroupBox pgiGbx;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ListBox poolLbx;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ListBox subBetLbx;
        private System.Windows.Forms.ListBox queuedBetLbx;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button preEatBtn;
        private System.Windows.Forms.Label raceNLb;
        private System.Windows.Forms.TextBox filterTxt;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox runnerNTxt;
        private System.Windows.Forms.TextBox stakeTxt;
        private System.Windows.Forms.Button quePlcBetBtn;
        private System.Windows.Forms.Button queueBetBtn;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.ListView availableTraceLview;
        private System.Windows.Forms.Timer PGIBalanceTm;
        private System.Windows.Forms.Button clearBetsBtn;
        private System.Windows.Forms.ListBox confirmIDsLbx;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button ccrsaveBtn;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox chk_dollerfive;
        private System.Windows.Forms.Button transactionHBtn;
        private System.Windows.Forms.Button btn_bet_cancel;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
    }
}

