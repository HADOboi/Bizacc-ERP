namespace atACC.CRM.UI.Graphs
{
    partial class frmWarrantyList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWarrantyList));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.lblTitle = new atACCFramework.UserControls.atLabel();
            this.lblDownArrowPeriods = new atACCFramework.UserControls.atLabel();
            this.lblPeriods = new atACCFramework.UserControls.atLabel();
            this.cmbPeriods = new atACCFramework.UserControls.ComboBoxExt();
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Party = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SerialNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SerialNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.dgDetails);
            this.pnlMain.Name = "pnlMain";
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            this.dgDetails.AllowUserToResizeColumns = false;
            this.dgDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9F);
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgDetails.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.col_Type,
            this.Col_Party,
            this.Col_Name,
            this.Col_WarrantyDate,
            this.Col_ItemNote,
            this.Col_SerialNo1,
            this.Col_SerialNo2});
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellContentDoubleClick);
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RequiredField = false;
            // 
            // lblDownArrowPeriods
            // 
            resources.ApplyResources(this.lblDownArrowPeriods, "lblDownArrowPeriods");
            this.lblDownArrowPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowPeriods.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowPeriods.Name = "lblDownArrowPeriods";
            this.lblDownArrowPeriods.RequiredField = false;
            this.lblDownArrowPeriods.Click += new System.EventHandler(this.lblDownArrowPeriods_Click);
            // 
            // lblPeriods
            // 
            resources.ApplyResources(this.lblPeriods, "lblPeriods");
            this.lblPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblPeriods.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblPeriods.Name = "lblPeriods";
            this.lblPeriods.RequiredField = false;
            // 
            // cmbPeriods
            // 
            resources.ApplyResources(this.cmbPeriods, "cmbPeriods");
            this.cmbPeriods.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriods.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriods.DropDownHeight = 300;
            this.cmbPeriods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriods.FormattingEnabled = true;
            this.cmbPeriods.Name = "cmbPeriods";
            this.cmbPeriods.SelectedIndexChanged += new System.EventHandler(this.cmbPeriods_SelectedIndexChanged);
            this.cmbPeriods.SelectedValueChanged += new System.EventHandler(this.cmbPeriods_SelectedValueChanged);
            // 
            // Col_id
            // 
            this.Col_id.DataPropertyName = "id";
            resources.ApplyResources(this.Col_id, "Col_id");
            this.Col_id.Name = "Col_id";
            this.Col_id.ReadOnly = true;
            // 
            // col_Type
            // 
            this.col_Type.DataPropertyName = "Type";
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9F);
            this.col_Type.DefaultCellStyle = dataGridViewCellStyle6;
            this.col_Type.FillWeight = 165.1369F;
            resources.ApplyResources(this.col_Type, "col_Type");
            this.col_Type.Name = "col_Type";
            this.col_Type.ReadOnly = true;
            // 
            // Col_Party
            // 
            this.Col_Party.DataPropertyName = "Party";
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_Party.DefaultCellStyle = dataGridViewCellStyle7;
            this.Col_Party.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_Party, "Col_Party");
            this.Col_Party.Name = "Col_Party";
            this.Col_Party.ReadOnly = true;
            // 
            // Col_Name
            // 
            this.Col_Name.DataPropertyName = "Name";
            resources.ApplyResources(this.Col_Name, "Col_Name");
            this.Col_Name.Name = "Col_Name";
            this.Col_Name.ReadOnly = true;
            // 
            // Col_WarrantyDate
            // 
            this.Col_WarrantyDate.DataPropertyName = "WarrantyDate";
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_WarrantyDate.DefaultCellStyle = dataGridViewCellStyle8;
            this.Col_WarrantyDate.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_WarrantyDate, "Col_WarrantyDate");
            this.Col_WarrantyDate.Name = "Col_WarrantyDate";
            this.Col_WarrantyDate.ReadOnly = true;
            // 
            // Col_ItemNote
            // 
            this.Col_ItemNote.DataPropertyName = "ItemNote";
            resources.ApplyResources(this.Col_ItemNote, "Col_ItemNote");
            this.Col_ItemNote.Name = "Col_ItemNote";
            this.Col_ItemNote.ReadOnly = true;
            // 
            // Col_SerialNo1
            // 
            this.Col_SerialNo1.DataPropertyName = "SerialNo1";
            resources.ApplyResources(this.Col_SerialNo1, "Col_SerialNo1");
            this.Col_SerialNo1.Name = "Col_SerialNo1";
            this.Col_SerialNo1.ReadOnly = true;
            // 
            // Col_SerialNo2
            // 
            this.Col_SerialNo2.DataPropertyName = "SerialNo2";
            resources.ApplyResources(this.Col_SerialNo2, "Col_SerialNo2");
            this.Col_SerialNo2.Name = "Col_SerialNo2";
            this.Col_SerialNo2.ReadOnly = true;
            // 
            // frmWarrantyList
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblDownArrowPeriods);
            this.Controls.Add(this.lblPeriods);
            this.Controls.Add(this.cmbPeriods);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmWarrantyList";
            this.Load += new System.EventHandler(this.frmWarrantyList_Load);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgDetails;
        private atACCFramework.UserControls.atLabel lblTitle;
        private atACCFramework.UserControls.atLabel lblDownArrowPeriods;
        private atACCFramework.UserControls.atLabel lblPeriods;
        private atACCFramework.UserControls.ComboBoxExt cmbPeriods;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Party;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ItemNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SerialNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SerialNo2;
    }
}
