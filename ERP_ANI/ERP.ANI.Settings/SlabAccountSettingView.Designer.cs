namespace atACC.ANI.Settings
{
    partial class SlabAccountSettingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SlabAccountSettingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.bindSlabAccount = new System.Windows.Forms.BindingSource(this.components);
            this.dgSlabAccount = new System.Windows.Forms.DataGridView();
            this.col_SlabType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_TransactionType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_AccountID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindSlabAccount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSlabAccount)).BeginInit();
            this.SuspendLayout();
            // 
            // bindSlabAccount
            // 
            this.bindSlabAccount.AllowNew = true;
            // 
            // dgSlabAccount
            // 
            this.dgSlabAccount.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgSlabAccount.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgSlabAccount, "dgSlabAccount");
            this.dgSlabAccount.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgSlabAccount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSlabAccount.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgSlabAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgSlabAccount.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_SlabType,
            this.col_TransactionType,
            this.col_AccountID});
            this.dgSlabAccount.Name = "dgSlabAccount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSlabAccount.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            // 
            // col_SlabType
            // 
            this.col_SlabType.DataPropertyName = "FK_MVSlabTypeID";
            this.col_SlabType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_SlabType.FillWeight = 55.14435F;
            this.col_SlabType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_SlabType, "col_SlabType");
            this.col_SlabType.Name = "col_SlabType";
            // 
            // col_TransactionType
            // 
            this.col_TransactionType.DataPropertyName = "FK_MVTransactionTypeID";
            this.col_TransactionType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_TransactionType.FillWeight = 91.37056F;
            this.col_TransactionType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TransactionType, "col_TransactionType");
            this.col_TransactionType.Name = "col_TransactionType";
            // 
            // col_AccountID
            // 
            this.col_AccountID.DataPropertyName = "FK_AccountID";
            this.col_AccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_AccountID.FillWeight = 153.4851F;
            this.col_AccountID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_AccountID, "col_AccountID");
            this.col_AccountID.Name = "col_AccountID";
            // 
            // SlabAccountSettingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgSlabAccount);
            this.Name = "SlabAccountSettingView";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.SlabAccountSettingView_atOkClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SlabAccountSettingView_atInitialise);
            this.Controls.SetChildIndex(this.dgSlabAccount, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindSlabAccount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSlabAccount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindSlabAccount;
        private System.Windows.Forms.DataGridView dgSlabAccount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_SlabType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TransactionType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AccountID;
    }
}