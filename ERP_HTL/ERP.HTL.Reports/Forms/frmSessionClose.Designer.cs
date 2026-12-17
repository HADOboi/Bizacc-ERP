namespace atACC.HTL.Reports
{
    partial class frmSessionClose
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCloseCash = new atACCFramework.UserControls.atLabel();
            this.pnlMainDetails = new atACCFramework.UserControls.atPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtOpeningCash = new atACCFramework.UserControls.TextBoxExt();
            this.cmbUser = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlDenominations = new System.Windows.Forms.Panel();
            this.lblDenominations = new atACCFramework.UserControls.atLabel();
            this.dgDenominations = new atACCFramework.UserControls.atGridView();
            this.coldnName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colqty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCollected = new atACCFramework.UserControls.atPanel();
            this.chkSendEmail = new System.Windows.Forms.CheckBox();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.txtForeignCurrency = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.txtCard = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtDiscountCoupen = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtCashCollected = new atACCFramework.UserControls.TextBoxExt();
            this.pnlButtons = new atACCFramework.UserControls.atPanel();
            this.btnEmail = new atACCFramework.UserControls.atButton();
            this.btnClear = new atACCFramework.UserControls.atButton();
            this.btnShow = new atACCFramework.UserControls.atButton();
            this.btnSettings = new atACCFramework.UserControls.atButton();
            this.btnSearch = new atACCFramework.UserControls.atButton();
            this.btnUpdate = new atACCFramework.UserControls.atButton();
            this.bindDenomination = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMainDetails.SuspendLayout();
            this.pnlDenominations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDenominations)).BeginInit();
            this.pnlCollected.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenomination)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.Location = new System.Drawing.Point(2, 520);
            this.pnlBottom.Size = new System.Drawing.Size(627, 43);
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblCloseCash);
            // 
            // lblCloseCash
            // 
            this.lblCloseCash.AutoSize = true;
            this.lblCloseCash.Font = new System.Drawing.Font("Open Sans", 15.75F);
            this.lblCloseCash.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCloseCash.Location = new System.Drawing.Point(3, 2);
            this.lblCloseCash.Name = "lblCloseCash";
            this.lblCloseCash.RequiredField = false;
            this.lblCloseCash.Size = new System.Drawing.Size(145, 28);
            this.lblCloseCash.TabIndex = 1;
            this.lblCloseCash.Text = "Close Session";
            // 
            // pnlMainDetails
            // 
            this.pnlMainDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMainDetails.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMainDetails.Controls.Add(this.atLabel1);
            this.pnlMainDetails.Controls.Add(this.txtOpeningCash);
            this.pnlMainDetails.Controls.Add(this.cmbUser);
            this.pnlMainDetails.Controls.Add(this.label1);
            this.pnlMainDetails.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMainDetails.Location = new System.Drawing.Point(2, 40);
            this.pnlMainDetails.Name = "pnlMainDetails";
            this.pnlMainDetails.Size = new System.Drawing.Size(627, 60);
            this.pnlMainDetails.TabIndex = 2;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(310, 23);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(97, 18);
            this.atLabel1.TabIndex = 128;
            this.atLabel1.Text = "Opening Cash :";
            this.atLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtOpeningCash
            // 
            this.txtOpeningCash.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOpeningCash.BackColor = System.Drawing.SystemColors.Window;
            this.txtOpeningCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOpeningCash.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtOpeningCash.Format = null;
            this.txtOpeningCash.isAllowNegative = false;
            this.txtOpeningCash.isAllowSpecialChar = false;
            this.txtOpeningCash.isNumbersOnly = false;
            this.txtOpeningCash.isNumeric = true;
            this.txtOpeningCash.isTouchable = false;
            this.txtOpeningCash.Location = new System.Drawing.Point(413, 27);
            this.txtOpeningCash.Name = "txtOpeningCash";
            this.txtOpeningCash.Size = new System.Drawing.Size(199, 18);
            this.txtOpeningCash.TabIndex = 127;
            this.txtOpeningCash.Text = "0";
            this.txtOpeningCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtOpeningCash.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtOpeningCash.WaterMark = null;
            // 
            // cmbUser
            // 
            this.cmbUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUser.DropDownHeight = 300;
            this.cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbUser.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbUser.FormattingEnabled = true;
            this.cmbUser.IntegralHeight = false;
            this.cmbUser.Location = new System.Drawing.Point(115, 20);
            this.cmbUser.Name = "cmbUser";
            this.cmbUser.Size = new System.Drawing.Size(181, 26);
            this.cmbUser.TabIndex = 126;
            this.cmbUser.SelectedIndexChanged += new System.EventHandler(this.cmbUser_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(29, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 18);
            this.label1.TabIndex = 125;
            this.label1.Text = "User Name :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlDenominations
            // 
            this.pnlDenominations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDenominations.Controls.Add(this.lblDenominations);
            this.pnlDenominations.Controls.Add(this.dgDenominations);
            this.pnlDenominations.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.pnlDenominations.Location = new System.Drawing.Point(2, 99);
            this.pnlDenominations.Name = "pnlDenominations";
            this.pnlDenominations.Size = new System.Drawing.Size(627, 253);
            this.pnlDenominations.TabIndex = 125;
            // 
            // lblDenominations
            // 
            this.lblDenominations.AutoSize = true;
            this.lblDenominations.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblDenominations.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDenominations.Location = new System.Drawing.Point(5, 1);
            this.lblDenominations.Name = "lblDenominations";
            this.lblDenominations.RequiredField = false;
            this.lblDenominations.Size = new System.Drawing.Size(100, 18);
            this.lblDenominations.TabIndex = 125;
            this.lblDenominations.Text = "Denominations";
            this.lblDenominations.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgDenominations
            // 
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDenominations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgDenominations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgDenominations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDenominations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgDenominations.ColumnHeadersHeight = 40;
            this.dgDenominations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDenominations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coldnName,
            this.colqty,
            this.colAmount});
            this.dgDenominations.EnableHeadersVisualStyles = false;
            this.dgDenominations.EnterKeyNavigation = false;
            this.dgDenominations.LastKey = System.Windows.Forms.Keys.None;
            this.dgDenominations.Location = new System.Drawing.Point(4, 21);
            this.dgDenominations.Name = "dgDenominations";
            this.dgDenominations.sGridID = null;
            this.dgDenominations.Size = new System.Drawing.Size(620, 227);
            this.dgDenominations.TabIndex = 2;
            this.dgDenominations.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDenominations_CellEndEdit);
            // 
            // coldnName
            // 
            this.coldnName.DataPropertyName = "FK_DenominationID";
            this.coldnName.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.coldnName.FillWeight = 136.898F;
            this.coldnName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.coldnName.HeaderText = "Name";
            this.coldnName.Name = "coldnName";
            // 
            // colqty
            // 
            this.colqty.DataPropertyName = "Qty";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.Format = "N0";
            dataGridViewCellStyle11.NullValue = null;
            this.colqty.DefaultCellStyle = dataGridViewCellStyle11;
            this.colqty.FillWeight = 60.9137F;
            this.colqty.HeaderText = "Qty";
            this.colqty.Name = "colqty";
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Amount";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle12;
            this.colAmount.FillWeight = 102.1883F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // pnlCollected
            // 
            this.pnlCollected.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCollected.Controls.Add(this.pnlButtons);
            this.pnlCollected.Controls.Add(this.chkSendEmail);
            this.pnlCollected.Controls.Add(this.cmbStatus);
            this.pnlCollected.Controls.Add(this.atLabel7);
            this.pnlCollected.Controls.Add(this.txtRemarks);
            this.pnlCollected.Controls.Add(this.atLabel6);
            this.pnlCollected.Controls.Add(this.atLabel5);
            this.pnlCollected.Controls.Add(this.txtForeignCurrency);
            this.pnlCollected.Controls.Add(this.atLabel4);
            this.pnlCollected.Controls.Add(this.txtCard);
            this.pnlCollected.Controls.Add(this.atLabel3);
            this.pnlCollected.Controls.Add(this.txtDiscountCoupen);
            this.pnlCollected.Controls.Add(this.atLabel2);
            this.pnlCollected.Controls.Add(this.txtCashCollected);
            this.pnlCollected.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.pnlCollected.Location = new System.Drawing.Point(2, 349);
            this.pnlCollected.Name = "pnlCollected";
            this.pnlCollected.Size = new System.Drawing.Size(625, 214);
            this.pnlCollected.TabIndex = 126;
            // 
            // chkSendEmail
            // 
            this.chkSendEmail.AutoSize = true;
            this.chkSendEmail.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.chkSendEmail.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkSendEmail.Location = new System.Drawing.Point(9, 139);
            this.chkSendEmail.Name = "chkSendEmail";
            this.chkSendEmail.Size = new System.Drawing.Size(92, 22);
            this.chkSendEmail.TabIndex = 137;
            this.chkSendEmail.Text = "Send Email";
            this.chkSendEmail.UseVisualStyleBackColor = true;
            this.chkSendEmail.Visible = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.IntegralHeight = false;
            this.cmbStatus.Location = new System.Drawing.Point(358, 137);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(250, 26);
            this.cmbStatus.TabIndex = 136;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // atLabel7
            // 
            this.atLabel7.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel7.Location = new System.Drawing.Point(161, 140);
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            this.atLabel7.Size = new System.Drawing.Size(191, 19);
            this.atLabel7.TabIndex = 135;
            this.atLabel7.Text = "Status :";
            this.atLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Location = new System.Drawing.Point(358, 114);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(250, 18);
            this.txtRemarks.TabIndex = 134;
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRemarks.WaterMark = null;
            // 
            // atLabel6
            // 
            this.atLabel6.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel6.Location = new System.Drawing.Point(177, 114);
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            this.atLabel6.Size = new System.Drawing.Size(175, 19);
            this.atLabel6.TabIndex = 133;
            this.atLabel6.Text = "Remarks :";
            this.atLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // atLabel5
            // 
            this.atLabel5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel5.Location = new System.Drawing.Point(177, 88);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            this.atLabel5.Size = new System.Drawing.Size(175, 19);
            this.atLabel5.TabIndex = 132;
            this.atLabel5.Text = "Foreign Currency Collected :";
            this.atLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtForeignCurrency
            // 
            this.txtForeignCurrency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtForeignCurrency.BackColor = System.Drawing.SystemColors.Window;
            this.txtForeignCurrency.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtForeignCurrency.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtForeignCurrency.Format = null;
            this.txtForeignCurrency.isAllowNegative = false;
            this.txtForeignCurrency.isAllowSpecialChar = false;
            this.txtForeignCurrency.isNumbersOnly = false;
            this.txtForeignCurrency.isNumeric = true;
            this.txtForeignCurrency.isTouchable = false;
            this.txtForeignCurrency.Location = new System.Drawing.Point(358, 88);
            this.txtForeignCurrency.Name = "txtForeignCurrency";
            this.txtForeignCurrency.Size = new System.Drawing.Size(250, 18);
            this.txtForeignCurrency.TabIndex = 131;
            this.txtForeignCurrency.Text = "0";
            this.txtForeignCurrency.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtForeignCurrency.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtForeignCurrency.WaterMark = null;
            // 
            // atLabel4
            // 
            this.atLabel4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel4.Location = new System.Drawing.Point(177, 62);
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            this.atLabel4.Size = new System.Drawing.Size(175, 19);
            this.atLabel4.TabIndex = 130;
            this.atLabel4.Text = "Card Collected :";
            this.atLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCard
            // 
            this.txtCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCard.BackColor = System.Drawing.SystemColors.Window;
            this.txtCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCard.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtCard.Format = null;
            this.txtCard.isAllowNegative = false;
            this.txtCard.isAllowSpecialChar = false;
            this.txtCard.isNumbersOnly = false;
            this.txtCard.isNumeric = true;
            this.txtCard.isTouchable = false;
            this.txtCard.Location = new System.Drawing.Point(358, 62);
            this.txtCard.Name = "txtCard";
            this.txtCard.Size = new System.Drawing.Size(250, 18);
            this.txtCard.TabIndex = 129;
            this.txtCard.Text = "0";
            this.txtCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCard.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCard.WaterMark = null;
            // 
            // atLabel3
            // 
            this.atLabel3.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel3.Location = new System.Drawing.Point(177, 36);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(175, 19);
            this.atLabel3.TabIndex = 128;
            this.atLabel3.Text = "Discount Coupen Collected :";
            this.atLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDiscountCoupen
            // 
            this.txtDiscountCoupen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiscountCoupen.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscountCoupen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiscountCoupen.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtDiscountCoupen.Format = null;
            this.txtDiscountCoupen.isAllowNegative = false;
            this.txtDiscountCoupen.isAllowSpecialChar = false;
            this.txtDiscountCoupen.isNumbersOnly = false;
            this.txtDiscountCoupen.isNumeric = true;
            this.txtDiscountCoupen.isTouchable = false;
            this.txtDiscountCoupen.Location = new System.Drawing.Point(358, 36);
            this.txtDiscountCoupen.Name = "txtDiscountCoupen";
            this.txtDiscountCoupen.Size = new System.Drawing.Size(250, 18);
            this.txtDiscountCoupen.TabIndex = 127;
            this.txtDiscountCoupen.Text = "0";
            this.txtDiscountCoupen.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDiscountCoupen.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDiscountCoupen.WaterMark = null;
            // 
            // atLabel2
            // 
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(177, 10);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(175, 19);
            this.atLabel2.TabIndex = 126;
            this.atLabel2.Text = "Cash Collected :";
            this.atLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCashCollected
            // 
            this.txtCashCollected.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCashCollected.BackColor = System.Drawing.SystemColors.Window;
            this.txtCashCollected.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCashCollected.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtCashCollected.Format = null;
            this.txtCashCollected.isAllowNegative = false;
            this.txtCashCollected.isAllowSpecialChar = false;
            this.txtCashCollected.isNumbersOnly = false;
            this.txtCashCollected.isNumeric = true;
            this.txtCashCollected.isTouchable = false;
            this.txtCashCollected.Location = new System.Drawing.Point(358, 10);
            this.txtCashCollected.Name = "txtCashCollected";
            this.txtCashCollected.Size = new System.Drawing.Size(250, 18);
            this.txtCashCollected.TabIndex = 125;
            this.txtCashCollected.Text = "0";
            this.txtCashCollected.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCashCollected.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCashCollected.WaterMark = null;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlButtons.BackColor = System.Drawing.SystemColors.Window;
            this.pnlButtons.Controls.Add(this.btnEmail);
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Controls.Add(this.btnShow);
            this.pnlButtons.Controls.Add(this.btnSettings);
            this.pnlButtons.Controls.Add(this.btnSearch);
            this.pnlButtons.Controls.Add(this.btnUpdate);
            this.pnlButtons.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.pnlButtons.Location = new System.Drawing.Point(1, 171);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(622, 43);
            this.pnlButtons.TabIndex = 136;
            // 
            // btnEmail
            // 
            this.btnEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnEmail.FlatAppearance.BorderSize = 0;
            this.btnEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmail.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEmail.ForeColor = System.Drawing.Color.White;
            this.btnEmail.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnEmail.Location = new System.Drawing.Point(490, 3);
            this.btnEmail.Name = "btnEmail";
            this.btnEmail.Size = new System.Drawing.Size(93, 35);
            this.btnEmail.TabIndex = 8;
            this.btnEmail.Text = "Email";
            this.btnEmail.UseVisualStyleBackColor = false;
            this.btnEmail.Visible = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClear.Location = new System.Drawing.Point(200, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(93, 35);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "C&lear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnShow.Enabled = false;
            this.btnShow.FlatAppearance.BorderSize = 0;
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnShow.Location = new System.Drawing.Point(297, 3);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(93, 35);
            this.btnShow.TabIndex = 6;
            this.btnShow.Text = "&Show";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSettings.Location = new System.Drawing.Point(6, 3);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(93, 35);
            this.btnSettings.TabIndex = 5;
            this.btnSettings.Text = "Se&ttings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSearch.Location = new System.Drawing.Point(103, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(93, 35);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Se&arch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdate.Enabled = false;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnUpdate.Location = new System.Drawing.Point(394, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(93, 35);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // frmSessionClose
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(631, 565);
            this.Controls.Add(this.pnlCollected);
            this.Controls.Add(this.pnlDenominations);
            this.Controls.Add(this.pnlMainDetails);
            this.Name = "frmSessionClose";
            this.Text = "frmSessionClose";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmSessionClose_atPreviewClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmSessionClose_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmSessionClose_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmSessionClose_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMainDetails, 0);
            this.Controls.SetChildIndex(this.pnlDenominations, 0);
            this.Controls.SetChildIndex(this.pnlCollected, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMainDetails.ResumeLayout(false);
            this.pnlMainDetails.PerformLayout();
            this.pnlDenominations.ResumeLayout(false);
            this.pnlDenominations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDenominations)).EndInit();
            this.pnlCollected.ResumeLayout(false);
            this.pnlCollected.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindDenomination)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblCloseCash;
        private atACCFramework.UserControls.atPanel pnlMainDetails;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtOpeningCash;
        private atACCFramework.UserControls.ComboBoxExt cmbUser;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlDenominations;
        private atACCFramework.UserControls.atLabel lblDenominations;
        private atACCFramework.UserControls.atGridView dgDenominations;
        private System.Windows.Forms.DataGridViewComboBoxColumn coldnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private atACCFramework.UserControls.atPanel pnlCollected;
        private System.Windows.Forms.CheckBox chkSendEmail;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.TextBoxExt txtForeignCurrency;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.TextBoxExt txtCard;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtDiscountCoupen;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtCashCollected;
        private atACCFramework.UserControls.atPanel pnlButtons;
        private atACCFramework.UserControls.atButton btnEmail;
        private atACCFramework.UserControls.atButton btnClear;
        private atACCFramework.UserControls.atButton btnShow;
        private atACCFramework.UserControls.atButton btnSettings;
        private atACCFramework.UserControls.atButton btnSearch;
        private atACCFramework.UserControls.atButton btnUpdate;
        private System.Windows.Forms.BindingSource bindDenomination;
    }
}