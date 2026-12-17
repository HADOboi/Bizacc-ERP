namespace atACC.Tools
{
    partial class frmCodeGeneration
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
            this.lblTableName = new System.Windows.Forms.Label();
            this.dgTableColumns = new System.Windows.Forms.DataGridView();
            this.col_ColumnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTableCount = new System.Windows.Forms.Label();
            this.chkShowLog = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEntityName = new System.Windows.Forms.TextBox();
            this.cbTableName = new System.Windows.Forms.ComboBox();
            this.bindData = new System.Windows.Forms.BindingSource(this.components);
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGenerateLog = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgTableColumns)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindData)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTableName
            // 
            this.lblTableName.AutoSize = true;
            this.lblTableName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableName.Location = new System.Drawing.Point(14, 37);
            this.lblTableName.Name = "lblTableName";
            this.lblTableName.Size = new System.Drawing.Size(65, 13);
            this.lblTableName.TabIndex = 0;
            this.lblTableName.Text = "Table Name";
            // 
            // dgTableColumns
            // 
            this.dgTableColumns.AllowUserToAddRows = false;
            this.dgTableColumns.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgTableColumns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgTableColumns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgTableColumns.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_ColumnName,
            this.col_DataType});
            this.dgTableColumns.Location = new System.Drawing.Point(12, 88);
            this.dgTableColumns.Name = "dgTableColumns";
            this.dgTableColumns.Size = new System.Drawing.Size(468, 268);
            this.dgTableColumns.TabIndex = 2;
            // 
            // col_ColumnName
            // 
            this.col_ColumnName.DataPropertyName = "ColumnName";
            this.col_ColumnName.FillWeight = 112.173F;
            this.col_ColumnName.HeaderText = "Column Name";
            this.col_ColumnName.Name = "col_ColumnName";
            this.col_ColumnName.ReadOnly = true;
            // 
            // col_DataType
            // 
            this.col_DataType.DataPropertyName = "datatype";
            this.col_DataType.FillWeight = 108.8078F;
            this.col_DataType.HeaderText = "DataType";
            this.col_DataType.Name = "col_DataType";
            this.col_DataType.ReadOnly = true;
            this.col_DataType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_DataType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(297, 6);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(88, 29);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "&Generate SPs";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(391, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 29);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnGenerateLog);
            this.panel1.Controls.Add(this.lblTableCount);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnGenerate);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 362);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(487, 41);
            this.panel1.TabIndex = 5;
            // 
            // lblTableCount
            // 
            this.lblTableCount.AutoSize = true;
            this.lblTableCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableCount.Location = new System.Drawing.Point(9, 12);
            this.lblTableCount.Name = "lblTableCount";
            this.lblTableCount.Size = new System.Drawing.Size(79, 15);
            this.lblTableCount.TabIndex = 5;
            this.lblTableCount.Text = "Table Count: ";
            // 
            // chkShowLog
            // 
            this.chkShowLog.AutoSize = true;
            this.chkShowLog.Location = new System.Drawing.Point(362, 15);
            this.chkShowLog.Name = "chkShowLog";
            this.chkShowLog.Size = new System.Drawing.Size(109, 17);
            this.chkShowLog.TabIndex = 7;
            this.chkShowLog.Text = "Show Log Tables";
            this.chkShowLog.UseVisualStyleBackColor = true;
            this.chkShowLog.CheckedChanged += new System.EventHandler(this.chkShowLog_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "EntityName";
            // 
            // txtEntityName
            // 
            this.txtEntityName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEntityName.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEntityName.Location = new System.Drawing.Point(86, 56);
            this.txtEntityName.Name = "txtEntityName";
            this.txtEntityName.Size = new System.Drawing.Size(387, 21);
            this.txtEntityName.TabIndex = 7;
            // 
            // cbTableName
            // 
            this.cbTableName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbTableName.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTableName.FormattingEnabled = true;
            this.cbTableName.Location = new System.Drawing.Point(86, 33);
            this.cbTableName.Name = "cbTableName";
            this.cbTableName.Size = new System.Drawing.Size(387, 23);
            this.cbTableName.TabIndex = 8;
            this.cbTableName.SelectedIndexChanged += new System.EventHandler(this.cbTableName_SelectedIndexChanged);
            this.cbTableName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbTableName_KeyDown_1);
            // 
            // bindData
            // 
            this.bindData.AllowNew = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(86, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(270, 21);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Search";
            // 
            // btnGenerateLog
            // 
            this.btnGenerateLog.Location = new System.Drawing.Point(203, 6);
            this.btnGenerateLog.Name = "btnGenerateLog";
            this.btnGenerateLog.Size = new System.Drawing.Size(88, 29);
            this.btnGenerateLog.TabIndex = 6;
            this.btnGenerateLog.Text = "&Generate Log";
            this.btnGenerateLog.UseVisualStyleBackColor = true;
            this.btnGenerateLog.Click += new System.EventHandler(this.btnGenerateLog_Click);
            // 
            // frmCodeGeneration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 403);
            this.Controls.Add(this.chkShowLog);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbTableName);
            this.Controls.Add(this.txtEntityName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgTableColumns);
            this.Controls.Add(this.lblTableName);
            this.Name = "frmCodeGeneration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Code Generation";
            this.Load += new System.EventHandler(this.frmCodeGeneration_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgTableColumns)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTableName;
        private System.Windows.Forms.DataGridView dgTableColumns;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.BindingSource bindData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEntityName;
        private System.Windows.Forms.ComboBox cbTableName;
		private System.Windows.Forms.Label lblTableCount;
		private System.Windows.Forms.CheckBox chkShowLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ColumnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DataType;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGenerateLog;
    }
}

