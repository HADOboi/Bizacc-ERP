namespace atACC.ADM.Masters
{
    partial class CommissionSlabView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommissionSlabView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.pnlSlabView = new atACCFramework.UserControls.atPanel();
            this.dgCommissionSlabDet = new atACCFramework.UserControls.atGridView();
            this.ColStartDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.ColEndDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.ColRangeFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRangeTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory8 = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.bindCommissionSlabDet = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlSlabView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgCommissionSlabDet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCommissionSlabDet)).BeginInit();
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
            // pnlSlabView
            // 
            resources.ApplyResources(this.pnlSlabView, "pnlSlabView");
            this.pnlSlabView.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSlabView.Controls.Add(this.dgCommissionSlabDet);
            this.pnlSlabView.Controls.Add(this.lblDescription);
            this.pnlSlabView.Controls.Add(this.txtDescription);
            this.pnlSlabView.Controls.Add(this.txtCode);
            this.pnlSlabView.Controls.Add(this.txtName);
            this.pnlSlabView.Controls.Add(this.lblMandatory1);
            this.pnlSlabView.Controls.Add(this.lblMandatory2);
            this.pnlSlabView.Controls.Add(this.lblMandatory8);
            this.pnlSlabView.Controls.Add(this.lblCode);
            this.pnlSlabView.Controls.Add(this.lblName);
            this.errProvider.SetError(this.pnlSlabView, resources.GetString("pnlSlabView.Error"));
            this.errProvider.SetIconAlignment(this.pnlSlabView, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSlabView.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSlabView, ((int)(resources.GetObject("pnlSlabView.IconPadding"))));
            this.pnlSlabView.Name = "pnlSlabView";
            // 
            // dgCommissionSlabDet
            // 
            resources.ApplyResources(this.dgCommissionSlabDet, "dgCommissionSlabDet");
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgCommissionSlabDet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgCommissionSlabDet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgCommissionSlabDet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgCommissionSlabDet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgCommissionSlabDet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColStartDate,
            this.ColEndDate,
            this.ColRangeFrom,
            this.ColRangeTo,
            this.ColValue});
            this.dgCommissionSlabDet.EnableHeadersVisualStyles = false;
            this.dgCommissionSlabDet.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgCommissionSlabDet, resources.GetString("dgCommissionSlabDet.Error"));
            this.errProvider.SetIconAlignment(this.dgCommissionSlabDet, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgCommissionSlabDet.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgCommissionSlabDet, ((int)(resources.GetObject("dgCommissionSlabDet.IconPadding"))));
            this.dgCommissionSlabDet.LastKey = System.Windows.Forms.Keys.None;
            this.dgCommissionSlabDet.Name = "dgCommissionSlabDet";
            this.dgCommissionSlabDet.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgCommissionSlabDet_EditingControlShowing);
            // 
            // ColStartDate
            // 
            this.ColStartDate.DataPropertyName = "StartDate";
            this.ColStartDate.FillWeight = 100.9859F;
            resources.ApplyResources(this.ColStartDate, "ColStartDate");
            this.ColStartDate.Name = "ColStartDate";
            this.ColStartDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColStartDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ColEndDate
            // 
            this.ColEndDate.DataPropertyName = "EndDate";
            resources.ApplyResources(this.ColEndDate, "ColEndDate");
            this.ColEndDate.Name = "ColEndDate";
            // 
            // ColRangeFrom
            // 
            this.ColRangeFrom.DataPropertyName = "RangeFrom";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.ColRangeFrom.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.ColRangeFrom, "ColRangeFrom");
            this.ColRangeFrom.Name = "ColRangeFrom";
            // 
            // ColRangeTo
            // 
            this.ColRangeTo.DataPropertyName = "RangeTo";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.ColRangeTo.DefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.ColRangeTo, "ColRangeTo");
            this.ColRangeTo.Name = "ColRangeTo";
            // 
            // ColValue
            // 
            this.ColValue.DataPropertyName = "Value";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.ColValue.DefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.ColValue, "ColValue");
            this.ColValue.Name = "ColValue";
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.errProvider.SetError(this.lblDescription, resources.GetString("lblDescription.Error"));
            this.errProvider.SetIconAlignment(this.lblDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDescription, ((int)(resources.GetObject("lblDescription.IconPadding"))));
            this.lblDescription.Name = "lblDescription";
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
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCode, resources.GetString("txtCode.Error"));
            this.txtCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCode, ((int)(resources.GetObject("txtCode.IconPadding"))));
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumbersOnly = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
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
            // lblMandatory8
            // 
            resources.ApplyResources(this.lblMandatory8, "lblMandatory8");
            this.errProvider.SetError(this.lblMandatory8, resources.GetString("lblMandatory8.Error"));
            this.lblMandatory8.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory8.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory8, ((int)(resources.GetObject("lblMandatory8.IconPadding"))));
            this.lblMandatory8.Name = "lblMandatory8";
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
            // CommissionSlabView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlSlabView);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "CommissionSlabView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.CommissionSlabView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.CommissionSlabView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.CommissionSlabView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.CommissionSlabView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.CommissionSlabView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.CommissionSlabView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.CommissionSlabView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.CommissionSlabView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CommissionSlabView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.CommissionSlabView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.CommissionSlabView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlSlabView, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlSlabView.ResumeLayout(false);
            this.pnlSlabView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgCommissionSlabDet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCommissionSlabDet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSlabView;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory8;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblName;
        private atACCFramework.UserControls.atGridView dgCommissionSlabDet;
        private System.Windows.Forms.Label lblDescription;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private System.Windows.Forms.BindingSource bindCommissionSlabDet;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn ColStartDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn ColEndDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRangeFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRangeTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColValue;
    }
}