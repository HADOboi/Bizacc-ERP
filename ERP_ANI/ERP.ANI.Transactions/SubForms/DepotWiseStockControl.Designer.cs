namespace atACC.ANI.Transactions.SubForms
{
    partial class DepotWiseStockControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCaption = new atACCFramework.UserControls.atLabel();
            this.dgDepotStock = new atACCFramework.UserControls.atGridView();
            this.col_DS_Depot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DS_Batch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DS_Stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepotStock)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCaption
            // 
            this.lblCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblCaption.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCaption.ForeColor = System.Drawing.Color.White;
            this.lblCaption.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCaption.Location = new System.Drawing.Point(0, 0);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.RequiredField = false;
            this.lblCaption.Size = new System.Drawing.Size(469, 22);
            this.lblCaption.TabIndex = 62;
            this.lblCaption.Text = "Depot wise Stock";
            this.lblCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgDepotStock
            // 
            this.dgDepotStock.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDepotStock.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDepotStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgDepotStock.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgDepotStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgDepotStock.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDepotStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDepotStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDepotStock.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_DS_Depot,
            this.col_DS_Batch,
            this.col_DS_Stock});
            this.dgDepotStock.EnableHeadersVisualStyles = false;
            this.dgDepotStock.EnterKeyNavigation = false;
            this.dgDepotStock.GridColor = System.Drawing.SystemColors.Window;
            this.dgDepotStock.LastKey = System.Windows.Forms.Keys.None;
            this.dgDepotStock.Location = new System.Drawing.Point(0, 22);
            this.dgDepotStock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgDepotStock.Name = "dgDepotStock";
            this.dgDepotStock.RowHeadersVisible = false;
            this.dgDepotStock.RowHeadersWidth = 30;
            this.dgDepotStock.sGridID = null;
            this.dgDepotStock.Size = new System.Drawing.Size(469, 116);
            this.dgDepotStock.TabIndex = 61;
            // 
            // col_DS_Depot
            // 
            this.col_DS_Depot.DataPropertyName = "Depot";
            this.col_DS_Depot.HeaderText = "Depot";
            this.col_DS_Depot.Name = "col_DS_Depot";
            // 
            // col_DS_Batch
            // 
            this.col_DS_Batch.DataPropertyName = "Batch";
            this.col_DS_Batch.HeaderText = "Batch";
            this.col_DS_Batch.Name = "col_DS_Batch";
            // 
            // col_DS_Stock
            // 
            this.col_DS_Stock.DataPropertyName = "Stock";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_DS_Stock.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_DS_Stock.HeaderText = "Stock";
            this.col_DS_Stock.Name = "col_DS_Stock";
            // 
            // DepotWiseStockControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.dgDepotStock);
            this.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "DepotWiseStockControl";
            this.Size = new System.Drawing.Size(469, 139);
            ((System.ComponentModel.ISupportInitialize)(this.dgDepotStock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblCaption;
        private atACCFramework.UserControls.atGridView dgDepotStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DS_Depot;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DS_Batch;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DS_Stock;
    }
}
