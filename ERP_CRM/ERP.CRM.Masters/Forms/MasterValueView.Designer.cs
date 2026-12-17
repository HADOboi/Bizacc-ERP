namespace atACC.CRM.Masters
{
    partial class MasterValueView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MasterValueView));
            this.cmbMasterType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtEnglishCaption = new atACCFramework.UserControls.TextBoxExt();
            this.lblMasterType = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.txtArabicCaption = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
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
            // cmbMasterType
            // 
            resources.ApplyResources(this.cmbMasterType, "cmbMasterType");
            this.cmbMasterType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMasterType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMasterType.DropDownHeight = 300;
            this.cmbMasterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMasterType.FormattingEnabled = true;
            this.cmbMasterType.Name = "cmbMasterType";
            // 
            // txtEnglishCaption
            // 
            resources.ApplyResources(this.txtEnglishCaption, "txtEnglishCaption");
            this.txtEnglishCaption.BackColor = System.Drawing.SystemColors.Window;
            this.txtEnglishCaption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEnglishCaption.Format = null;
            this.txtEnglishCaption.isAllowNegative = false;
            this.txtEnglishCaption.isAllowSpecialChar = false;
            this.txtEnglishCaption.isNumbersOnly = false;
            this.txtEnglishCaption.isNumeric = false;
            this.txtEnglishCaption.isTouchable = false;
            this.txtEnglishCaption.Name = "txtEnglishCaption";
            this.txtEnglishCaption.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMasterType
            // 
            resources.ApplyResources(this.lblMasterType, "lblMasterType");
            this.lblMasterType.Name = "lblMasterType";
            this.lblMasterType.RequiredField = false;
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // txtArabicCaption
            // 
            resources.ApplyResources(this.txtArabicCaption, "txtArabicCaption");
            this.txtArabicCaption.BackColor = System.Drawing.SystemColors.Window;
            this.txtArabicCaption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtArabicCaption.Format = null;
            this.txtArabicCaption.isAllowNegative = false;
            this.txtArabicCaption.isAllowSpecialChar = false;
            this.txtArabicCaption.isNumbersOnly = false;
            this.txtArabicCaption.isNumeric = false;
            this.txtArabicCaption.isTouchable = false;
            this.txtArabicCaption.Name = "txtArabicCaption";
            this.txtArabicCaption.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtArabicCaption.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtArabicCaption_KeyDown);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // MasterValueView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.txtArabicCaption);
            this.Controls.Add(this.cmbMasterType);
            this.Controls.Add(this.txtEnglishCaption);
            this.Controls.Add(this.lblMasterType);
            this.Controls.Add(this.lblName);
            this.Name = "MasterValueView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.MasterValueView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.MasterValueView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.MasterValueView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.MasterValueView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.MasterValueView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.MasterValueView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.MasterValueView_atAfterSave);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.MasterValueView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.MasterValueView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.MasterValueView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.lblMasterType, 0);
            this.Controls.SetChildIndex(this.txtEnglishCaption, 0);
            this.Controls.SetChildIndex(this.cmbMasterType, 0);
            this.Controls.SetChildIndex(this.txtArabicCaption, 0);
            this.Controls.SetChildIndex(this.atLabel1, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.atLabel2, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.ComboBoxExt cmbMasterType;
        private atACCFramework.UserControls.TextBoxExt txtEnglishCaption;
        private atACCFramework.UserControls.atLabel lblMasterType;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtArabicCaption;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel atLabel2;
    }
}