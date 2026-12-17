namespace atACC.ADM.Tools
{
    partial class MultipleInvoicePrintView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MultipleInvoicePrintView));
            this.gbBody = new atACCFramework.UserControls.atGroupBox();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.lblUpdateCap = new atACCFramework.UserControls.atLabel();
            this.lblUpdateStatus = new atACCFramework.UserControls.atLabel();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.atGroupBox2 = new atACCFramework.UserControls.atGroupBox();
            this.txtAlphaPart = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.txtFrom = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.txtTo = new atACCFramework.UserControls.TextBoxExt();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.dtToDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.dtFromDate = new atACCFramework.UserControls.atDateTimePicker();
            this.cmbSupplierParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupplierOrParty = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.chkExportPDF = new System.Windows.Forms.CheckBox();
            this.chkPrintPreview = new System.Windows.Forms.CheckBox();
            this.btnStop = new atACCFramework.UserControls.atButton();
            this.btnStart = new atACCFramework.UserControls.atButton();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.atGroupBox3 = new atACCFramework.UserControls.atGroupBox();
            this.radMR = new atACCFramework.UserControls.atRadioButton();
            this.radPurchaseOrder = new atACCFramework.UserControls.atRadioButton();
            this.radPurchaseEstimation = new atACCFramework.UserControls.atRadioButton();
            this.radPurchase = new atACCFramework.UserControls.atRadioButton();
            this.radDeliveryNote = new atACCFramework.UserControls.atRadioButton();
            this.radSalesOrder = new atACCFramework.UserControls.atRadioButton();
            this.radSalesEstimation = new atACCFramework.UserControls.atRadioButton();
            this.radSales = new atACCFramework.UserControls.atRadioButton();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader2.SuspendLayout();
            this.gbBody.SuspendLayout();
            this.atGroupBox2.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.atGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.atLabel6);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // gbBody
            // 
            this.gbBody.BackColor = System.Drawing.Color.Transparent;
            this.gbBody.Controls.Add(this.chkAll);
            this.gbBody.Controls.Add(this.lblUpdateCap);
            this.gbBody.Controls.Add(this.lblUpdateStatus);
            this.gbBody.Controls.Add(this.pbar);
            this.gbBody.Controls.Add(this.atGroupBox2);
            this.gbBody.Controls.Add(this.lblTo);
            this.gbBody.Controls.Add(this.dtToDate);
            this.gbBody.Controls.Add(this.lblFrom);
            this.gbBody.Controls.Add(this.dtFromDate);
            this.gbBody.Controls.Add(this.cmbSupplierParty);
            this.gbBody.Controls.Add(this.lblSupplierOrParty);
            resources.ApplyResources(this.gbBody, "gbBody");
            this.gbBody.Name = "gbBody";
            this.gbBody.TabStop = false;
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            // 
            // lblUpdateCap
            // 
            resources.ApplyResources(this.lblUpdateCap, "lblUpdateCap");
            this.lblUpdateCap.Editable = false;
            this.lblUpdateCap.Edited = false;
            this.lblUpdateCap.ForeColor = System.Drawing.Color.Crimson;
            this.lblUpdateCap.Name = "lblUpdateCap";
            this.lblUpdateCap.RequiredField = false;
            // 
            // lblUpdateStatus
            // 
            resources.ApplyResources(this.lblUpdateStatus, "lblUpdateStatus");
            this.lblUpdateStatus.Editable = false;
            this.lblUpdateStatus.Edited = false;
            this.lblUpdateStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblUpdateStatus.Name = "lblUpdateStatus";
            this.lblUpdateStatus.RequiredField = false;
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.Name = "pbar";
            // 
            // atGroupBox2
            // 
            this.atGroupBox2.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox2.Controls.Add(this.txtAlphaPart);
            this.atGroupBox2.Controls.Add(this.atLabel7);
            this.atGroupBox2.Controls.Add(this.txtFrom);
            this.atGroupBox2.Controls.Add(this.atLabel5);
            this.atGroupBox2.Controls.Add(this.atLabel4);
            this.atGroupBox2.Controls.Add(this.txtTo);
            resources.ApplyResources(this.atGroupBox2, "atGroupBox2");
            this.atGroupBox2.Name = "atGroupBox2";
            this.atGroupBox2.TabStop = false;
            // 
            // txtAlphaPart
            // 
            this.txtAlphaPart.BackColor = System.Drawing.SystemColors.Window;
            this.txtAlphaPart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAlphaPart, "txtAlphaPart");
            this.txtAlphaPart.Format = null;
            this.txtAlphaPart.isAllowNegative = false;
            this.txtAlphaPart.isAllowSpecialChar = false;
            this.txtAlphaPart.isNumbersOnly = false;
            this.txtAlphaPart.isNumeric = false;
            this.txtAlphaPart.isReverseSign = false;
            this.txtAlphaPart.isTouchable = false;
            this.txtAlphaPart.Name = "txtAlphaPart";
            this.txtAlphaPart.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAlphaPart.Value2 = new decimal(new int[] {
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
            // txtFrom
            // 
            this.txtFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtFrom, "txtFrom");
            this.txtFrom.Format = null;
            this.txtFrom.isAllowNegative = false;
            this.txtFrom.isAllowSpecialChar = false;
            this.txtFrom.isNumbersOnly = false;
            this.txtFrom.isNumeric = false;
            this.txtFrom.isReverseSign = false;
            this.txtFrom.isTouchable = false;
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFrom.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // txtTo
            // 
            this.txtTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtTo, "txtTo");
            this.txtTo.Format = null;
            this.txtTo.isAllowNegative = false;
            this.txtTo.isAllowSpecialChar = false;
            this.txtTo.isNumbersOnly = false;
            this.txtTo.isNumeric = false;
            this.txtTo.isReverseSign = false;
            this.txtTo.isTouchable = false;
            this.txtTo.Name = "txtTo";
            this.txtTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTo
            // 
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Editable = false;
            this.lblTo.Edited = false;
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // dtToDate
            // 
            this.dtToDate.BackColor = System.Drawing.Color.Transparent;
            this.dtToDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtToDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtToDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtToDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtToDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtToDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtToDate.Checked = true;
            resources.ApplyResources(this.dtToDate, "dtToDate");
            this.dtToDate.DisableCheckingFinancialPeriod = false;
            this.dtToDate.DisbaleDateTimeFormat = false;
            this.dtToDate.DisbaleShortDateTimeFormat = false;
            this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtToDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtToDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtToDate.Name = "dtToDate";
            this.dtToDate.Value = new System.DateTime(2019, 10, 2, 13, 38, 9, 716);
            // 
            // lblFrom
            // 
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.lblFrom.Editable = false;
            this.lblFrom.Edited = false;
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.RequiredField = false;
            // 
            // dtFromDate
            // 
            this.dtFromDate.BackColor = System.Drawing.Color.Transparent;
            this.dtFromDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFromDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFromDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFromDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFromDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFromDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFromDate.Checked = true;
            resources.ApplyResources(this.dtFromDate, "dtFromDate");
            this.dtFromDate.DisableCheckingFinancialPeriod = false;
            this.dtFromDate.DisbaleDateTimeFormat = false;
            this.dtFromDate.DisbaleShortDateTimeFormat = false;
            this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFromDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFromDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFromDate.Name = "dtFromDate";
            this.dtFromDate.Value = new System.DateTime(2019, 10, 2, 13, 38, 9, 716);
            // 
            // cmbSupplierParty
            // 
            this.cmbSupplierParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupplierParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupplierParty.DropDownHeight = 300;
            resources.ApplyResources(this.cmbSupplierParty, "cmbSupplierParty");
            this.cmbSupplierParty.FormattingEnabled = true;
            this.cmbSupplierParty.Name = "cmbSupplierParty";
            // 
            // lblSupplierOrParty
            // 
            resources.ApplyResources(this.lblSupplierOrParty, "lblSupplierOrParty");
            this.lblSupplierOrParty.Editable = false;
            this.lblSupplierOrParty.Edited = false;
            this.lblSupplierOrParty.Name = "lblSupplierOrParty";
            this.lblSupplierOrParty.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.chkExportPDF);
            this.pnlFooter.Controls.Add(this.chkPrintPreview);
            this.pnlFooter.Controls.Add(this.btnStop);
            this.pnlFooter.Controls.Add(this.btnStart);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // chkExportPDF
            // 
            resources.ApplyResources(this.chkExportPDF, "chkExportPDF");
            this.chkExportPDF.Name = "chkExportPDF";
            this.chkExportPDF.UseVisualStyleBackColor = true;
            // 
            // chkPrintPreview
            // 
            resources.ApplyResources(this.chkPrintPreview, "chkPrintPreview");
            this.chkPrintPreview.Name = "chkPrintPreview";
            this.chkPrintPreview.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            resources.ApplyResources(this.btnStop, "btnStop");
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Name = "btnStop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            resources.ApplyResources(this.btnStart, "btnStart");
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Name = "btnStart";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // atGroupBox3
            // 
            this.atGroupBox3.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox3.Controls.Add(this.radMR);
            this.atGroupBox3.Controls.Add(this.radPurchaseOrder);
            this.atGroupBox3.Controls.Add(this.radPurchaseEstimation);
            this.atGroupBox3.Controls.Add(this.radPurchase);
            this.atGroupBox3.Controls.Add(this.radDeliveryNote);
            this.atGroupBox3.Controls.Add(this.radSalesOrder);
            this.atGroupBox3.Controls.Add(this.radSalesEstimation);
            this.atGroupBox3.Controls.Add(this.radSales);
            resources.ApplyResources(this.atGroupBox3, "atGroupBox3");
            this.atGroupBox3.Name = "atGroupBox3";
            this.atGroupBox3.TabStop = false;
            // 
            // radMR
            // 
            resources.ApplyResources(this.radMR, "radMR");
            this.radMR.Name = "radMR";
            this.radMR.UseVisualStyleBackColor = true;
            this.radMR.CheckedChanged += new System.EventHandler(this.radMR_CheckedChanged);
            // 
            // radPurchaseOrder
            // 
            resources.ApplyResources(this.radPurchaseOrder, "radPurchaseOrder");
            this.radPurchaseOrder.Name = "radPurchaseOrder";
            this.radPurchaseOrder.UseVisualStyleBackColor = true;
            this.radPurchaseOrder.CheckedChanged += new System.EventHandler(this.radPurchaseOrder_CheckedChanged);
            // 
            // radPurchaseEstimation
            // 
            resources.ApplyResources(this.radPurchaseEstimation, "radPurchaseEstimation");
            this.radPurchaseEstimation.Name = "radPurchaseEstimation";
            this.radPurchaseEstimation.UseVisualStyleBackColor = true;
            this.radPurchaseEstimation.CheckedChanged += new System.EventHandler(this.radPurchaseEstimation_CheckedChanged);
            // 
            // radPurchase
            // 
            resources.ApplyResources(this.radPurchase, "radPurchase");
            this.radPurchase.Name = "radPurchase";
            this.radPurchase.UseVisualStyleBackColor = true;
            this.radPurchase.CheckedChanged += new System.EventHandler(this.radPurchase_CheckedChanged);
            // 
            // radDeliveryNote
            // 
            resources.ApplyResources(this.radDeliveryNote, "radDeliveryNote");
            this.radDeliveryNote.Name = "radDeliveryNote";
            this.radDeliveryNote.UseVisualStyleBackColor = true;
            this.radDeliveryNote.CheckedChanged += new System.EventHandler(this.radDeliveryNote_CheckedChanged);
            // 
            // radSalesOrder
            // 
            resources.ApplyResources(this.radSalesOrder, "radSalesOrder");
            this.radSalesOrder.Name = "radSalesOrder";
            this.radSalesOrder.UseVisualStyleBackColor = true;
            this.radSalesOrder.CheckedChanged += new System.EventHandler(this.radSalesOrder_CheckedChanged);
            // 
            // radSalesEstimation
            // 
            resources.ApplyResources(this.radSalesEstimation, "radSalesEstimation");
            this.radSalesEstimation.Name = "radSalesEstimation";
            this.radSalesEstimation.UseVisualStyleBackColor = true;
            this.radSalesEstimation.CheckedChanged += new System.EventHandler(this.radSalesEstimation_CheckedChanged);
            // 
            // radSales
            // 
            resources.ApplyResources(this.radSales, "radSales");
            this.radSales.Checked = true;
            this.radSales.Name = "radSales";
            this.radSales.TabStop = true;
            this.radSales.UseVisualStyleBackColor = true;
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // MultipleInvoicePrintView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atGroupBox3);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.gbBody);
            this.Name = "MultipleInvoicePrintView";
            this.Controls.SetChildIndex(this.gbBody, 0);
            this.Controls.SetChildIndex(this.pnlFooter, 0);
            this.Controls.SetChildIndex(this.atGroupBox3, 0);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.gbBody.ResumeLayout(false);
            this.gbBody.PerformLayout();
            this.atGroupBox2.ResumeLayout(false);
            this.atGroupBox2.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.atGroupBox3.ResumeLayout(false);
            this.atGroupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGroupBox gbBody;
        private atACCFramework.UserControls.atLabel lblSupplierOrParty;
        private atACCFramework.UserControls.TextBoxExt txtTo;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atDateTimePicker dtToDate;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.atDateTimePicker dtFromDate;
        private atACCFramework.UserControls.ComboBoxExt cmbSupplierParty;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.atGroupBox atGroupBox2;
        private atACCFramework.UserControls.TextBoxExt txtFrom;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnStop;
        private atACCFramework.UserControls.atButton btnStart;
        private atACCFramework.UserControls.atGroupBox atGroupBox3;
        private atACCFramework.UserControls.atRadioButton radMR;
        private atACCFramework.UserControls.atRadioButton radPurchaseOrder;
        private atACCFramework.UserControls.atRadioButton radPurchaseEstimation;
        private atACCFramework.UserControls.atRadioButton radPurchase;
        private atACCFramework.UserControls.atRadioButton radDeliveryNote;
        private atACCFramework.UserControls.atRadioButton radSalesOrder;
        private atACCFramework.UserControls.atRadioButton radSalesEstimation;
        private atACCFramework.UserControls.atRadioButton radSales;
        public System.Windows.Forms.ProgressBar pbar;
        public atACCFramework.UserControls.atLabel lblUpdateCap;
        public atACCFramework.UserControls.atLabel lblUpdateStatus;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.TextBoxExt txtAlphaPart;
        private atACCFramework.UserControls.atLabel atLabel7;
        private System.Windows.Forms.CheckBox chkPrintPreview;
        private System.Windows.Forms.CheckBox chkExportPDF;
    }
}