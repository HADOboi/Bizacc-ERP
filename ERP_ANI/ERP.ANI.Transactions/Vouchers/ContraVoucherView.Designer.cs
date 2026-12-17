namespace atACC.ANI.Transactions
{
    partial class ContraVoucherView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContraVoucherView));
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.cmbCurrency = new atACCFramework.UserControls.ComboBoxExt();
            this.lblExRate = new atACCFramework.UserControls.atLabel();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.cmbfrombranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCashier = new atACCFramework.UserControls.atLabel();
            this.cmbfromaccount = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbtoaccount = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.cmbtobranch = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.cmbcashier = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.txtremarks = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.txtamount = new atACCFramework.UserControls.TextBoxExt();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.txtInstrumentNo = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.dtInstrumentDate = new atACCFramework.UserControls.atDateTimePicker();
            this.atLabel8 = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 25, 14, 38, 15, 620);
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Editable = false;
            this.lblVoucherDate.Edited = false;
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Editable = false;
            this.lblCurrency.Edited = false;
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCurrency.DropDownHeight = 300;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCurrency, "cmbCurrency");
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            // 
            // lblExRate
            // 
            resources.ApplyResources(this.lblExRate, "lblExRate");
            this.lblExRate.Editable = false;
            this.lblExRate.Edited = false;
            this.lblExRate.Name = "lblExRate";
            this.lblExRate.RequiredField = false;
            // 
            // txtExRate
            // 
            resources.ApplyResources(this.txtExRate, "txtExRate");
            this.txtExRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExRate.Format = null;
            this.txtExRate.isAllowNegative = false;
            this.txtExRate.isAllowSpecialChar = false;
            this.txtExRate.isNumbersOnly = false;
            this.txtExRate.isNumeric = true;
            this.txtExRate.isReverseSign = false;
            this.txtExRate.isTouchable = false;
            this.txtExRate.Name = "txtExRate";
            this.txtExRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtExRate_KeyUp);
            // 
            // cmbfrombranch
            // 
            this.cmbfrombranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbfrombranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbfrombranch.DropDownHeight = 300;
            this.cmbfrombranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbfrombranch, "cmbfrombranch");
            this.cmbfrombranch.FormattingEnabled = true;
            this.cmbfrombranch.Name = "cmbfrombranch";
            this.cmbfrombranch.SelectedIndexChanged += new System.EventHandler(this.cmbfrombranch_SelectedIndexChanged);
            // 
            // lblCashier
            // 
            resources.ApplyResources(this.lblCashier, "lblCashier");
            this.lblCashier.Editable = false;
            this.lblCashier.Edited = false;
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.RequiredField = false;
            // 
            // cmbfromaccount
            // 
            this.cmbfromaccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbfromaccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbfromaccount.DropDownHeight = 300;
            this.cmbfromaccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbfromaccount, "cmbfromaccount");
            this.cmbfromaccount.FormattingEnabled = true;
            this.cmbfromaccount.Name = "cmbfromaccount";
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbtoaccount
            // 
            resources.ApplyResources(this.cmbtoaccount, "cmbtoaccount");
            this.cmbtoaccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbtoaccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbtoaccount.DropDownHeight = 300;
            this.cmbtoaccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbtoaccount.FormattingEnabled = true;
            this.cmbtoaccount.Name = "cmbtoaccount";
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // cmbtobranch
            // 
            resources.ApplyResources(this.cmbtobranch, "cmbtobranch");
            this.cmbtobranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbtobranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbtobranch.DropDownHeight = 300;
            this.cmbtobranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbtobranch.FormattingEnabled = true;
            this.cmbtobranch.Name = "cmbtobranch";
            this.cmbtobranch.SelectedIndexChanged += new System.EventHandler(this.cmbtobranch_SelectedIndexChanged);
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // cmbcashier
            // 
            this.cmbcashier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbcashier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbcashier.DropDownHeight = 300;
            this.cmbcashier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbcashier, "cmbcashier");
            this.cmbcashier.FormattingEnabled = true;
            this.cmbcashier.Name = "cmbcashier";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // txtremarks
            // 
            resources.ApplyResources(this.txtremarks, "txtremarks");
            this.txtremarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtremarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtremarks.Format = null;
            this.txtremarks.isAllowNegative = false;
            this.txtremarks.isAllowSpecialChar = false;
            this.txtremarks.isNumbersOnly = false;
            this.txtremarks.isNumeric = false;
            this.txtremarks.isReverseSign = false;
            this.txtremarks.isTouchable = false;
            this.txtremarks.Name = "txtremarks";
            this.txtremarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // txtamount
            // 
            this.txtamount.BackColor = System.Drawing.SystemColors.Window;
            this.txtamount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtamount, "txtamount");
            this.txtamount.Format = null;
            this.txtamount.isAllowNegative = false;
            this.txtamount.isAllowSpecialChar = false;
            this.txtamount.isNumbersOnly = false;
            this.txtamount.isNumeric = true;
            this.txtamount.isReverseSign = false;
            this.txtamount.isTouchable = false;
            this.txtamount.Name = "txtamount";
            this.txtamount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtamount.TextChanged += new System.EventHandler(this.txtamount_TextChanged);
            // 
            // btnAnalysis
            // 
            resources.ApplyResources(this.btnAnalysis, "btnAnalysis");
            this.btnAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAnalysis.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.TabStop = false;
            this.btnAnalysis.Tag = "";
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += new System.EventHandler(this.btnAnalysis_Click);
            // 
            // txtInstrumentNo
            // 
            this.txtInstrumentNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtInstrumentNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtInstrumentNo, "txtInstrumentNo");
            this.txtInstrumentNo.Format = null;
            this.txtInstrumentNo.isAllowNegative = false;
            this.txtInstrumentNo.isAllowSpecialChar = false;
            this.txtInstrumentNo.isNumbersOnly = false;
            this.txtInstrumentNo.isNumeric = false;
            this.txtInstrumentNo.isReverseSign = false;
            this.txtInstrumentNo.isTouchable = false;
            this.txtInstrumentNo.Name = "txtInstrumentNo";
            this.txtInstrumentNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel7
            // 
            resources.ApplyResources(this.atLabel7, "atLabel7");
            this.atLabel7.Editable = false;
            this.atLabel7.Edited = false;
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            // 
            // dtInstrumentDate
            // 
            resources.ApplyResources(this.dtInstrumentDate, "dtInstrumentDate");
            this.dtInstrumentDate.BackColor = System.Drawing.Color.Transparent;
            this.dtInstrumentDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtInstrumentDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtInstrumentDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtInstrumentDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtInstrumentDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtInstrumentDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtInstrumentDate.Checked = true;
            this.dtInstrumentDate.DisableCheckingFinancialPeriod = false;
            this.dtInstrumentDate.DisbaleDateTimeFormat = false;
            this.dtInstrumentDate.DisbaleShortDateTimeFormat = false;
            this.dtInstrumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInstrumentDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtInstrumentDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtInstrumentDate.Name = "dtInstrumentDate";
            this.dtInstrumentDate.Value = new System.DateTime(2019, 5, 25, 14, 38, 15, 620);
            // 
            // atLabel8
            // 
            resources.ApplyResources(this.atLabel8, "atLabel8");
            this.atLabel8.Editable = false;
            this.atLabel8.Edited = false;
            this.atLabel8.Name = "atLabel8";
            this.atLabel8.RequiredField = false;
            // 
            // ContraVoucherView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dtInstrumentDate);
            this.Controls.Add(this.atLabel8);
            this.Controls.Add(this.txtInstrumentNo);
            this.Controls.Add(this.atLabel7);
            this.Controls.Add(this.btnAnalysis);
            this.Controls.Add(this.txtamount);
            this.Controls.Add(this.atLabel6);
            this.Controls.Add(this.txtremarks);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.cmbcashier);
            this.Controls.Add(this.atLabel4);
            this.Controls.Add(this.cmbtoaccount);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.cmbtobranch);
            this.Controls.Add(this.atLabel3);
            this.Controls.Add(this.cmbfromaccount);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.cmbfrombranch);
            this.Controls.Add(this.lblCashier);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.lblExRate);
            this.Controls.Add(this.txtExRate);
            this.Name = "ContraVoucherView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ContraVoucherView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ContraVoucherView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ContraVoucherView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ContraVoucherView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.ContraVoucherView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ContraVoucherView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ContraVoucherView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ContraVoucherView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ContraVoucherView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.ContraVoucherView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ContraVoucherView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ContraVoucherView_atBeforeSearch);
            this.Controls.SetChildIndex(this.txtExRate, 0);
            this.Controls.SetChildIndex(this.lblExRate, 0);
            this.Controls.SetChildIndex(this.cmbCurrency, 0);
            this.Controls.SetChildIndex(this.lblCurrency, 0);
            this.Controls.SetChildIndex(this.lblCashier, 0);
            this.Controls.SetChildIndex(this.cmbfrombranch, 0);
            this.Controls.SetChildIndex(this.atLabel1, 0);
            this.Controls.SetChildIndex(this.cmbfromaccount, 0);
            this.Controls.SetChildIndex(this.atLabel3, 0);
            this.Controls.SetChildIndex(this.cmbtobranch, 0);
            this.Controls.SetChildIndex(this.atLabel2, 0);
            this.Controls.SetChildIndex(this.cmbtoaccount, 0);
            this.Controls.SetChildIndex(this.atLabel4, 0);
            this.Controls.SetChildIndex(this.cmbcashier, 0);
            this.Controls.SetChildIndex(this.atLabel5, 0);
            this.Controls.SetChildIndex(this.txtremarks, 0);
            this.Controls.SetChildIndex(this.atLabel6, 0);
            this.Controls.SetChildIndex(this.txtamount, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.btnAnalysis, 0);
            this.Controls.SetChildIndex(this.atLabel7, 0);
            this.Controls.SetChildIndex(this.txtInstrumentNo, 0);
            this.Controls.SetChildIndex(this.atLabel8, 0);
            this.Controls.SetChildIndex(this.dtInstrumentDate, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.ComboBoxExt cmbCurrency;
        private atACCFramework.UserControls.atLabel lblExRate;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private atACCFramework.UserControls.ComboBoxExt cmbfrombranch;
        private atACCFramework.UserControls.atLabel lblCashier;
        private atACCFramework.UserControls.ComboBoxExt cmbfromaccount;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbtoaccount;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.ComboBoxExt cmbtobranch;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.ComboBoxExt cmbcashier;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.TextBoxExt txtremarks;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.TextBoxExt txtamount;
        private atACCFramework.UserControls.atButton btnAnalysis;
        private atACCFramework.UserControls.TextBoxExt txtInstrumentNo;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.atDateTimePicker dtInstrumentDate;
        private atACCFramework.UserControls.atLabel atLabel8;
    }
}