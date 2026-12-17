namespace atACC.ADM.Masters
{
    partial class CloseCashView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloseCashView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbUser = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlHeader = new atACCFramework.UserControls.atPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtOpeningCash = new atACCFramework.UserControls.TextBoxExt();
            this.pnlDenominations = new System.Windows.Forms.Panel();
            this.lblDenominations = new atACCFramework.UserControls.atLabel();
            this.dgDenominations = new atACCFramework.UserControls.atGridView();
            this.coldnName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colqty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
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
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblCloseCash = new atACCFramework.UserControls.atLabel();
            this.bindDenomination = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlDenominations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDenominations)).BeginInit();
            this.pnlCollected.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenomination)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblCloseCash);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // cmbUser
            // 
            resources.ApplyResources(this.cmbUser, "cmbUser");
            this.cmbUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUser.DropDownHeight = 300;
            this.cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUser.FormattingEnabled = true;
            this.cmbUser.Name = "cmbUser";
            this.cmbUser.SelectedIndexChanged += new System.EventHandler(this.cmbUser_SelectedIndexChanged);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.atLabel1);
            this.pnlHeader.Controls.Add(this.txtOpeningCash);
            this.pnlHeader.Controls.Add(this.cmbUser);
            this.pnlHeader.Controls.Add(this.label1);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            // 
            // atLabel1
            // 
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtOpeningCash
            // 
            resources.ApplyResources(this.txtOpeningCash, "txtOpeningCash");
            this.txtOpeningCash.BackColor = System.Drawing.SystemColors.Window;
            this.txtOpeningCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOpeningCash.Format = null;
            this.txtOpeningCash.isAllowNegative = false;
            this.txtOpeningCash.isAllowSpecialChar = false;
            this.txtOpeningCash.isNumbersOnly = false;
            this.txtOpeningCash.isNumeric = true;
            this.txtOpeningCash.isTouchable = false;
            this.txtOpeningCash.Name = "txtOpeningCash";
            this.txtOpeningCash.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlDenominations
            // 
            this.pnlDenominations.Controls.Add(this.lblDenominations);
            this.pnlDenominations.Controls.Add(this.dgDenominations);
            resources.ApplyResources(this.pnlDenominations, "pnlDenominations");
            this.pnlDenominations.Name = "pnlDenominations";
            // 
            // lblDenominations
            // 
            resources.ApplyResources(this.lblDenominations, "lblDenominations");
            this.lblDenominations.Editable = false;
            this.lblDenominations.Edited = false;
            this.lblDenominations.Name = "lblDenominations";
            this.lblDenominations.RequiredField = false;
            // 
            // dgDenominations
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDenominations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgDenominations, "dgDenominations");
            this.dgDenominations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDenominations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDenominations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDenominations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coldnName,
            this.colqty,
            this.colAmount});
            this.dgDenominations.EnableHeadersVisualStyles = false;
            this.dgDenominations.EnterKeyNavigation = false;
            this.dgDenominations.LastKey = System.Windows.Forms.Keys.None;
            this.dgDenominations.Name = "dgDenominations";
            this.dgDenominations.sGridID = null;
            this.dgDenominations.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDenominations_CellEndEdit);
            // 
            // coldnName
            // 
            this.coldnName.DataPropertyName = "FK_DenominationID";
            this.coldnName.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.coldnName.FillWeight = 136.898F;
            this.coldnName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.coldnName, "coldnName");
            this.coldnName.Name = "coldnName";
            // 
            // colqty
            // 
            this.colqty.DataPropertyName = "Qty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.NullValue = null;
            this.colqty.DefaultCellStyle = dataGridViewCellStyle3;
            this.colqty.FillWeight = 60.9137F;
            resources.ApplyResources(this.colqty, "colqty");
            this.colqty.Name = "colqty";
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Amount";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle4;
            this.colAmount.FillWeight = 102.1883F;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlCollected
            // 
            this.pnlCollected.BackColor = System.Drawing.SystemColors.Window;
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
            resources.ApplyResources(this.pnlCollected, "pnlCollected");
            this.pnlCollected.Name = "pnlCollected";
            // 
            // chkSendEmail
            // 
            resources.ApplyResources(this.chkSendEmail, "chkSendEmail");
            this.chkSendEmail.Name = "chkSendEmail";
            this.chkSendEmail.UseVisualStyleBackColor = true;
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // atLabel7
            // 
            this.atLabel7.Editable = false;
            this.atLabel7.Edited = false;
            resources.ApplyResources(this.atLabel7, "atLabel7");
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel6
            // 
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // atLabel5
            // 
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // txtForeignCurrency
            // 
            resources.ApplyResources(this.txtForeignCurrency, "txtForeignCurrency");
            this.txtForeignCurrency.BackColor = System.Drawing.SystemColors.Window;
            this.txtForeignCurrency.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtForeignCurrency.Format = null;
            this.txtForeignCurrency.isAllowNegative = false;
            this.txtForeignCurrency.isAllowSpecialChar = false;
            this.txtForeignCurrency.isNumbersOnly = false;
            this.txtForeignCurrency.isNumeric = true;
            this.txtForeignCurrency.isTouchable = false;
            this.txtForeignCurrency.Name = "txtForeignCurrency";
            this.txtForeignCurrency.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel4
            // 
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // txtCard
            // 
            resources.ApplyResources(this.txtCard, "txtCard");
            this.txtCard.BackColor = System.Drawing.SystemColors.Window;
            this.txtCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCard.Format = null;
            this.txtCard.isAllowNegative = false;
            this.txtCard.isAllowSpecialChar = false;
            this.txtCard.isNumbersOnly = false;
            this.txtCard.isNumeric = true;
            this.txtCard.isTouchable = false;
            this.txtCard.Name = "txtCard";
            this.txtCard.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel3
            // 
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // txtDiscountCoupen
            // 
            resources.ApplyResources(this.txtDiscountCoupen, "txtDiscountCoupen");
            this.txtDiscountCoupen.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscountCoupen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiscountCoupen.Format = null;
            this.txtDiscountCoupen.isAllowNegative = false;
            this.txtDiscountCoupen.isAllowSpecialChar = false;
            this.txtDiscountCoupen.isNumbersOnly = false;
            this.txtDiscountCoupen.isNumeric = true;
            this.txtDiscountCoupen.isTouchable = false;
            this.txtDiscountCoupen.Name = "txtDiscountCoupen";
            this.txtDiscountCoupen.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // txtCashCollected
            // 
            resources.ApplyResources(this.txtCashCollected, "txtCashCollected");
            this.txtCashCollected.BackColor = System.Drawing.SystemColors.Window;
            this.txtCashCollected.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCashCollected.Format = null;
            this.txtCashCollected.isAllowNegative = false;
            this.txtCashCollected.isAllowSpecialChar = false;
            this.txtCashCollected.isNumbersOnly = false;
            this.txtCashCollected.isNumeric = true;
            this.txtCashCollected.isTouchable = false;
            this.txtCashCollected.Name = "txtCashCollected";
            this.txtCashCollected.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlButtons
            // 
            resources.ApplyResources(this.pnlButtons, "pnlButtons");
            this.pnlButtons.BackColor = System.Drawing.SystemColors.Window;
            this.pnlButtons.Controls.Add(this.btnEmail);
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Controls.Add(this.btnShow);
            this.pnlButtons.Controls.Add(this.btnSettings);
            this.pnlButtons.Controls.Add(this.btnSearch);
            this.pnlButtons.Controls.Add(this.btnUpdate);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnEmail
            // 
            this.btnEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnEmail.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnEmail, "btnEmail");
            this.btnEmail.ForeColor = System.Drawing.Color.White;
            this.btnEmail.Name = "btnEmail";
            this.btnEmail.UseVisualStyleBackColor = false;
            this.btnEmail.Click += new System.EventHandler(this.btnEmail_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.FlatAppearance.BorderSize = 0;
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSettings.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.btnUpdate, "btnUpdate");
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // lblCloseCash
            // 
            resources.ApplyResources(this.lblCloseCash, "lblCloseCash");
            this.lblCloseCash.Editable = false;
            this.lblCloseCash.Edited = false;
            this.lblCloseCash.Name = "lblCloseCash";
            this.lblCloseCash.RequiredField = false;
            // 
            // CloseCashView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlDenominations);
            this.Controls.Add(this.pnlCollected);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlButtons);
            this.Name = "CloseCashView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CloseCashView_atPreviewClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.CloseCashView_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.CloseCashView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.CloseCashView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlButtons, 0);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlCollected, 0);
            this.Controls.SetChildIndex(this.pnlDenominations, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlDenominations.ResumeLayout(false);
            this.pnlDenominations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDenominations)).EndInit();
            this.pnlCollected.ResumeLayout(false);
            this.pnlCollected.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenomination)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.ComboBoxExt cmbUser;
        private atACCFramework.UserControls.atPanel pnlHeader;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtOpeningCash;
        private System.Windows.Forms.Panel pnlDenominations;
        private atACCFramework.UserControls.atGridView dgDenominations;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlCollected;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.TextBoxExt txtForeignCurrency;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.TextBoxExt txtCard;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtDiscountCoupen;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtCashCollected;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atPanel pnlButtons;
        private atACCFramework.UserControls.atButton btnSettings;
        private atACCFramework.UserControls.atButton btnSearch;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atButton btnUpdate;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.atButton btnShow;
        private System.Windows.Forms.Panel panel1;
        private atACCFramework.UserControls.atLabel lblDenominations;
        private System.Windows.Forms.BindingSource bindDenomination;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atButton btnClear;
        private System.Windows.Forms.CheckBox chkSendEmail;
        private System.Windows.Forms.DataGridViewComboBoxColumn coldnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private atACCFramework.UserControls.atLabel lblCloseCash;
        private atACCFramework.UserControls.atButton btnEmail;
    }
}