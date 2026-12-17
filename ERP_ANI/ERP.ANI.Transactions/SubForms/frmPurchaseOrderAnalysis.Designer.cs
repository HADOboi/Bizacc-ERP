namespace atACC.ANI.Transactions.SubForms
{
    partial class frmPurchaseOrderAnalysis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseOrderAnalysis));
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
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
            this.atPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgAnalysis)).BeginInit();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindAnalysis)).BeginInit();
            this.SuspendLayout();
            // 
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.Color.Transparent;
            this.atPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel2.Controls.Add(this.atLabel5);
            this.atPanel2.Name = "atPanel2";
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
            this.dgAnalysis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
            this.col_Percentage.FillWeight = 71.06599F;
            resources.ApplyResources(this.col_Percentage, "col_Percentage");
            this.col_Percentage.Name = "col_Percentage";
            this.col_Percentage.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Percentage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_Value
            // 
            this.col_Value.DataPropertyName = "Value";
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
            this.atPanel1.BackColor = System.Drawing.Color.Transparent;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.Name = "atPanel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.Transparent;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // bindAnalysis
            // 
            this.bindAnalysis.AddingNew += new System.ComponentModel.AddingNewEventHandler(this.bindAnalysis_AddingNew);
            // 
            // frmPurchaseOrderAnalysis
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atPanel2);
            this.Controls.Add(this.dgAnalysis);
            this.Controls.Add(this.atPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.KeyPreview = true;
            this.Name = "frmPurchaseOrderAnalysis";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPurchaseAnalysis_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPurchaseAnalysis_KeyDown);
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgAnalysis)).EndInit();
            this.atPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindAnalysis)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atGridView dgAnalysis;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindAnalysis;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AnalysisType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AnalysisValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Percentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
    }
}