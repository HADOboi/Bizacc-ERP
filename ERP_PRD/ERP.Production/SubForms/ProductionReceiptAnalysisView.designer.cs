namespace atACC.Production.SubForms
{
    partial class ProductionReceiptAnalysisView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductionReceiptAnalysisView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.dgAnalysis = new atACCFramework.UserControls.atGridView();
            this.col_AnalysisType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_AnalysisValue = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Percentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindAnalysis = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgAnalysis)).BeginInit();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindAnalysis)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // dgAnalysis
            // 
            resources.ApplyResources(this.dgAnalysis, "dgAnalysis");
            this.dgAnalysis.AllowUserToOrderColumns = true;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgAnalysis.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dgAnalysis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAnalysis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgAnalysis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgAnalysis.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_AnalysisType,
            this.col_AnalysisValue,
            this.col_Percentage,
            this.col_Value});
            this.dgAnalysis.EnableHeadersVisualStyles = false;
            this.dgAnalysis.EnterKeyNavigation = false;
            this.dgAnalysis.LastKey = System.Windows.Forms.Keys.None;
            this.dgAnalysis.Name = "dgAnalysis";
            this.dgAnalysis.sGridID = null;
            this.dgAnalysis.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgAnalysis_CellBeginEdit);
            this.dgAnalysis.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgAnalysis_CellEndEdit);
            this.dgAnalysis.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgAnalysis_CellValidating);
            this.dgAnalysis.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgAnalysis_DataError);
            this.dgAnalysis.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgAnalysis_EditingControlShowing);
            // 
            // col_AnalysisType
            // 
            this.col_AnalysisType.DataPropertyName = "FK_MTAnalysisType";
            this.col_AnalysisType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_AnalysisType.FillWeight = 123.9363F;
            this.col_AnalysisType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_AnalysisType, "col_AnalysisType");
            this.col_AnalysisType.Name = "col_AnalysisType";
            // 
            // col_AnalysisValue
            // 
            this.col_AnalysisValue.DataPropertyName = "FK_MVAnalysisValue";
            this.col_AnalysisValue.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_AnalysisValue.FillWeight = 123.9363F;
            this.col_AnalysisValue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_AnalysisValue, "col_AnalysisValue");
            this.col_AnalysisValue.Name = "col_AnalysisValue";
            // 
            // col_Percentage
            // 
            this.col_Percentage.DataPropertyName = "Percentage";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Percentage.DefaultCellStyle = dataGridViewCellStyle15;
            this.col_Percentage.FillWeight = 71.06599F;
            resources.ApplyResources(this.col_Percentage, "col_Percentage");
            this.col_Percentage.Name = "col_Percentage";
            this.col_Percentage.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Percentage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_Value
            // 
            this.col_Value.DataPropertyName = "Value";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Value.DefaultCellStyle = dataGridViewCellStyle16;
            this.col_Value.FillWeight = 81.06141F;
            resources.ApplyResources(this.col_Value, "col_Value");
            this.col_Value.Name = "col_Value";
            this.col_Value.ReadOnly = true;
            this.col_Value.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.Name = "atPanel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // bindAnalysis
            // 
            this.bindAnalysis.AddingNew += new System.ComponentModel.AddingNewEventHandler(this.bindAnalysis_AddingNew);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.dgAnalysis);
            this.pnlMain.Name = "pnlMain";
            // 
            // ProductionReceiptAnalysisView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.atPanel1);
            this.KeyPreview = true;
            this.Name = "ProductionReceiptAnalysisView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPurchaseAnalysis_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPurchaseAnalysis_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgAnalysis)).EndInit();
            this.atPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindAnalysis)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atGridView dgAnalysis;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindAnalysis;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AnalysisType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AnalysisValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Percentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
        private atACCFramework.UserControls.atPanel pnlMain;
    }
}