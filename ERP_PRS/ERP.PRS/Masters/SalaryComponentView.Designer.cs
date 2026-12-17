namespace atACC.Payroll
{
    partial class SalaryComponentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalaryComponentView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.cmbComponentType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblComponentType = new atACCFramework.UserControls.atLabel();
            this.cmbExpressionType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.lblExpressionType = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblExpression = new atACCFramework.UserControls.atLabel();
            this.txtShortName = new atACCFramework.UserControls.TextBoxExt();
            this.txtExpression = new atACCFramework.UserControls.TextBoxExt();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.btnEditFormula = new atACCFramework.UserControls.atButton();
            this.lblShortName = new atACCFramework.UserControls.atLabel();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblAccountUnder = new atACCFramework.UserControls.atLabel();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.cmbGroupUnder = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccount = new atACCFramework.UserControls.atLabel();
            this.txtAccount = new atACCFramework.UserControls.TextBoxExt();
            this.lblSystemType = new atACCFramework.UserControls.atLabel();
            this.cmbSystemType = new atACCFramework.UserControls.ComboBoxExt();
            this.rbtInactive = new atACCFramework.UserControls.atRadioButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.rbtActive = new atACCFramework.UserControls.atRadioButton();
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
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // cmbComponentType
            // 
            resources.ApplyResources(this.cmbComponentType, "cmbComponentType");
            this.cmbComponentType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbComponentType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbComponentType.DropDownHeight = 300;
            this.cmbComponentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbComponentType.DropDownWidth = 300;
            this.cmbComponentType.FormattingEnabled = true;
            this.cmbComponentType.Name = "cmbComponentType";
            this.cmbComponentType.SelectedIndexChanged += new System.EventHandler(this.cmbComponentType_SelectedIndexChanged);
            // 
            // lblComponentType
            // 
            resources.ApplyResources(this.lblComponentType, "lblComponentType");
            this.lblComponentType.Name = "lblComponentType";
            this.lblComponentType.RequiredField = false;
            // 
            // cmbExpressionType
            // 
            resources.ApplyResources(this.cmbExpressionType, "cmbExpressionType");
            this.cmbExpressionType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbExpressionType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbExpressionType.DropDownHeight = 300;
            this.cmbExpressionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpressionType.FormattingEnabled = true;
            this.cmbExpressionType.Name = "cmbExpressionType";
            this.cmbExpressionType.SelectedIndexChanged += new System.EventHandler(this.cmbExpressionType_SelectedIndexChanged);
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.RequiredField = false;
            // 
            // lblExpressionType
            // 
            resources.ApplyResources(this.lblExpressionType, "lblExpressionType");
            this.lblExpressionType.Name = "lblExpressionType";
            this.lblExpressionType.RequiredField = false;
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
            // lblExpression
            // 
            resources.ApplyResources(this.lblExpression, "lblExpression");
            this.lblExpression.Name = "lblExpression";
            this.lblExpression.RequiredField = false;
            // 
            // txtShortName
            // 
            resources.ApplyResources(this.txtShortName, "txtShortName");
            this.txtShortName.BackColor = System.Drawing.SystemColors.Window;
            this.txtShortName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtShortName.Format = null;
            this.txtShortName.isAllowNegative = false;
            this.txtShortName.isAllowSpecialChar = false;
            this.txtShortName.isNumbersOnly = false;
            this.txtShortName.isNumeric = false;
            this.txtShortName.isTouchable = false;
            this.txtShortName.Name = "txtShortName";
            this.txtShortName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtExpression
            // 
            resources.ApplyResources(this.txtExpression, "txtExpression");
            this.txtExpression.BackColor = System.Drawing.SystemColors.Window;
            this.txtExpression.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExpression.Format = null;
            this.txtExpression.isAllowNegative = false;
            this.txtExpression.isAllowSpecialChar = false;
            this.txtExpression.isNumbersOnly = false;
            this.txtExpression.isNumeric = false;
            this.txtExpression.isTouchable = false;
            this.txtExpression.Name = "txtExpression";
            this.txtExpression.ReadOnly = true;
            this.txtExpression.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // btnEditFormula
            // 
            resources.ApplyResources(this.btnEditFormula, "btnEditFormula");
            this.btnEditFormula.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnEditFormula.FlatAppearance.BorderSize = 0;
            this.btnEditFormula.ForeColor = System.Drawing.Color.White;
            this.btnEditFormula.Name = "btnEditFormula";
            this.btnEditFormula.TabStop = false;
            this.btnEditFormula.Tag = "";
            this.btnEditFormula.UseVisualStyleBackColor = false;
            this.btnEditFormula.Click += new System.EventHandler(this.btnEditFormula_Click);
            // 
            // lblShortName
            // 
            resources.ApplyResources(this.lblShortName, "lblShortName");
            this.lblShortName.Name = "lblShortName";
            this.lblShortName.RequiredField = false;
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblAccountUnder);
            this.pnlMain.Controls.Add(this.lblMandatory5);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.cmbGroupUnder);
            this.pnlMain.Controls.Add(this.lblAccount);
            this.pnlMain.Controls.Add(this.txtAccount);
            this.pnlMain.Controls.Add(this.lblSystemType);
            this.pnlMain.Controls.Add(this.cmbSystemType);
            this.pnlMain.Controls.Add(this.rbtInactive);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.rbtActive);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.txtDescription);
            this.pnlMain.Controls.Add(this.lblShortName);
            this.pnlMain.Controls.Add(this.btnEditFormula);
            this.pnlMain.Controls.Add(this.lblName);
            this.pnlMain.Controls.Add(this.txtExpression);
            this.pnlMain.Controls.Add(this.txtShortName);
            this.pnlMain.Controls.Add(this.lblExpression);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.lblExpressionType);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.cmbExpressionType);
            this.pnlMain.Controls.Add(this.lblComponentType);
            this.pnlMain.Controls.Add(this.cmbComponentType);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblAccountUnder
            // 
            resources.ApplyResources(this.lblAccountUnder, "lblAccountUnder");
            this.lblAccountUnder.Name = "lblAccountUnder";
            this.lblAccountUnder.RequiredField = false;
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory5.Name = "lblMandatory5";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // cmbGroupUnder
            // 
            resources.ApplyResources(this.cmbGroupUnder, "cmbGroupUnder");
            this.cmbGroupUnder.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroupUnder.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGroupUnder.DropDownHeight = 300;
            this.cmbGroupUnder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroupUnder.DropDownWidth = 300;
            this.cmbGroupUnder.FormattingEnabled = true;
            this.cmbGroupUnder.Name = "cmbGroupUnder";
            // 
            // lblAccount
            // 
            resources.ApplyResources(this.lblAccount, "lblAccount");
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.RequiredField = false;
            // 
            // txtAccount
            // 
            resources.ApplyResources(this.txtAccount, "txtAccount");
            this.txtAccount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAccount.Format = null;
            this.txtAccount.isAllowNegative = false;
            this.txtAccount.isAllowSpecialChar = false;
            this.txtAccount.isNumbersOnly = false;
            this.txtAccount.isNumeric = false;
            this.txtAccount.isTouchable = false;
            this.txtAccount.Name = "txtAccount";
            this.txtAccount.ReadOnly = true;
            this.txtAccount.TabStop = false;
            this.txtAccount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSystemType
            // 
            resources.ApplyResources(this.lblSystemType, "lblSystemType");
            this.lblSystemType.Name = "lblSystemType";
            this.lblSystemType.RequiredField = false;
            // 
            // cmbSystemType
            // 
            resources.ApplyResources(this.cmbSystemType, "cmbSystemType");
            this.cmbSystemType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSystemType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSystemType.DropDownHeight = 300;
            this.cmbSystemType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSystemType.DropDownWidth = 300;
            this.cmbSystemType.FormattingEnabled = true;
            this.cmbSystemType.Name = "cmbSystemType";
            this.cmbSystemType.SelectedValueChanged += new System.EventHandler(this.cmbSystemType_SelectedValueChanged);
            // 
            // rbtInactive
            // 
            resources.ApplyResources(this.rbtInactive, "rbtInactive");
            this.rbtInactive.Name = "rbtInactive";
            this.rbtInactive.TabStop = true;
            this.rbtInactive.UseVisualStyleBackColor = true;
            this.rbtInactive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtInactive_KeyDown);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // rbtActive
            // 
            resources.ApplyResources(this.rbtActive, "rbtActive");
            this.rbtActive.Checked = true;
            this.rbtActive.Name = "rbtActive";
            this.rbtActive.TabStop = true;
            this.rbtActive.UseVisualStyleBackColor = true;
            this.rbtActive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtActive_KeyDown);
            // 
            // SalaryComponentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "SalaryComponentView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.SalaryComponentView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SalaryComponentView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.SalaryComponentView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.SalaryComponentView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.SalaryComponentView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.SalaryComponentView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.SalaryComponentView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.SalaryComponentView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.SalaryComponentView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.SalaryComponentView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.SalaryComponentView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.ComboBoxExt cmbComponentType;
        private atACCFramework.UserControls.atLabel lblComponentType;
        private atACCFramework.UserControls.ComboBoxExt cmbExpressionType;
        private atACCFramework.UserControls.atLabel lblDescription;
        private atACCFramework.UserControls.atLabel lblExpressionType;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel lblExpression;
        private atACCFramework.UserControls.TextBoxExt txtShortName;
        private atACCFramework.UserControls.TextBoxExt txtExpression;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.atButton btnEditFormula;
        private atACCFramework.UserControls.atLabel lblShortName;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atRadioButton rbtInactive;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atRadioButton rbtActive;
        private atACCFramework.UserControls.atLabel lblSystemType;
        private atACCFramework.UserControls.ComboBoxExt cmbSystemType;
        private atACCFramework.UserControls.atLabel lblAccount;
        private atACCFramework.UserControls.TextBoxExt txtAccount;
        private atACCFramework.UserControls.ComboBoxExt cmbGroupUnder;
        private atACCFramework.UserControls.atLabel lblAccountUnder;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory4;
    }
}