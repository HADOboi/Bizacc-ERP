namespace atACC.ADM.Masters
{
    partial class LoyaltyProgramView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoyaltyProgramView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgProgramDTL = new atACCFramework.UserControls.atGridView();
            this.colPeriodRange = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colStartValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoint = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader = new atACCFramework.UserControls.atPanel();
            this.txtPointExpiryDays = new atACCFramework.UserControls.TextBoxExt();
            this.btnCreateNewPeriod = new atACCFramework.UserControls.atButton();
            this.cmbCardType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblCardType = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblPointExpiryDays = new atACCFramework.UserControls.atLabel();
            this.bindProgramDTL = new System.Windows.Forms.BindingSource(this.components);
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProgramDTL)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindProgramDTL)).BeginInit();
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
            // dgProgramDTL
            // 
            resources.ApplyResources(this.dgProgramDTL, "dgProgramDTL");
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProgramDTL.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgProgramDTL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgProgramDTL.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProgramDTL.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgProgramDTL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgProgramDTL.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPeriodRange,
            this.colStartValue,
            this.colEndValue,
            this.colPoint});
            this.dgProgramDTL.EnableHeadersVisualStyles = false;
            this.dgProgramDTL.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgProgramDTL, resources.GetString("dgProgramDTL.Error"));
            this.errProvider.SetIconAlignment(this.dgProgramDTL, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgProgramDTL.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgProgramDTL, ((int)(resources.GetObject("dgProgramDTL.IconPadding"))));
            this.dgProgramDTL.LastKey = System.Windows.Forms.Keys.None;
            this.dgProgramDTL.Name = "dgProgramDTL";
            this.dgProgramDTL.sGridID = null;
            this.dgProgramDTL.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProgramDTL_CellEnter);
            this.dgProgramDTL.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgProgramDTL_CellValidating);
            // 
            // colPeriodRange
            // 
            this.colPeriodRange.DataPropertyName = "FK_PeriodRangeID";
            this.colPeriodRange.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colPeriodRange.FillWeight = 165.3684F;
            this.colPeriodRange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colPeriodRange, "colPeriodRange");
            this.colPeriodRange.Name = "colPeriodRange";
            // 
            // colStartValue
            // 
            this.colStartValue.DataPropertyName = "StartValue";
            this.colStartValue.FillWeight = 97.23658F;
            resources.ApplyResources(this.colStartValue, "colStartValue");
            this.colStartValue.Name = "colStartValue";
            // 
            // colEndValue
            // 
            this.colEndValue.DataPropertyName = "EndValue";
            this.colEndValue.FillWeight = 97.23658F;
            resources.ApplyResources(this.colEndValue, "colEndValue");
            this.colEndValue.Name = "colEndValue";
            // 
            // colPoint
            // 
            this.colPoint.DataPropertyName = "Point";
            this.colPoint.FillWeight = 97.23658F;
            resources.ApplyResources(this.colPoint, "colPoint");
            this.colPoint.Name = "colPoint";
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.dgProgramDTL);
            this.pnlHeader.Controls.Add(this.txtPointExpiryDays);
            this.pnlHeader.Controls.Add(this.btnCreateNewPeriod);
            this.pnlHeader.Controls.Add(this.cmbCardType);
            this.pnlHeader.Controls.Add(this.txtName);
            this.pnlHeader.Controls.Add(this.lblMandatory1);
            this.pnlHeader.Controls.Add(this.lblMandatory2);
            this.pnlHeader.Controls.Add(this.lblCardType);
            this.pnlHeader.Controls.Add(this.lblName);
            this.pnlHeader.Controls.Add(this.lblPointExpiryDays);
            this.errProvider.SetError(this.pnlHeader, resources.GetString("pnlHeader.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader, ((int)(resources.GetObject("pnlHeader.IconPadding"))));
            this.pnlHeader.Name = "pnlHeader";
            // 
            // txtPointExpiryDays
            // 
            resources.ApplyResources(this.txtPointExpiryDays, "txtPointExpiryDays");
            this.txtPointExpiryDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtPointExpiryDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPointExpiryDays, resources.GetString("txtPointExpiryDays.Error"));
            this.txtPointExpiryDays.Format = null;
            this.errProvider.SetIconAlignment(this.txtPointExpiryDays, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPointExpiryDays.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPointExpiryDays, ((int)(resources.GetObject("txtPointExpiryDays.IconPadding"))));
            this.txtPointExpiryDays.isAllowNegative = false;
            this.txtPointExpiryDays.isAllowSpecialChar = false;
            this.txtPointExpiryDays.isNumbersOnly = false;
            this.txtPointExpiryDays.isNumeric = true;
            this.txtPointExpiryDays.isTouchable = false;
            this.txtPointExpiryDays.Name = "txtPointExpiryDays";
            this.txtPointExpiryDays.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // btnCreateNewPeriod
            // 
            resources.ApplyResources(this.btnCreateNewPeriod, "btnCreateNewPeriod");
            this.btnCreateNewPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateNewPeriod, resources.GetString("btnCreateNewPeriod.Error"));
            this.btnCreateNewPeriod.FlatAppearance.BorderSize = 0;
            this.btnCreateNewPeriod.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.errProvider.SetIconAlignment(this.btnCreateNewPeriod, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateNewPeriod.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateNewPeriod, ((int)(resources.GetObject("btnCreateNewPeriod.IconPadding"))));
            this.btnCreateNewPeriod.Name = "btnCreateNewPeriod";
            this.btnCreateNewPeriod.TabStop = false;
            this.btnCreateNewPeriod.UseVisualStyleBackColor = false;
            this.btnCreateNewPeriod.Click += new System.EventHandler(this.btnCreateNewPeriod_Click);
            // 
            // cmbCardType
            // 
            resources.ApplyResources(this.cmbCardType, "cmbCardType");
            this.cmbCardType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCardType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCardType.DropDownHeight = 300;
            this.cmbCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCardType, resources.GetString("cmbCardType.Error"));
            this.cmbCardType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCardType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCardType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCardType, ((int)(resources.GetObject("cmbCardType.IconPadding"))));
            this.cmbCardType.Name = "cmbCardType";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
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
            // lblCardType
            // 
            resources.ApplyResources(this.lblCardType, "lblCardType");
            this.errProvider.SetError(this.lblCardType, resources.GetString("lblCardType.Error"));
            this.errProvider.SetIconAlignment(this.lblCardType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCardType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCardType, ((int)(resources.GetObject("lblCardType.IconPadding"))));
            this.lblCardType.Name = "lblCardType";
            this.lblCardType.RequiredField = false;
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // lblPointExpiryDays
            // 
            resources.ApplyResources(this.lblPointExpiryDays, "lblPointExpiryDays");
            this.errProvider.SetError(this.lblPointExpiryDays, resources.GetString("lblPointExpiryDays.Error"));
            this.errProvider.SetIconAlignment(this.lblPointExpiryDays, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPointExpiryDays.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPointExpiryDays, ((int)(resources.GetObject("lblPointExpiryDays.IconPadding"))));
            this.lblPointExpiryDays.Name = "lblPointExpiryDays";
            this.lblPointExpiryDays.RequiredField = false;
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
            // LoyaltyProgramView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "LoyaltyProgramView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LoyaltyProgramView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LoyaltyProgramView_atInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LoyaltyProgramView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LoyaltyProgramView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.LoyaltyProgramView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.LoyaltyProgramView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LoyaltyProgramView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LoyaltyProgramView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LoyaltyProgramView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProgramDTL)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindProgramDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atPanel pnlHeader;
        private atACCFramework.UserControls.atLabel lblCardType;
        private atACCFramework.UserControls.ComboBoxExt cmbCardType;
        private atACCFramework.UserControls.atGridView dgProgramDTL;
        private System.Windows.Forms.BindingSource bindProgramDTL;
        private atACCFramework.UserControls.atButton btnCreateNewPeriod;
        private atACCFramework.UserControls.TextBoxExt txtPointExpiryDays;
        private atACCFramework.UserControls.atLabel lblPointExpiryDays;
        private System.Windows.Forms.DataGridViewComboBoxColumn colPeriodRange;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEndValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoint;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
    }
}