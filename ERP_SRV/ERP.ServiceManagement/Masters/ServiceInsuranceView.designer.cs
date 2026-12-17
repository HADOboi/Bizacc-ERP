namespace atACC.ServiceManagement
{
    partial class ServiceInsuranceView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServiceInsuranceView));
            this.pnlServiceInsuranceView = new System.Windows.Forms.Panel();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.txtInsuranceName = new atACCFramework.UserControls.TextBoxExt();
            this.txtInsuranceCode = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCompany = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCompany = new atACCFramework.UserControls.atLabel();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.lblInsuranceName = new atACCFramework.UserControls.atLabel();
            this.lblInsuranceCode = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlServiceInsuranceView.SuspendLayout();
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
            // pnlServiceInsuranceView
            // 
            resources.ApplyResources(this.pnlServiceInsuranceView, "pnlServiceInsuranceView");
            this.pnlServiceInsuranceView.Controls.Add(this.lblMandatory3);
            this.pnlServiceInsuranceView.Controls.Add(this.lblMandatory2);
            this.pnlServiceInsuranceView.Controls.Add(this.lblMandatory1);
            this.pnlServiceInsuranceView.Controls.Add(this.txtDescription);
            this.pnlServiceInsuranceView.Controls.Add(this.txtInsuranceName);
            this.pnlServiceInsuranceView.Controls.Add(this.txtInsuranceCode);
            this.pnlServiceInsuranceView.Controls.Add(this.cmbCompany);
            this.pnlServiceInsuranceView.Controls.Add(this.lblCompany);
            this.pnlServiceInsuranceView.Controls.Add(this.lblDescription);
            this.pnlServiceInsuranceView.Controls.Add(this.lblInsuranceName);
            this.pnlServiceInsuranceView.Controls.Add(this.lblInsuranceCode);
            this.errProvider.SetError(this.pnlServiceInsuranceView, resources.GetString("pnlServiceInsuranceView.Error"));
            this.errProvider.SetIconAlignment(this.pnlServiceInsuranceView, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlServiceInsuranceView.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlServiceInsuranceView, ((int)(resources.GetObject("pnlServiceInsuranceView.IconPadding"))));
            this.pnlServiceInsuranceView.Name = "pnlServiceInsuranceView";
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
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
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDescription, resources.GetString("txtDescription.Error"));
            this.txtDescription.Format = null;
            this.errProvider.SetIconAlignment(this.txtDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDescription, ((int)(resources.GetObject("txtDescription.IconPadding"))));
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
            // txtInsuranceName
            // 
            resources.ApplyResources(this.txtInsuranceName, "txtInsuranceName");
            this.txtInsuranceName.BackColor = System.Drawing.SystemColors.Window;
            this.txtInsuranceName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInsuranceName, resources.GetString("txtInsuranceName.Error"));
            this.txtInsuranceName.Format = null;
            this.errProvider.SetIconAlignment(this.txtInsuranceName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInsuranceName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInsuranceName, ((int)(resources.GetObject("txtInsuranceName.IconPadding"))));
            this.txtInsuranceName.isAllowNegative = false;
            this.txtInsuranceName.isAllowSpecialChar = false;
            this.txtInsuranceName.isNumbersOnly = false;
            this.txtInsuranceName.isNumeric = false;
            this.txtInsuranceName.isTouchable = false;
            this.txtInsuranceName.Name = "txtInsuranceName";
            this.txtInsuranceName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtInsuranceCode
            // 
            resources.ApplyResources(this.txtInsuranceCode, "txtInsuranceCode");
            this.txtInsuranceCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtInsuranceCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInsuranceCode, resources.GetString("txtInsuranceCode.Error"));
            this.txtInsuranceCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtInsuranceCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInsuranceCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInsuranceCode, ((int)(resources.GetObject("txtInsuranceCode.IconPadding"))));
            this.txtInsuranceCode.isAllowNegative = false;
            this.txtInsuranceCode.isAllowSpecialChar = false;
            this.txtInsuranceCode.isNumbersOnly = false;
            this.txtInsuranceCode.isNumeric = false;
            this.txtInsuranceCode.isTouchable = false;
            this.txtInsuranceCode.Name = "txtInsuranceCode";
            this.txtInsuranceCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInsuranceCode.Validated += new System.EventHandler(this.txtInsuranceCode_Validated);
            // 
            // cmbCompany
            // 
            resources.ApplyResources(this.cmbCompany, "cmbCompany");
            this.cmbCompany.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCompany.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCompany.BackColor = System.Drawing.SystemColors.Window;
            this.cmbCompany.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbCompany, resources.GetString("cmbCompany.Error"));
            this.cmbCompany.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCompany, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCompany.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCompany, ((int)(resources.GetObject("cmbCompany.IconPadding"))));
            this.cmbCompany.Name = "cmbCompany";
            this.cmbCompany.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbCompany_KeyDown);
            // 
            // lblCompany
            // 
            resources.ApplyResources(this.lblCompany, "lblCompany");
            this.errProvider.SetError(this.lblCompany, resources.GetString("lblCompany.Error"));
            this.errProvider.SetIconAlignment(this.lblCompany, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCompany.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCompany, ((int)(resources.GetObject("lblCompany.IconPadding"))));
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.RequiredField = false;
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
            // lblInsuranceName
            // 
            resources.ApplyResources(this.lblInsuranceName, "lblInsuranceName");
            this.errProvider.SetError(this.lblInsuranceName, resources.GetString("lblInsuranceName.Error"));
            this.errProvider.SetIconAlignment(this.lblInsuranceName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInsuranceName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInsuranceName, ((int)(resources.GetObject("lblInsuranceName.IconPadding"))));
            this.lblInsuranceName.Name = "lblInsuranceName";
            this.lblInsuranceName.RequiredField = false;
            // 
            // lblInsuranceCode
            // 
            resources.ApplyResources(this.lblInsuranceCode, "lblInsuranceCode");
            this.errProvider.SetError(this.lblInsuranceCode, resources.GetString("lblInsuranceCode.Error"));
            this.errProvider.SetIconAlignment(this.lblInsuranceCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInsuranceCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInsuranceCode, ((int)(resources.GetObject("lblInsuranceCode.IconPadding"))));
            this.lblInsuranceCode.Name = "lblInsuranceCode";
            this.lblInsuranceCode.RequiredField = false;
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
            // ServiceInsuranceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlServiceInsuranceView);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "ServiceInsuranceView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.FrmServiceInsuranceView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.FrmServiceInsuranceView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.FrmServiceInsurance_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.FrmServiceInsuranceView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.FrmServiceInsuranceView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.FrmServiceInsuranceView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.FrmServiceInsuranceView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.FrmServiceInsuranceView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmServiceInsuranceView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.FrmServiceInsuranceView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.FrmServiceInsuranceView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlServiceInsuranceView, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlServiceInsuranceView.ResumeLayout(false);
            this.pnlServiceInsuranceView.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlServiceInsuranceView;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblCompany;
        private atACCFramework.UserControls.atLabel lblDescription;
        private atACCFramework.UserControls.atLabel lblInsuranceName;
        private atACCFramework.UserControls.atLabel lblInsuranceCode;
        private atACCFramework.UserControls.ComboBoxExt cmbCompany;
        private atACCFramework.UserControls.TextBoxExt txtInsuranceCode;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private atACCFramework.UserControls.TextBoxExt txtInsuranceName;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory1;
    }
}