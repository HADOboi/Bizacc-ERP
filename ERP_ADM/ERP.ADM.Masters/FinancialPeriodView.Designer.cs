namespace atACC.ADM.Masters
{
    partial class FinancialPeriodView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FinancialPeriodView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblStartingDate = new atACCFramework.UserControls.atLabel();
            this.lblEndDate = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.atMonthGridView = new atACCFramework.UserControls.atGridView();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Status = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.radClose = new atACCFramework.UserControls.atRadioButton();
            this.radOpen = new atACCFramework.UserControls.atRadioButton();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnGeneralte = new atACCFramework.UserControls.atButton();
            this.pnlDetail = new atACCFramework.UserControls.atPanel();
            this.bindFiscalPeriodDTL = new System.Windows.Forms.BindingSource(this.components);
            this.atGradientPanel1 = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.atMonthGridView)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindFiscalPeriodDTL)).BeginInit();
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
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.errProvider.SetError(this.lblDescription, resources.GetString("lblDescription.Error"));
            this.errProvider.SetIconAlignment(this.lblDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDescription, ((int)(resources.GetObject("lblDescription.IconPadding"))));
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.RequiredField = false;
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
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // lblStartingDate
            // 
            resources.ApplyResources(this.lblStartingDate, "lblStartingDate");
            this.errProvider.SetError(this.lblStartingDate, resources.GetString("lblStartingDate.Error"));
            this.errProvider.SetIconAlignment(this.lblStartingDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStartingDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStartingDate, ((int)(resources.GetObject("lblStartingDate.IconPadding"))));
            this.lblStartingDate.Name = "lblStartingDate";
            this.lblStartingDate.RequiredField = false;
            // 
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.errProvider.SetError(this.lblEndDate, resources.GetString("lblEndDate.Error"));
            this.errProvider.SetIconAlignment(this.lblEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEndDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEndDate, ((int)(resources.GetObject("lblEndDate.IconPadding"))));
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // atMonthGridView
            // 
            resources.ApplyResources(this.atMonthGridView, "atMonthGridView");
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.atMonthGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.atMonthGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.atMonthGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.atMonthGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Name,
            this.Col_Status});
            this.atMonthGridView.EnableHeadersVisualStyles = false;
            this.atMonthGridView.EnterKeyNavigation = false;
            this.errProvider.SetError(this.atMonthGridView, resources.GetString("atMonthGridView.Error"));
            this.errProvider.SetIconAlignment(this.atMonthGridView, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atMonthGridView.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atMonthGridView, ((int)(resources.GetObject("atMonthGridView.IconPadding"))));
            this.atMonthGridView.LastKey = System.Windows.Forms.Keys.None;
            this.atMonthGridView.Name = "atMonthGridView";
            this.atMonthGridView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.atMonthGridView_DataError);
            this.atMonthGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.atMonthGridView_KeyDown);
            // 
            // Col_Name
            // 
            this.Col_Name.DataPropertyName = "MonthName";
            resources.ApplyResources(this.Col_Name, "Col_Name");
            this.Col_Name.Name = "Col_Name";
            this.Col_Name.ReadOnly = true;
            // 
            // Col_Status
            // 
            this.Col_Status.DataPropertyName = "Status";
            this.Col_Status.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_Status.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_Status, "Col_Status");
            this.Col_Status.Name = "Col_Status";
            this.Col_Status.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // radClose
            // 
            resources.ApplyResources(this.radClose, "radClose");
            this.errProvider.SetError(this.radClose, resources.GetString("radClose.Error"));
            this.errProvider.SetIconAlignment(this.radClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radClose.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radClose, ((int)(resources.GetObject("radClose.IconPadding"))));
            this.radClose.Name = "radClose";
            this.radClose.UseVisualStyleBackColor = true;
            // 
            // radOpen
            // 
            resources.ApplyResources(this.radOpen, "radOpen");
            this.radOpen.Checked = true;
            this.errProvider.SetError(this.radOpen, resources.GetString("radOpen.Error"));
            this.errProvider.SetIconAlignment(this.radOpen, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radOpen.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radOpen, ((int)(resources.GetObject("radOpen.IconPadding"))));
            this.radOpen.Name = "radOpen";
            this.radOpen.TabStop = true;
            this.radOpen.UseVisualStyleBackColor = true;
            // 
            // dtTo
            // 
            resources.ApplyResources(this.dtTo, "dtTo");
            this.errProvider.SetError(this.dtTo, resources.GetString("dtTo.Error"));
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtTo, ((int)(resources.GetObject("dtTo.IconPadding"))));
            this.dtTo.Name = "dtTo";
            this.dtTo.Value = new System.DateTime(2019, 5, 23, 17, 49, 22, 747);
            this.dtTo.ValueChanged += new System.EventHandler(this.dtTo_ValueChanged);
            this.dtTo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtTo_KeyDown);
            // 
            // dtFrom
            // 
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.errProvider.SetError(this.dtFrom, resources.GetString("dtFrom.Error"));
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtFrom, ((int)(resources.GetObject("dtFrom.IconPadding"))));
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Value = new System.DateTime(2019, 5, 23, 17, 48, 30, 675);
            this.dtFrom.ValueChanged += new System.EventHandler(this.dtFrom_ValueChanged);
            this.dtFrom.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtFrom_KeyDown);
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnGeneralte);
            this.pnlMain.Controls.Add(this.radOpen);
            this.pnlMain.Controls.Add(this.radClose);
            this.pnlMain.Controls.Add(this.dtTo);
            this.pnlMain.Controls.Add(this.dtFrom);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.txtDescription);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblStartingDate);
            this.pnlMain.Controls.Add(this.lblEndDate);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.lblName);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // btnGeneralte
            // 
            resources.ApplyResources(this.btnGeneralte, "btnGeneralte");
            this.btnGeneralte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnGeneralte, resources.GetString("btnGeneralte.Error"));
            this.btnGeneralte.FlatAppearance.BorderSize = 0;
            this.btnGeneralte.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnGeneralte, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnGeneralte.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnGeneralte, ((int)(resources.GetObject("btnGeneralte.IconPadding"))));
            this.btnGeneralte.Name = "btnGeneralte";
            this.btnGeneralte.UseVisualStyleBackColor = false;
            this.btnGeneralte.Click += new System.EventHandler(this.btnGeneralte_Click);
            // 
            // pnlDetail
            // 
            resources.ApplyResources(this.pnlDetail, "pnlDetail");
            this.pnlDetail.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDetail.Controls.Add(this.atMonthGridView);
            this.errProvider.SetError(this.pnlDetail, resources.GetString("pnlDetail.Error"));
            this.errProvider.SetIconAlignment(this.pnlDetail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlDetail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlDetail, ((int)(resources.GetObject("pnlDetail.IconPadding"))));
            this.pnlDetail.Name = "pnlDetail";
            // 
            // atGradientPanel1
            // 
            resources.ApplyResources(this.atGradientPanel1, "atGradientPanel1");
            this.atGradientPanel1.AllowMultiSelect = false;
            this.atGradientPanel1.Angle = 120F;
            this.atGradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.atGradientPanel1.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.errProvider.SetError(this.atGradientPanel1, resources.GetString("atGradientPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atGradientPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atGradientPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atGradientPanel1, ((int)(resources.GetObject("atGradientPanel1.IconPadding"))));
            this.atGradientPanel1.Name = "atGradientPanel1";
            this.atGradientPanel1.Selected = false;
            this.atGradientPanel1.TextAdjestmentHeight = 0;
            this.atGradientPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atGradientPanel1.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // FinancialPeriodView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.atGradientPanel1);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlMain);
            this.Name = "FinancialPeriodView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.FinancialPeriodView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.FinancialPeriodView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.FinancialPeriodView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.FinancialPeriodView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.FinancialPeriodView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.FinancialPeriodView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.FinancialPeriodView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FinancialPeriodView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.FinancialPeriodView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.FinancialPeriodView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlDetail, 0);
            this.Controls.SetChildIndex(this.atGradientPanel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.atMonthGridView)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindFiscalPeriodDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblDescription;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel lblStartingDate;
        private atACCFramework.UserControls.atLabel lblEndDate;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atGridView atMonthGridView;
        private System.Windows.Forms.BindingSource bindFiscalPeriodDTL;
        private atACCFramework.UserControls.atRadioButton radClose;
        private atACCFramework.UserControls.atRadioButton radOpen;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atPanel pnlDetail;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Status;
        private atACCFramework.UserControls.atGradientPanel atGradientPanel1;
        private atACCFramework.UserControls.atButton btnGeneralte;
    }
}