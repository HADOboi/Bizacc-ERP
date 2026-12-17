namespace atACC.CRM.Masters
{
    partial class SearchLeadView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchLeadView));
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.txtItem = new atACCFramework.UserControls.TextBoxExt();
            this.lstItemSearch = new System.Windows.Forms.ListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVoucherNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrLeadName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrLeadOwner = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrMobileNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrLeadMode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrLeadSource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSelectedItem = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnSeperator0
            // 
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            resources.ApplyResources(this.btnClose, "btnClose");
            // 
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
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
            this.txtItem.isTouchable = false;
            this.txtItem.Name = "txtItem";
            this.txtItem.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            this.txtItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItem_KeyDown);
            // 
            // lstItemSearch
            // 
            this.lstItemSearch.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstItemSearch.BackColor = System.Drawing.Color.White;
            this.lstItemSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstItemSearch.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrid,
            this.hdrVoucherNo,
            this.hdrLeadName,
            this.hdrLeadOwner,
            this.hdrMobileNumber,
            this.hdrLeadMode,
            this.hdrLeadSource});
            resources.ApplyResources(this.lstItemSearch, "lstItemSearch");
            this.lstItemSearch.FullRowSelect = true;
            this.lstItemSearch.GridLines = true;
            this.lstItemSearch.HideSelection = false;
            this.lstItemSearch.Name = "lstItemSearch";
            this.lstItemSearch.ShowItemToolTips = true;
            this.lstItemSearch.UseCompatibleStateImageBehavior = false;
            this.lstItemSearch.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.lstItemSearch_ItemSelectionChanged);
            this.lstItemSearch.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstItemSearch_MouseDoubleClick);
            // 
            // hdrid
            // 
            resources.ApplyResources(this.hdrid, "hdrid");
            // 
            // hdrVoucherNo
            // 
            resources.ApplyResources(this.hdrVoucherNo, "hdrVoucherNo");
            // 
            // hdrLeadName
            // 
            resources.ApplyResources(this.hdrLeadName, "hdrLeadName");
            // 
            // hdrLeadOwner
            // 
            resources.ApplyResources(this.hdrLeadOwner, "hdrLeadOwner");
            // 
            // hdrMobileNumber
            // 
            resources.ApplyResources(this.hdrMobileNumber, "hdrMobileNumber");
            // 
            // hdrLeadMode
            // 
            resources.ApplyResources(this.hdrLeadMode, "hdrLeadMode");
            // 
            // hdrLeadSource
            // 
            resources.ApplyResources(this.hdrLeadSource, "hdrLeadSource");
            // 
            // btnSelectedItem
            // 
            resources.ApplyResources(this.btnSelectedItem, "btnSelectedItem");
            this.btnSelectedItem.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectedItem.ForeColor = System.Drawing.Color.DimGray;
            this.btnSelectedItem.Name = "btnSelectedItem";
            this.btnSelectedItem.RequiredField = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedValueChanged += new System.EventHandler(this.cmbStatus_SelectedValueChanged);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // SearchLeadView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnSelectedItem);
            this.Controls.Add(this.lstItemSearch);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.txtItem);
            this.Name = "SearchLeadView";
            this.Activated += new System.EventHandler(this.SearchLeadView_Activated);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchLeadView_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SearchLeadView_KeyPress);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.txtItem, 0);
            this.Controls.SetChildIndex(this.pcSearch, 0);
            this.Controls.SetChildIndex(this.lstItemSearch, 0);
            this.Controls.SetChildIndex(this.btnSelectedItem, 0);
            this.Controls.SetChildIndex(this.cmbStatus, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pcSearch;
        private atACCFramework.UserControls.TextBoxExt txtItem;
        private System.Windows.Forms.ListView lstItemSearch;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrVoucherNo;
        private System.Windows.Forms.ColumnHeader hdrLeadName;
        private System.Windows.Forms.ColumnHeader hdrLeadOwner;
        private System.Windows.Forms.ColumnHeader hdrMobileNumber;
        private System.Windows.Forms.ColumnHeader hdrLeadMode;
        private System.Windows.Forms.ColumnHeader hdrLeadSource;
        private atACCFramework.UserControls.atLabel btnSelectedItem;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
    }
}