namespace atACC.CRM.Transactions.Lead.Sub_Forms
{
    partial class frmLeadProductOrService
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadProductOrService));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.dgProductDetails = new atACCFramework.UserControls.atGridView();
            this.bindLeadProductOrService = new System.Windows.Forms.BindingSource(this.components);
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_LeadHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Type = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Product = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ServiceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindLeadProductOrService)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Controls.Add(this.dgProductDetails);
            this.pnlMain.Name = "pnlMain";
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
            // dgProductDetails
            // 
            resources.ApplyResources(this.dgProductDetails, "dgProductDetails");
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgProductDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProductDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgProductDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgProductDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.Col_LeadHDRID,
            this.col_SlNo,
            this.Col_Type,
            this.col_Code,
            this.col_Product,
            this.col_ProductID,
            this.Col_ServiceID,
            this.col_Qty,
            this.col_ItemNote});
            this.dgProductDetails.EnableHeadersVisualStyles = false;
            this.dgProductDetails.EnterKeyNavigation = false;
            this.dgProductDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgProductDetails.Name = "dgProductDetails";
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.NullValue = null;
            this.dgProductDetails.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.dgProductDetails.sGridID = null;
            this.dgProductDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProductDetails_CellEnter);
            this.dgProductDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgProductDetails_CellValidating);
            this.dgProductDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgProductDetails_DataError);
            this.dgProductDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgProductDetails_EditingControlShowing);
            this.dgProductDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgProductDetails_RowsAdded);
            this.dgProductDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgProductDetails_RowsRemoved);
            // 
            // Col_id
            // 
            this.Col_id.DataPropertyName = "id";
            resources.ApplyResources(this.Col_id, "Col_id");
            this.Col_id.Name = "Col_id";
            // 
            // Col_LeadHDRID
            // 
            this.Col_LeadHDRID.DataPropertyName = "LeadHDRID";
            resources.ApplyResources(this.Col_LeadHDRID, "Col_LeadHDRID");
            this.Col_LeadHDRID.Name = "Col_LeadHDRID";
            // 
            // col_SlNo
            // 
            this.col_SlNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_SlNo.DataPropertyName = "SlNo";
            this.col_SlNo.FillWeight = 111.905F;
            resources.ApplyResources(this.col_SlNo, "col_SlNo");
            this.col_SlNo.Name = "col_SlNo";
            this.col_SlNo.ReadOnly = true;
            // 
            // Col_Type
            // 
            this.Col_Type.DataPropertyName = "ProductOrService";
            this.Col_Type.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_Type, "Col_Type");
            this.Col_Type.Name = "Col_Type";
            // 
            // col_Code
            // 
            this.col_Code.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Code.DataPropertyName = "Code";
            this.col_Code.FillWeight = 95.68391F;
            resources.ApplyResources(this.col_Code, "col_Code");
            this.col_Code.Name = "col_Code";
            this.col_Code.ReadOnly = true;
            this.col_Code.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Product
            // 
            this.col_Product.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Product.DataPropertyName = "Name";
            this.col_Product.FillWeight = 286.4355F;
            resources.ApplyResources(this.col_Product, "col_Product");
            this.col_Product.Name = "col_Product";
            this.col_Product.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Product.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_ProductID
            // 
            this.col_ProductID.DataPropertyName = "ProductID";
            resources.ApplyResources(this.col_ProductID, "col_ProductID");
            this.col_ProductID.Name = "col_ProductID";
            this.col_ProductID.ReadOnly = true;
            // 
            // Col_ServiceID
            // 
            this.Col_ServiceID.DataPropertyName = "ServiceID";
            resources.ApplyResources(this.Col_ServiceID, "Col_ServiceID");
            this.Col_ServiceID.Name = "Col_ServiceID";
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle11;
            this.col_Qty.FillWeight = 91.05099F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            // 
            // col_ItemNote
            // 
            this.col_ItemNote.DataPropertyName = "ItemNote";
            resources.ApplyResources(this.col_ItemNote, "col_ItemNote");
            this.col_ItemNote.Name = "col_ItemNote";
            // 
            // frmLeadProductOrService
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmLeadProductOrService";
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgProductDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindLeadProductOrService)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindLeadProductOrService;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGridView dgProductDetails;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_LeadHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Product;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ServiceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ItemNote;
    }
}