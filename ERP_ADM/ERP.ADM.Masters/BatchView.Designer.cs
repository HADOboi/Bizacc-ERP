namespace atACC.ADM.Masters
{
    partial class BatchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BatchView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.dtExpiryDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtManufacturingDate = new atACCFramework.UserControls.atDateTimePicker();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.txtMinimumSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.txtBarcode = new atACCFramework.UserControls.TextBoxExt();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.lblMinimumSalesRate = new atACCFramework.UserControls.atLabel();
            this.lblExpiryDate = new atACCFramework.UserControls.atLabel();
            this.lblSalesRate = new atACCFramework.UserControls.atLabel();
            this.lblPurchaseRate = new atACCFramework.UserControls.atLabel();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.lblManufacturingDate = new atACCFramework.UserControls.atLabel();
            this.txtMRP = new atACCFramework.UserControls.TextBoxExt();
            this.txtBatchName = new atACCFramework.UserControls.TextBoxExt();
            this.txtPurchaseRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.txtBatchCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblBatchCode = new atACCFramework.UserControls.atLabel();
            this.lblBatchName = new atACCFramework.UserControls.atLabel();
            this.lblMRP = new atACCFramework.UserControls.atLabel();
            this.atGradientPanel1 = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.dtExpiryDate);
            this.pnlMain.Controls.Add(this.dtManufacturingDate);
            this.pnlMain.Controls.Add(this.txtSalesRate);
            this.pnlMain.Controls.Add(this.txtMinimumSalesRate);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.txtBarcode);
            this.pnlMain.Controls.Add(this.txtDescription);
            this.pnlMain.Controls.Add(this.lblMinimumSalesRate);
            this.pnlMain.Controls.Add(this.lblExpiryDate);
            this.pnlMain.Controls.Add(this.lblSalesRate);
            this.pnlMain.Controls.Add(this.lblPurchaseRate);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.lblManufacturingDate);
            this.pnlMain.Controls.Add(this.txtMRP);
            this.pnlMain.Controls.Add(this.txtBatchName);
            this.pnlMain.Controls.Add(this.txtPurchaseRate);
            this.pnlMain.Controls.Add(this.lblProductName);
            this.pnlMain.Controls.Add(this.txtBatchCode);
            this.pnlMain.Controls.Add(this.txtProductName);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblBatchCode);
            this.pnlMain.Controls.Add(this.lblBatchName);
            this.pnlMain.Controls.Add(this.lblMRP);
            this.pnlMain.Name = "pnlMain";
            // 
            // dtExpiryDate
            // 
            resources.ApplyResources(this.dtExpiryDate, "dtExpiryDate");
            this.dtExpiryDate.DisbaleDateTimeFormat = false;
            this.dtExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtExpiryDate.Name = "dtExpiryDate";
            this.dtExpiryDate.ShowCheckBox = true;
            // 
            // dtManufacturingDate
            // 
            resources.ApplyResources(this.dtManufacturingDate, "dtManufacturingDate");
            this.dtManufacturingDate.DisbaleDateTimeFormat = false;
            this.dtManufacturingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtManufacturingDate.Name = "dtManufacturingDate";
            this.dtManufacturingDate.ShowCheckBox = true;
            // 
            // txtSalesRate
            // 
            this.txtSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSalesRate, "txtSalesRate");
            this.txtSalesRate.Format = null;
            this.txtSalesRate.isAllowNegative = false;
            this.txtSalesRate.isAllowSpecialChar = false;
            this.txtSalesRate.isNumbersOnly = false;
            this.txtSalesRate.isNumeric = true;
            this.txtSalesRate.isTouchable = false;
            this.txtSalesRate.Name = "txtSalesRate";
            this.txtSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRate.Validated += new System.EventHandler(this.txtSalesRate_Validated);
            // 
            // txtMinimumSalesRate
            // 
            this.txtMinimumSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtMinimumSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtMinimumSalesRate, "txtMinimumSalesRate");
            this.txtMinimumSalesRate.Format = null;
            this.txtMinimumSalesRate.isAllowNegative = false;
            this.txtMinimumSalesRate.isAllowSpecialChar = false;
            this.txtMinimumSalesRate.isNumbersOnly = false;
            this.txtMinimumSalesRate.isNumeric = true;
            this.txtMinimumSalesRate.isTouchable = false;
            this.txtMinimumSalesRate.Name = "txtMinimumSalesRate";
            this.txtMinimumSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // txtBarcode
            // 
            this.txtBarcode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBarcode, "txtBarcode");
            this.txtBarcode.Format = null;
            this.txtBarcode.isAllowNegative = false;
            this.txtBarcode.isAllowSpecialChar = false;
            this.txtBarcode.isNumbersOnly = false;
            this.txtBarcode.isNumeric = false;
            this.txtBarcode.isTouchable = false;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.Format = null;
            this.txtDescription.isAllowNegative = false;
            this.txtDescription.isAllowSpecialChar = false;
            this.txtDescription.isNumbersOnly = false;
            this.txtDescription.isNumeric = false;
            this.txtDescription.isTouchable = false;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMinimumSalesRate
            // 
            resources.ApplyResources(this.lblMinimumSalesRate, "lblMinimumSalesRate");
            this.lblMinimumSalesRate.Name = "lblMinimumSalesRate";
            this.lblMinimumSalesRate.RequiredField = false;
            // 
            // lblExpiryDate
            // 
            resources.ApplyResources(this.lblExpiryDate, "lblExpiryDate");
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.RequiredField = false;
            // 
            // lblSalesRate
            // 
            resources.ApplyResources(this.lblSalesRate, "lblSalesRate");
            this.lblSalesRate.Name = "lblSalesRate";
            this.lblSalesRate.RequiredField = false;
            // 
            // lblPurchaseRate
            // 
            resources.ApplyResources(this.lblPurchaseRate, "lblPurchaseRate");
            this.lblPurchaseRate.Name = "lblPurchaseRate";
            this.lblPurchaseRate.RequiredField = false;
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.RequiredField = false;
            // 
            // lblManufacturingDate
            // 
            resources.ApplyResources(this.lblManufacturingDate, "lblManufacturingDate");
            this.lblManufacturingDate.Name = "lblManufacturingDate";
            this.lblManufacturingDate.RequiredField = false;
            // 
            // txtMRP
            // 
            this.txtMRP.BackColor = System.Drawing.SystemColors.Window;
            this.txtMRP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtMRP, "txtMRP");
            this.txtMRP.Format = null;
            this.txtMRP.isAllowNegative = false;
            this.txtMRP.isAllowSpecialChar = false;
            this.txtMRP.isNumbersOnly = false;
            this.txtMRP.isNumeric = true;
            this.txtMRP.isTouchable = false;
            this.txtMRP.Name = "txtMRP";
            this.txtMRP.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtBatchName
            // 
            this.txtBatchName.BackColor = System.Drawing.SystemColors.Window;
            this.txtBatchName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBatchName, "txtBatchName");
            this.txtBatchName.Format = null;
            this.txtBatchName.isAllowNegative = false;
            this.txtBatchName.isAllowSpecialChar = false;
            this.txtBatchName.isNumbersOnly = false;
            this.txtBatchName.isNumeric = false;
            this.txtBatchName.isTouchable = false;
            this.txtBatchName.Name = "txtBatchName";
            this.txtBatchName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPurchaseRate
            // 
            this.txtPurchaseRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtPurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPurchaseRate, "txtPurchaseRate");
            this.txtPurchaseRate.Format = null;
            this.txtPurchaseRate.isAllowNegative = false;
            this.txtPurchaseRate.isAllowSpecialChar = false;
            this.txtPurchaseRate.isNumbersOnly = false;
            this.txtPurchaseRate.isNumeric = true;
            this.txtPurchaseRate.isTouchable = false;
            this.txtPurchaseRate.Name = "txtPurchaseRate";
            this.txtPurchaseRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // txtBatchCode
            // 
            this.txtBatchCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBatchCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBatchCode, "txtBatchCode");
            this.txtBatchCode.Format = null;
            this.txtBatchCode.isAllowNegative = false;
            this.txtBatchCode.isAllowSpecialChar = false;
            this.txtBatchCode.isNumbersOnly = false;
            this.txtBatchCode.isNumeric = false;
            this.txtBatchCode.isTouchable = false;
            this.txtBatchCode.Name = "txtBatchCode";
            this.txtBatchCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtProductName
            // 
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblBatchCode
            // 
            resources.ApplyResources(this.lblBatchCode, "lblBatchCode");
            this.lblBatchCode.Name = "lblBatchCode";
            this.lblBatchCode.RequiredField = false;
            // 
            // lblBatchName
            // 
            resources.ApplyResources(this.lblBatchName, "lblBatchName");
            this.lblBatchName.Name = "lblBatchName";
            this.lblBatchName.RequiredField = false;
            // 
            // lblMRP
            // 
            resources.ApplyResources(this.lblMRP, "lblMRP");
            this.lblMRP.Name = "lblMRP";
            this.lblMRP.RequiredField = false;
            // 
            // atGradientPanel1
            // 
            this.atGradientPanel1.AllowMultiSelect = false;
            resources.ApplyResources(this.atGradientPanel1, "atGradientPanel1");
            this.atGradientPanel1.Angle = 120F;
            this.atGradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.atGradientPanel1.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.atGradientPanel1.Name = "atGradientPanel1";
            this.atGradientPanel1.Selected = false;
            this.atGradientPanel1.TextAdjestmentHeight = 0;
            this.atGradientPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atGradientPanel1.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // BatchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.atGradientPanel1);
            this.Controls.Add(this.pnlMain);
            this.Name = "BatchView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.BatchView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.BatchView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.BatchView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.BatchView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.BatchView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.BatchView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.BatchView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.BatchView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.BatchView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.BatchView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.BatchView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.atGradientPanel1, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblBatchName;
        private atACCFramework.UserControls.atLabel lblBatchCode;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.TextBoxExt txtBatchName;
        private atACCFramework.UserControls.TextBoxExt txtBatchCode;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblExpiryDate;
        private atACCFramework.UserControls.atLabel lblManufacturingDate;
        private atACCFramework.UserControls.atLabel lblMinimumSalesRate;
        private atACCFramework.UserControls.atLabel lblSalesRate;
        private atACCFramework.UserControls.atLabel lblPurchaseRate;
        private atACCFramework.UserControls.TextBoxExt txtMinimumSalesRate;
        private atACCFramework.UserControls.TextBoxExt txtMRP;
        private atACCFramework.UserControls.TextBoxExt txtSalesRate;
        private atACCFramework.UserControls.TextBoxExt txtPurchaseRate;
        private atACCFramework.UserControls.atLabel lblMRP;
        private atACCFramework.UserControls.atLabel lblDescription;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtBarcode;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atGradientPanel atGradientPanel1;
        private atACCFramework.UserControls.atDateTimePicker dtExpiryDate;
        private atACCFramework.UserControls.atDateTimePicker dtManufacturingDate;
    }
}