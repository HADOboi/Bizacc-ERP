namespace atACC.ANI.Reports
{
    partial class frmProfitPredictionReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProfitPredictionReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductWise = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpGroupWise = new atACCFramework.UserControls.atGroupBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblproduct = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpGroupWise.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.rbtGroupwise);
            this.pnlOptionalBar.Controls.Add(this.rbtProductWise);
            this.pnlOptionalBar.Controls.Add(this.button1);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.errProvider.SetError(this.rbtGroupwise, resources.GetString("rbtGroupwise.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupwise, ((int)(resources.GetObject("rbtGroupwise.IconPadding"))));
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            // 
            // rbtProductWise
            // 
            resources.ApplyResources(this.rbtProductWise, "rbtProductWise");
            this.rbtProductWise.Checked = true;
            this.errProvider.SetError(this.rbtProductWise, resources.GetString("rbtProductWise.Error"));
            this.errProvider.SetIconAlignment(this.rbtProductWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProductWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProductWise, ((int)(resources.GetObject("rbtProductWise.IconPadding"))));
            this.rbtProductWise.Name = "rbtProductWise";
            this.rbtProductWise.TabStop = true;
            this.rbtProductWise.UseVisualStyleBackColor = true;
            this.rbtProductWise.CheckedChanged += new System.EventHandler(this.rbtProductWise_CheckedChanged);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.errProvider.SetError(this.lblReportFormat, resources.GetString("lblReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.lblReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportFormat, ((int)(resources.GetObject("lblReportFormat.IconPadding"))));
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpGroupWise);
            this.pnlMain.Controls.Add(this.grpProductwise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpGroupWise
            // 
            resources.ApplyResources(this.grpGroupWise, "grpGroupWise");
            this.grpGroupWise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupWise.Controls.Add(this.atLabel1);
            this.grpGroupWise.Controls.Add(this.cmbProductGroup);
            this.errProvider.SetError(this.grpGroupWise, resources.GetString("grpGroupWise.Error"));
            this.errProvider.SetIconAlignment(this.grpGroupWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroupWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGroupWise, ((int)(resources.GetObject("grpGroupWise.IconPadding"))));
            this.grpGroupWise.Name = "grpGroupWise";
            this.grpGroupWise.TabStop = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbProductGroup, resources.GetString("cmbProductGroup.Error"));
            this.cmbProductGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProductGroup, ((int)(resources.GetObject("cmbProductGroup.IconPadding"))));
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // grpProductwise
            // 
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.txtProduct);
            this.grpProductwise.Controls.Add(this.lblproduct);
            this.errProvider.SetError(this.grpProductwise, resources.GetString("grpProductwise.Error"));
            this.errProvider.SetIconAlignment(this.grpProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpProductwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpProductwise, ((int)(resources.GetObject("grpProductwise.IconPadding"))));
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // txtProduct
            // 
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProduct, resources.GetString("txtProduct.Error"));
            this.txtProduct.Format = null;
            this.errProvider.SetIconAlignment(this.txtProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProduct, ((int)(resources.GetObject("txtProduct.IconPadding"))));
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
            // 
            // lblproduct
            // 
            resources.ApplyResources(this.lblproduct, "lblproduct");
            this.errProvider.SetError(this.lblproduct, resources.GetString("lblproduct.Error"));
            this.errProvider.SetIconAlignment(this.lblproduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblproduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblproduct, ((int)(resources.GetObject("lblproduct.IconPadding"))));
            this.lblproduct.Name = "lblproduct";
            this.lblproduct.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 15, 16, 40, 30, 495);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 15, 16, 40, 30, 495);
            // 
            // frmProfitPredictionReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmProfitPredictionReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmProfitPredictionReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmProfitPredictionReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmProfitPredictionReport_atValidate);
            this.Load += new System.EventHandler(this.frmMarkupReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpGroupWise.ResumeLayout(false);
            this.grpGroupWise.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atRadioButton rbtProductWise;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblproduct;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atGroupBox grpGroupWise;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atGroupBox grpProductwise;
    }
}