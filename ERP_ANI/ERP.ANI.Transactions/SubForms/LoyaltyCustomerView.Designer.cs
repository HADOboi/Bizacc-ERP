namespace atACC.ANI.Transactions
{
    partial class LoyaltyCustomerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoyaltyCustomerView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtCustomerName = new atACCFramework.UserControls.TextBoxExt();
            this.txtMobileNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblMobileNumber = new atACCFramework.UserControls.atLabel();
            this.txtAddress1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress1 = new atACCFramework.UserControls.atLabel();
            this.txtAddress2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress2 = new atACCFramework.UserControls.atLabel();
            this.txtAddress3 = new atACCFramework.UserControls.TextBoxExt();
            this.cmbAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblAccount = new atACCFramework.UserControls.atLabel();
            this.bindCard = new System.Windows.Forms.BindingSource(this.components);
            this.lblCustomerName = new atACCFramework.UserControls.atLabel();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgCards = new atACCFramework.UserControls.atGridView();
            this.ColCardNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardTypes = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colCardStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lblAddress3 = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.btnGenerateCard = new atACCFramework.UserControls.atButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.cmbMultirate = new atACCFramework.UserControls.ComboBoxExt();
            this.lblmultiratecap = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCard)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgCards)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // txtCustomerName
            // 
            resources.ApplyResources(this.txtCustomerName, "txtCustomerName");
            this.txtCustomerName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerName.Format = null;
            this.errProvider.SetIconAlignment(this.txtCustomerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCustomerName.IconAlignment"))));
            this.txtCustomerName.isAllowNegative = false;
            this.txtCustomerName.isAllowSpecialChar = false;
            this.txtCustomerName.isNumbersOnly = false;
            this.txtCustomerName.isNumeric = false;
            this.txtCustomerName.isTouchable = true;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMobileNumber
            // 
            resources.ApplyResources(this.txtMobileNumber, "txtMobileNumber");
            this.txtMobileNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobileNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMobileNumber.Format = null;
            this.errProvider.SetIconAlignment(this.txtMobileNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMobileNumber.IconAlignment"))));
            this.txtMobileNumber.isAllowNegative = false;
            this.txtMobileNumber.isAllowSpecialChar = false;
            this.txtMobileNumber.isNumbersOnly = false;
            this.txtMobileNumber.isNumeric = false;
            this.txtMobileNumber.isTouchable = true;
            this.txtMobileNumber.Name = "txtMobileNumber";
            this.txtMobileNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMobileNumber
            // 
            resources.ApplyResources(this.lblMobileNumber, "lblMobileNumber");
            this.errProvider.SetIconAlignment(this.lblMobileNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMobileNumber.IconAlignment"))));
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.RequiredField = false;
            // 
            // txtAddress1
            // 
            resources.ApplyResources(this.txtAddress1, "txtAddress1");
            this.txtAddress1.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress1.Format = null;
            this.errProvider.SetIconAlignment(this.txtAddress1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAddress1.IconAlignment"))));
            this.txtAddress1.isAllowNegative = false;
            this.txtAddress1.isAllowSpecialChar = false;
            this.txtAddress1.isNumbersOnly = false;
            this.txtAddress1.isNumeric = false;
            this.txtAddress1.isTouchable = true;
            this.txtAddress1.Name = "txtAddress1";
            this.txtAddress1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAddress1
            // 
            resources.ApplyResources(this.lblAddress1, "lblAddress1");
            this.errProvider.SetIconAlignment(this.lblAddress1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAddress1.IconAlignment"))));
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.RequiredField = false;
            // 
            // txtAddress2
            // 
            resources.ApplyResources(this.txtAddress2, "txtAddress2");
            this.txtAddress2.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress2.Format = null;
            this.errProvider.SetIconAlignment(this.txtAddress2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAddress2.IconAlignment"))));
            this.txtAddress2.isAllowNegative = false;
            this.txtAddress2.isAllowSpecialChar = false;
            this.txtAddress2.isNumbersOnly = false;
            this.txtAddress2.isNumeric = false;
            this.txtAddress2.isTouchable = true;
            this.txtAddress2.Name = "txtAddress2";
            this.txtAddress2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAddress2
            // 
            resources.ApplyResources(this.lblAddress2, "lblAddress2");
            this.errProvider.SetIconAlignment(this.lblAddress2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAddress2.IconAlignment"))));
            this.lblAddress2.Name = "lblAddress2";
            this.lblAddress2.RequiredField = false;
            // 
            // txtAddress3
            // 
            resources.ApplyResources(this.txtAddress3, "txtAddress3");
            this.txtAddress3.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress3.Format = null;
            this.errProvider.SetIconAlignment(this.txtAddress3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAddress3.IconAlignment"))));
            this.txtAddress3.isAllowNegative = false;
            this.txtAddress3.isAllowSpecialChar = false;
            this.txtAddress3.isNumbersOnly = false;
            this.txtAddress3.isNumeric = false;
            this.txtAddress3.isTouchable = true;
            this.txtAddress3.Name = "txtAddress3";
            this.txtAddress3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbAccount
            // 
            resources.ApplyResources(this.cmbAccount, "cmbAccount");
            this.cmbAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccount.DropDownHeight = 300;
            this.cmbAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAccount.IconAlignment"))));
            this.cmbAccount.Name = "cmbAccount";
            // 
            // chkActive
            // 
            resources.ApplyResources(this.chkActive, "chkActive");
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Name = "chkActive";
            this.chkActive.UseVisualStyleBackColor = true;
            // 
            // lblAccount
            // 
            resources.ApplyResources(this.lblAccount, "lblAccount");
            this.errProvider.SetIconAlignment(this.lblAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAccount.IconAlignment"))));
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.RequiredField = false;
            // 
            // lblCustomerName
            // 
            resources.ApplyResources(this.lblCustomerName, "lblCustomerName");
            this.errProvider.SetIconAlignment(this.lblCustomerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomerName.IconAlignment"))));
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.RequiredField = false;
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.Controls.Add(this.dgCards);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // dgCards
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgCards.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgCards.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgCards.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgCards, "dgCards");
            this.dgCards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgCards.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColCardNo,
            this.colCardTypes,
            this.colCardStatus});
            this.dgCards.EnableHeadersVisualStyles = false;
            this.dgCards.EnterKeyNavigation = false;
            this.dgCards.LastKey = System.Windows.Forms.Keys.None;
            this.dgCards.Name = "dgCards";
            this.dgCards.sGridID = null;
            // 
            // ColCardNo
            // 
            this.ColCardNo.DataPropertyName = "CardNo";
            this.ColCardNo.FillWeight = 100.9859F;
            resources.ApplyResources(this.ColCardNo, "ColCardNo");
            this.ColCardNo.Name = "ColCardNo";
            // 
            // colCardTypes
            // 
            this.colCardTypes.DataPropertyName = "FK_MVCardTypes";
            this.colCardTypes.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colCardTypes.FillWeight = 138.1004F;
            this.colCardTypes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colCardTypes, "colCardTypes");
            this.colCardTypes.Name = "colCardTypes";
            // 
            // colCardStatus
            // 
            this.colCardStatus.DataPropertyName = "FK_MVCardStatus";
            this.colCardStatus.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colCardStatus.FillWeight = 60.9137F;
            this.colCardStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colCardStatus, "colCardStatus");
            this.colCardStatus.Name = "colCardStatus";
            // 
            // lblAddress3
            // 
            resources.ApplyResources(this.lblAddress3, "lblAddress3");
            this.errProvider.SetIconAlignment(this.lblAddress3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAddress3.IconAlignment"))));
            this.lblAddress3.Name = "lblAddress3";
            this.lblAddress3.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // btnGenerateCard
            // 
            this.btnGenerateCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnGenerateCard.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnGenerateCard, "btnGenerateCard");
            this.btnGenerateCard.ForeColor = System.Drawing.Color.White;
            this.btnGenerateCard.Name = "btnGenerateCard";
            this.btnGenerateCard.UseVisualStyleBackColor = false;
            this.btnGenerateCard.Click += new System.EventHandler(this.btnGenerateCard_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.cmbMultirate);
            this.pnlMain.Controls.Add(this.lblmultiratecap);
            this.pnlMain.Controls.Add(this.btnGenerateCard);
            this.pnlMain.Controls.Add(this.lblAddress1);
            this.pnlMain.Controls.Add(this.cmbAccount);
            this.pnlMain.Controls.Add(this.lblMobileNumber);
            this.pnlMain.Controls.Add(this.lblAccount);
            this.pnlMain.Controls.Add(this.lblAddress2);
            this.pnlMain.Controls.Add(this.txtCustomerName);
            this.pnlMain.Controls.Add(this.txtAddress3);
            this.pnlMain.Controls.Add(this.lblCustomerName);
            this.pnlMain.Controls.Add(this.txtAddress2);
            this.pnlMain.Controls.Add(this.chkActive);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblAddress3);
            this.pnlMain.Controls.Add(this.txtAddress1);
            this.pnlMain.Controls.Add(this.txtMobileNumber);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // cmbMultirate
            // 
            resources.ApplyResources(this.cmbMultirate, "cmbMultirate");
            this.cmbMultirate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMultirate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMultirate.DropDownHeight = 300;
            this.cmbMultirate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMultirate.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbMultirate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMultirate.IconAlignment"))));
            this.cmbMultirate.Name = "cmbMultirate";
            // 
            // lblmultiratecap
            // 
            resources.ApplyResources(this.lblmultiratecap, "lblmultiratecap");
            this.errProvider.SetIconAlignment(this.lblmultiratecap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblmultiratecap.IconAlignment"))));
            this.lblmultiratecap.Name = "lblmultiratecap";
            this.lblmultiratecap.RequiredField = false;
            // 
            // LoyaltyCustomerView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlMain);
            this.Name = "LoyaltyCustomerView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LoyaltyCustomerView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LoyaltyCustomerView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.LoyaltyCustomerView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LoyaltyCustomerView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LoyaltyCustomerView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.LoyaltyCustomerView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.LoyaltyCustomerView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LoyaltyCustomerView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LoyaltyCustomerView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LoyaltyCustomerView_atBeforeSearch);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LoyaltyCustomerView_KeyDown);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlGrid, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCard)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgCards)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtCustomerName;
        private atACCFramework.UserControls.TextBoxExt txtMobileNumber;
        private atACCFramework.UserControls.atLabel lblMobileNumber;
        private atACCFramework.UserControls.TextBoxExt txtAddress1;
        private atACCFramework.UserControls.atLabel lblAddress1;
        private atACCFramework.UserControls.TextBoxExt txtAddress2;
        private atACCFramework.UserControls.atLabel lblAddress2;
        private atACCFramework.UserControls.TextBoxExt txtAddress3;
        private atACCFramework.UserControls.ComboBoxExt cmbAccount;
        private System.Windows.Forms.CheckBox chkActive;
        private atACCFramework.UserControls.atLabel lblAccount;
        private System.Windows.Forms.BindingSource bindCard;
        private atACCFramework.UserControls.atLabel lblCustomerName;
        private System.Windows.Forms.Panel pnlGrid;
        private atACCFramework.UserControls.atGridView dgCards;
        private atACCFramework.UserControls.atLabel lblAddress3;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atButton btnGenerateCard;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCardNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn colCardTypes;
        private System.Windows.Forms.DataGridViewComboBoxColumn colCardStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbMultirate;
        private atACCFramework.UserControls.atLabel lblmultiratecap;
    }
}