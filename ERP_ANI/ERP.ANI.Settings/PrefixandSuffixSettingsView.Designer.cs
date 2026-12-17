namespace atACC.ANI.Settings
{
    partial class PrefixandSuffixSettingsView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrefixandSuffixSettingsView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgPrefixAndSuffix = new atACCFramework.UserControls.atGridView();
            this.bindprefixsetting = new System.Windows.Forms.BindingSource(this.components);
            this.Col_TransactionTypes = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_Branch = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_Type = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_Prefix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Suffix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPrefixAndSuffix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindprefixsetting)).BeginInit();
            this.SuspendLayout();
            // 
            // dgPrefixAndSuffix
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgPrefixAndSuffix.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgPrefixAndSuffix, "dgPrefixAndSuffix");
            this.dgPrefixAndSuffix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPrefixAndSuffix.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgPrefixAndSuffix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgPrefixAndSuffix.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_TransactionTypes,
            this.Col_Branch,
            this.Col_Type,
            this.Col_Prefix,
            this.Col_Suffix});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgPrefixAndSuffix.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgPrefixAndSuffix.EnableHeadersVisualStyles = false;
            this.dgPrefixAndSuffix.EnterKeyNavigation = false;
            this.dgPrefixAndSuffix.LastKey = System.Windows.Forms.Keys.None;
            this.dgPrefixAndSuffix.Name = "dgPrefixAndSuffix";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPrefixAndSuffix.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            // 
            // Col_TransactionTypes
            // 
            this.Col_TransactionTypes.DataPropertyName = "FK_TransactionTypeID";
            this.Col_TransactionTypes.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            resources.ApplyResources(this.Col_TransactionTypes, "Col_TransactionTypes");
            this.Col_TransactionTypes.Name = "Col_TransactionTypes";
            this.Col_TransactionTypes.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_TransactionTypes.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_Branch
            // 
            this.Col_Branch.DataPropertyName = "FK_DepoBranchID";
            this.Col_Branch.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            resources.ApplyResources(this.Col_Branch, "Col_Branch");
            this.Col_Branch.Name = "Col_Branch";
            this.Col_Branch.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Branch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_Type
            // 
            this.Col_Type.DataPropertyName = "FK_TypeID";
            this.Col_Type.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            resources.ApplyResources(this.Col_Type, "Col_Type");
            this.Col_Type.Name = "Col_Type";
            this.Col_Type.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Type.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_Prefix
            // 
            this.Col_Prefix.DataPropertyName = "Prefix";
            resources.ApplyResources(this.Col_Prefix, "Col_Prefix");
            this.Col_Prefix.Name = "Col_Prefix";
            // 
            // Col_Suffix
            // 
            this.Col_Suffix.DataPropertyName = "Suffix";
            resources.ApplyResources(this.Col_Suffix, "Col_Suffix");
            this.Col_Suffix.Name = "Col_Suffix";
            // 
            // PrefixandSuffixSettingsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgPrefixAndSuffix);
            this.Name = "PrefixandSuffixSettingsView";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.PrefixandSuffixSettingsView_atOkClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.PrefixandSuffixSettingsView_atValidate);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.PrefixandSuffixSettingsView_atInitialise);
            this.Controls.SetChildIndex(this.dgPrefixAndSuffix, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPrefixAndSuffix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindprefixsetting)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGridView dgPrefixAndSuffix;
        private System.Windows.Forms.BindingSource bindprefixsetting;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_TransactionTypes;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Branch;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Prefix;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Suffix;
    }
}