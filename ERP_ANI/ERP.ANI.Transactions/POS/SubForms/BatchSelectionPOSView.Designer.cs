namespace atACC.ANI.Transactions
{
    partial class BatchSelectionPOSView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BatchSelectionPOSView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblPCodeName = new System.Windows.Forms.Label();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.txtItem = new atACCFramework.UserControls.TextBoxExt();
            this.btnCancel = new System.Windows.Forms.Button();
            this.dgBatch = new atACCFramework.UserControls.atGridView();
            this.bindBatch = new System.Windows.Forms.BindingSource(this.components);
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Batch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ExpDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ManDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgBatch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBatch)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPCodeName
            // 
            this.lblPCodeName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.lblPCodeName, "lblPCodeName");
            this.lblPCodeName.ForeColor = System.Drawing.Color.White;
            this.lblPCodeName.Name = "lblPCodeName";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // txtItem
            // 
            this.txtItem.BackColor = System.Drawing.SystemColors.Window;
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtItem, "txtItem");
            this.txtItem.Format = null;
            this.txtItem.isAllowNegative = false;
            this.txtItem.isAllowSpecialChar = false;
            this.txtItem.isNumbersOnly = false;
            this.txtItem.isNumeric = false;
            this.txtItem.isReverseSign = false;
            this.txtItem.isTouchable = true;
            this.txtItem.Name = "txtItem";
            this.txtItem.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItem.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            this.txtItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItem_KeyDown);
            this.txtItem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtItem_KeyPress);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgBatch
            // 
            this.dgBatch.AllowUserToAddRows = false;
            this.dgBatch.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgBatch.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgBatch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgBatch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgBatch, "dgBatch");
            this.dgBatch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgBatch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colslno,
            this.col_Batch,
            this.col_ExpDate,
            this.col_ManDate,
            this.col_PRate,
            this.col_SRate,
            this.colStock});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgBatch.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgBatch.EnableHeadersVisualStyles = false;
            this.dgBatch.EnterKeyNavigation = false;
            this.dgBatch.LastKey = System.Windows.Forms.Keys.None;
            this.dgBatch.Name = "dgBatch";
            this.dgBatch.ReadOnly = true;
            this.dgBatch.RowHeadersVisible = false;
            this.dgBatch.RowTemplate.Height = 35;
            this.dgBatch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgBatch.sGridID = null;
            this.dgBatch.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgBatch_CellContentClick);
            this.dgBatch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgBatch_CellMouseClick);
            this.dgBatch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgBatch_KeyDown);
            // 
            // colslno
            // 
            resources.ApplyResources(this.colslno, "colslno");
            this.colslno.Name = "colslno";
            this.colslno.ReadOnly = true;
            // 
            // col_Batch
            // 
            this.col_Batch.DataPropertyName = "BatchName";
            resources.ApplyResources(this.col_Batch, "col_Batch");
            this.col_Batch.Name = "col_Batch";
            this.col_Batch.ReadOnly = true;
            // 
            // col_ExpDate
            // 
            this.col_ExpDate.DataPropertyName = "ExpiryDatePart";
            resources.ApplyResources(this.col_ExpDate, "col_ExpDate");
            this.col_ExpDate.Name = "col_ExpDate";
            this.col_ExpDate.ReadOnly = true;
            // 
            // col_ManDate
            // 
            this.col_ManDate.DataPropertyName = "ManufDatePart";
            resources.ApplyResources(this.col_ManDate, "col_ManDate");
            this.col_ManDate.Name = "col_ManDate";
            this.col_ManDate.ReadOnly = true;
            // 
            // col_PRate
            // 
            this.col_PRate.DataPropertyName = "PurchaseRate";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_PRate.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.col_PRate, "col_PRate");
            this.col_PRate.Name = "col_PRate";
            this.col_PRate.ReadOnly = true;
            // 
            // col_SRate
            // 
            this.col_SRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SRate.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.col_SRate, "col_SRate");
            this.col_SRate.Name = "col_SRate";
            this.col_SRate.ReadOnly = true;
            // 
            // colStock
            // 
            this.colStock.DataPropertyName = "Stock";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStock.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.colStock, "colStock");
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            // 
            // BatchSelectionPOSView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgBatch);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtItem);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblPCodeName);
            this.KeyPreview = true;
            this.Name = "BatchSelectionPOSView";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.BatchSelectionView_FormClosed);
            this.Shown += new System.EventHandler(this.BatchSelectionView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.BatchSelectionView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgBatch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBatch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPCodeName;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.TextBoxExt txtItem;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.atGridView dgBatch;
        private System.Windows.Forms.BindingSource bindBatch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Batch;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ExpDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ManDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
    }
}