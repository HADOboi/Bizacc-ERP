namespace atACC.ADM.Masters
{
    partial class AnalysisCodeView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnalysisCodeView));
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.CmbMastertype = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMasterType = new System.Windows.Forms.Label();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.atPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // lblCode
            // 
            resources.ApplyResources(this.lblCode, "lblCode");
            this.errProvider.SetError(this.lblCode, resources.GetString("lblCode.Error"));
            this.errProvider.SetIconAlignment(this.lblCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCode, ((int)(resources.GetObject("lblCode.IconPadding"))));
            this.lblCode.Name = "lblCode";
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.errProvider.SetError(this.lblDescription, resources.GetString("lblDescription.Error"));
            this.errProvider.SetIconAlignment(this.lblDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDescription, ((int)(resources.GetObject("lblDescription.IconPadding"))));
            this.lblDescription.Name = "lblDescription";
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtCode, resources.GetString("txtCode.Error"));
            this.txtCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCode, ((int)(resources.GetObject("txtCode.IconPadding"))));
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtDescription, resources.GetString("txtDescription.Error"));
            this.txtDescription.Format = null;
            this.errProvider.SetIconAlignment(this.txtDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDescription, ((int)(resources.GetObject("txtDescription.IconPadding"))));
            this.txtDescription.isAllowNegative = false;
            this.txtDescription.isAllowSpecialChar = false;
            this.txtDescription.isNumeric = false;
            this.txtDescription.isTouchable = false;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbMastertype
            // 
            resources.ApplyResources(this.CmbMastertype, "CmbMastertype");
            this.CmbMastertype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbMastertype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbMastertype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbMastertype, resources.GetString("CmbMastertype.Error"));
            this.CmbMastertype.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbMastertype, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbMastertype.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbMastertype, ((int)(resources.GetObject("CmbMastertype.IconPadding"))));
            this.CmbMastertype.Name = "CmbMastertype";
            this.CmbMastertype.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCombo_KeyDown);
            // 
            // lblMasterType
            // 
            resources.ApplyResources(this.lblMasterType, "lblMasterType");
            this.errProvider.SetError(this.lblMasterType, resources.GetString("lblMasterType.Error"));
            this.errProvider.SetIconAlignment(this.lblMasterType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMasterType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMasterType, ((int)(resources.GetObject("lblMasterType.IconPadding"))));
            this.lblMasterType.Name = "lblMasterType";
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.Color.Transparent;
            this.atPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel1.Controls.Add(this.txtDescription);
            this.atPanel1.Controls.Add(this.lblMasterType);
            this.atPanel1.Controls.Add(this.lblCode);
            this.atPanel1.Controls.Add(this.CmbMastertype);
            this.atPanel1.Controls.Add(this.lblName);
            this.atPanel1.Controls.Add(this.txtName);
            this.atPanel1.Controls.Add(this.lblDescription);
            this.atPanel1.Controls.Add(this.txtCode);
            this.atPanel1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.errProvider.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // AnalysisCodeView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.atPanel1);
            this.Name = "AnalysisCodeView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.AnalysisCodeView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.AnalysisCodeView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.AnalysisCodeView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.AnalysisCodeView_atNewClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.AnalysisCodeView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.AnalysisCodeView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.AnalysisCodeView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.AnalysisCodeView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDescription;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.ComboBoxExt CmbMastertype;
        private System.Windows.Forms.Label lblMasterType;
        private atACCFramework.UserControls.atPanel atPanel1;

    }
}