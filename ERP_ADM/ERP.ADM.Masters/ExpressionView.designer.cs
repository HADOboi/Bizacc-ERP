namespace atACC.ADM.Masters
{
    partial class ExpressionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpressionView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.pnlExpressionView = new atACCFramework.UserControls.atPanel();
            this.dgExpressionDet = new atACCFramework.UserControls.atGridView();
            this.lblExpression = new System.Windows.Forms.Label();
            this.txtExpression = new atACCFramework.UserControls.TextBoxExt();
            this.txtUnit = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory8 = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.bindExpressionDet = new System.Windows.Forms.BindingSource(this.components);
            this.ColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlExpressionView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgExpressionDet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindExpressionDet)).BeginInit();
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
            // pnlExpressionView
            // 
            resources.ApplyResources(this.pnlExpressionView, "pnlExpressionView");
            this.pnlExpressionView.BackColor = System.Drawing.SystemColors.Window;
            this.pnlExpressionView.Controls.Add(this.dgExpressionDet);
            this.pnlExpressionView.Controls.Add(this.lblExpression);
            this.pnlExpressionView.Controls.Add(this.txtExpression);
            this.pnlExpressionView.Controls.Add(this.txtUnit);
            this.pnlExpressionView.Controls.Add(this.txtName);
            this.pnlExpressionView.Controls.Add(this.lblMandatory8);
            this.pnlExpressionView.Controls.Add(this.lblUnit);
            this.pnlExpressionView.Controls.Add(this.lblName);
            this.pnlExpressionView.Name = "pnlExpressionView";
            // 
            // dgExpressionDet
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgExpressionDet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.dgExpressionDet, "dgExpressionDet");
            this.dgExpressionDet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgExpressionDet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgExpressionDet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgExpressionDet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColName});
            this.dgExpressionDet.EnableHeadersVisualStyles = false;
            this.dgExpressionDet.EnterKeyNavigation = false;
            this.dgExpressionDet.LastKey = System.Windows.Forms.Keys.None;
            this.dgExpressionDet.Name = "dgExpressionDet";
            this.dgExpressionDet.sGridID = null;
            this.dgExpressionDet.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgExpressionDet_EditingControlShowing);
            // 
            // lblExpression
            // 
            resources.ApplyResources(this.lblExpression, "lblExpression");
            this.lblExpression.Name = "lblExpression";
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
            this.txtExpression.isReverseSign = false;
            this.txtExpression.isTouchable = false;
            this.txtExpression.Name = "txtExpression";
            this.txtExpression.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExpression.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUnit
            // 
            resources.ApplyResources(this.txtUnit, "txtUnit");
            this.txtUnit.BackColor = System.Drawing.SystemColors.Window;
            this.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUnit.Format = null;
            this.txtUnit.isAllowNegative = false;
            this.txtUnit.isAllowSpecialChar = false;
            this.txtUnit.isNumbersOnly = false;
            this.txtUnit.isNumeric = false;
            this.txtUnit.isReverseSign = false;
            this.txtUnit.isTouchable = false;
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtUnit.Value2 = new decimal(new int[] {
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
            this.txtName.Format = null;
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isReverseSign = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory8
            // 
            resources.ApplyResources(this.lblMandatory8, "lblMandatory8");
            this.lblMandatory8.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory8.Name = "lblMandatory8";
            // 
            // lblUnit
            // 
            resources.ApplyResources(this.lblUnit, "lblUnit");
            this.lblUnit.Name = "lblUnit";
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            // 
            // ColName
            // 
            this.ColName.DataPropertyName = "Name";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ColName.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.ColName, "ColName");
            this.ColName.Name = "ColName";
            // 
            // ExpressionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlExpressionView);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "ExpressionView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ExpressionView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ExpressionView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ExpressionView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ExpressionView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ExpressionView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ExpressionView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.ExpressionView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ExpressionView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ExpressionView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ExpressionView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ExpressionView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlExpressionView, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlExpressionView.ResumeLayout(false);
            this.pnlExpressionView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgExpressionDet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindExpressionDet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlExpressionView;
        private atACCFramework.UserControls.TextBoxExt txtUnit;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblMandatory8;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblName;
        private atACCFramework.UserControls.atGridView dgExpressionDet;
        private System.Windows.Forms.Label lblExpression;
        private atACCFramework.UserControls.TextBoxExt txtExpression;
        private System.Windows.Forms.BindingSource bindExpressionDet;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColName;
    }
}