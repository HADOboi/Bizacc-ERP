namespace atACC.ANI.Transactions.Sales.SubForms
{
    partial class SalesAgentJobView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgProducts = new atACCFramework.UserControls.atGridView();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnPrint = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.col_DtlID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_pcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_pname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Agent = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Commission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgProducts)).BeginInit();
            this.atPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(12, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(148, 26);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Sales Agent Job";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(970, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgProducts
            // 
            this.dgProducts.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgProducts.ColumnHeadersHeight = 40;
            this.dgProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_DtlID,
            this.col_SlNo,
            this.col_ProductID,
            this.col_pcode,
            this.col_pname,
            this.col_Qty,
            this.col_FQty,
            this.col_Agent,
            this.col_Commission});
            this.dgProducts.EnableHeadersVisualStyles = false;
            this.dgProducts.EnterKeyNavigation = false;
            this.dgProducts.LastKey = System.Windows.Forms.Keys.None;
            this.dgProducts.Location = new System.Drawing.Point(12, 42);
            this.dgProducts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgProducts.Name = "dgProducts";
            this.dgProducts.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgProducts.sGridID = null;
            this.dgProducts.Size = new System.Drawing.Size(976, 344);
            this.dgProducts.TabIndex = 5;
            this.dgProducts.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgProducts_EditingControlShowing);
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnPrint);
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.ForeColor = System.Drawing.Color.White;
            this.atPanel1.Location = new System.Drawing.Point(12, 394);
            this.atPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.atPanel1.Name = "atPanel1";
            this.atPanel1.Size = new System.Drawing.Size(976, 43);
            this.atPanel1.TabIndex = 6;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnPrint.Location = new System.Drawing.Point(5, 3);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(93, 35);
            this.btnPrint.TabIndex = 2;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(878, 3);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(781, 3);
            this.btnOK.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(93, 35);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // col_DtlID
            // 
            this.col_DtlID.HeaderText = "ID";
            this.col_DtlID.Name = "col_DtlID";
            this.col_DtlID.Visible = false;
            // 
            // col_SlNo
            // 
            this.col_SlNo.DataPropertyName = "SlNo";
            this.col_SlNo.FillWeight = 50F;
            this.col_SlNo.HeaderText = "Sl No";
            this.col_SlNo.Name = "col_SlNo";
            this.col_SlNo.ReadOnly = true;
            // 
            // col_ProductID
            // 
            this.col_ProductID.DataPropertyName = "FK_ProductID";
            this.col_ProductID.HeaderText = "Product ID";
            this.col_ProductID.Name = "col_ProductID";
            this.col_ProductID.Visible = false;
            // 
            // col_pcode
            // 
            this.col_pcode.DataPropertyName = "ProductCode";
            this.col_pcode.FillWeight = 80.4698F;
            this.col_pcode.HeaderText = "Product Code";
            this.col_pcode.Name = "col_pcode";
            this.col_pcode.ReadOnly = true;
            // 
            // col_pname
            // 
            this.col_pname.DataPropertyName = "ProductName";
            this.col_pname.FillWeight = 167.7019F;
            this.col_pname.HeaderText = "Product Name";
            this.col_pname.Name = "col_pname";
            this.col_pname.ReadOnly = true;
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Qty";
            this.col_Qty.FillWeight = 80F;
            this.col_Qty.HeaderText = "Qty";
            this.col_Qty.Name = "col_Qty";
            this.col_Qty.ReadOnly = true;
            // 
            // col_FQty
            // 
            this.col_FQty.DataPropertyName = "FreeQty";
            this.col_FQty.FillWeight = 80F;
            this.col_FQty.HeaderText = "F.Qty";
            this.col_FQty.Name = "col_FQty";
            this.col_FQty.ReadOnly = true;
            // 
            // col_Agent
            // 
            this.col_Agent.DataPropertyName = "FK_AgentID";
            this.col_Agent.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Agent.FillWeight = 150F;
            this.col_Agent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.col_Agent.HeaderText = "Agent";
            this.col_Agent.Name = "col_Agent";
            this.col_Agent.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Agent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_Commission
            // 
            this.col_Commission.DataPropertyName = "AgentCommission";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Commission.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Commission.HeaderText = "Commission";
            this.col_Commission.Name = "col_Commission";
            // 
            // SalesAgentJobView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 450);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.dgProducts);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Name = "SalesAgentJobView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SalesAgentJobView";
            this.Shown += new System.EventHandler(this.SalesAgentJobView_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgProducts)).EndInit();
            this.atPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atGridView dgProducts;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atButton btnPrint;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DtlID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_pcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_pname;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FQty;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Agent;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Commission;
    }
}