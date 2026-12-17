namespace atACC.ADM.Masters
{
    partial class LoyaltyPointSettingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoyaltyPointSettingView));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.cmbPeriod = new atACCFramework.UserControls.ComboBoxExt();
            this.chkRange = new atACCFramework.UserControls.atCheckBox();
            this.txtValue = new atACCFramework.UserControls.TextBoxExt();
            this.cmbValueType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtEndPoint = new atACCFramework.UserControls.TextBoxExt();
            this.txtStartPoint = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.cmbPeriod);
            this.pnlMain.Controls.Add(this.chkRange);
            this.pnlMain.Controls.Add(this.txtValue);
            this.pnlMain.Controls.Add(this.cmbValueType);
            this.pnlMain.Controls.Add(this.txtEndPoint);
            this.pnlMain.Controls.Add(this.txtStartPoint);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.atLabel5);
            this.pnlMain.Controls.Add(this.atLabel3);
            this.pnlMain.Controls.Add(this.atLabel2);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.atLabel4);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // cmbPeriod
            // 
            resources.ApplyResources(this.cmbPeriod, "cmbPeriod");
            this.cmbPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriod.DropDownHeight = 300;
            this.cmbPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPeriod, resources.GetString("cmbPeriod.Error"));
            this.cmbPeriod.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPeriod, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPeriod.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPeriod, ((int)(resources.GetObject("cmbPeriod.IconPadding"))));
            this.cmbPeriod.Name = "cmbPeriod";
            // 
            // chkRange
            // 
            resources.ApplyResources(this.chkRange, "chkRange");
            this.errProvider.SetError(this.chkRange, resources.GetString("chkRange.Error"));
            this.errProvider.SetIconAlignment(this.chkRange, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkRange.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkRange, ((int)(resources.GetObject("chkRange.IconPadding"))));
            this.chkRange.Name = "chkRange";
            this.chkRange.UseVisualStyleBackColor = true;
            this.chkRange.CheckedChanged += new System.EventHandler(this.chkRange_CheckedChanged);
            // 
            // txtValue
            // 
            resources.ApplyResources(this.txtValue, "txtValue");
            this.txtValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtValue, resources.GetString("txtValue.Error"));
            this.txtValue.Format = null;
            this.errProvider.SetIconAlignment(this.txtValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtValue.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtValue, ((int)(resources.GetObject("txtValue.IconPadding"))));
            this.txtValue.isAllowNegative = false;
            this.txtValue.isAllowSpecialChar = false;
            this.txtValue.isNumeric = true;
            this.txtValue.isTouchable = false;
            this.txtValue.Name = "txtValue";
            this.txtValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtValue_KeyDown);
            // 
            // cmbValueType
            // 
            resources.ApplyResources(this.cmbValueType, "cmbValueType");
            this.cmbValueType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbValueType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbValueType.DropDownHeight = 300;
            this.cmbValueType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbValueType, resources.GetString("cmbValueType.Error"));
            this.cmbValueType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbValueType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbValueType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbValueType, ((int)(resources.GetObject("cmbValueType.IconPadding"))));
            this.cmbValueType.Name = "cmbValueType";
            // 
            // txtEndPoint
            // 
            resources.ApplyResources(this.txtEndPoint, "txtEndPoint");
            this.txtEndPoint.BackColor = System.Drawing.SystemColors.Window;
            this.txtEndPoint.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtEndPoint, resources.GetString("txtEndPoint.Error"));
            this.txtEndPoint.Format = null;
            this.errProvider.SetIconAlignment(this.txtEndPoint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtEndPoint.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtEndPoint, ((int)(resources.GetObject("txtEndPoint.IconPadding"))));
            this.txtEndPoint.isAllowNegative = false;
            this.txtEndPoint.isAllowSpecialChar = false;
            this.txtEndPoint.isNumeric = true;
            this.txtEndPoint.isTouchable = false;
            this.txtEndPoint.Name = "txtEndPoint";
            this.txtEndPoint.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtStartPoint
            // 
            resources.ApplyResources(this.txtStartPoint, "txtStartPoint");
            this.txtStartPoint.BackColor = System.Drawing.SystemColors.Window;
            this.txtStartPoint.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtStartPoint, resources.GetString("txtStartPoint.Error"));
            this.txtStartPoint.Format = null;
            this.errProvider.SetIconAlignment(this.txtStartPoint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtStartPoint.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtStartPoint, ((int)(resources.GetObject("txtStartPoint.IconPadding"))));
            this.txtStartPoint.isAllowNegative = false;
            this.txtStartPoint.isAllowSpecialChar = false;
            this.txtStartPoint.isNumeric = true;
            this.txtStartPoint.isTouchable = false;
            this.txtStartPoint.Name = "txtStartPoint";
            this.txtStartPoint.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.errProvider.SetError(this.atLabel5, resources.GetString("atLabel5.Error"));
            this.errProvider.SetIconAlignment(this.atLabel5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel5, ((int)(resources.GetObject("atLabel5.IconPadding"))));
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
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
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.errProvider.SetError(this.lblDescription, resources.GetString("lblDescription.Error"));
            this.errProvider.SetIconAlignment(this.lblDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDescription, ((int)(resources.GetObject("lblDescription.IconPadding"))));
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.AllowMultiSelect = false;
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // LoyaltyPointSettingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "LoyaltyPointSettingView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LoyaltyPointSettingView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LoyaltyPointSettingView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.LoyaltyPointSettingView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LoyaltyPointSettingView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LoyaltyPointSettingView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.LoyaltyPointSettingView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.LoyaltyPointSettingView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.LoyaltyPointSettingView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LoyaltyPointSettingView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LoyaltyPointSettingView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LoyaltyPointSettingView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtEndPoint;
        private atACCFramework.UserControls.atLabel lblDescription;
        private atACCFramework.UserControls.TextBoxExt txtStartPoint;
        private atACCFramework.UserControls.atCheckBox chkRange;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtValue;
        private atACCFramework.UserControls.ComboBoxExt cmbValueType;
        private atACCFramework.UserControls.ComboBoxExt cmbPeriod;
        private atACCFramework.UserControls.atLabel atLabel5;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
    }
}