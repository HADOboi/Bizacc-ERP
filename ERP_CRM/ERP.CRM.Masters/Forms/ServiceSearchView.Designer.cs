namespace atACC.CRM.Masters
{
    partial class ServiceSearchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServiceSearchView));
            this.lstItemSearch = new System.Windows.Forms.ListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrServiceGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtItem = new atACCFramework.UserControls.TextBoxExt();
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.btnSelectedItem = new atACCFramework.UserControls.atLabel();
            this.radInactive = new System.Windows.Forms.RadioButton();
            this.radActive = new System.Windows.Forms.RadioButton();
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
            // lstItemSearch
            // 
            this.lstItemSearch.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstItemSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstItemSearch.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrid,
            this.hdrCode,
            this.hdrName,
            this.hdrServiceGroup});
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
            // hdrCode
            // 
            resources.ApplyResources(this.hdrCode, "hdrCode");
            // 
            // hdrName
            // 
            resources.ApplyResources(this.hdrName, "hdrName");
            // 
            // hdrServiceGroup
            // 
            resources.ApplyResources(this.hdrServiceGroup, "hdrServiceGroup");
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
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
            // 
            // btnSelectedItem
            // 
            resources.ApplyResources(this.btnSelectedItem, "btnSelectedItem");
            this.btnSelectedItem.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectedItem.ForeColor = System.Drawing.Color.DimGray;
            this.btnSelectedItem.Name = "btnSelectedItem";
            this.btnSelectedItem.RequiredField = false;
            // 
            // radInactive
            // 
            resources.ApplyResources(this.radInactive, "radInactive");
            this.radInactive.Name = "radInactive";
            this.radInactive.TabStop = true;
            this.radInactive.UseVisualStyleBackColor = true;
            this.radInactive.CheckedChanged += new System.EventHandler(this.radInactive_CheckedChanged);
            // 
            // radActive
            // 
            resources.ApplyResources(this.radActive, "radActive");
            this.radActive.Checked = true;
            this.radActive.Name = "radActive";
            this.radActive.TabStop = true;
            this.radActive.UseVisualStyleBackColor = true;
            this.radActive.CheckedChanged += new System.EventHandler(this.radActive_CheckedChanged);
            // 
            // ServiceSearchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.radInactive);
            this.Controls.Add(this.radActive);
            this.Controls.Add(this.btnSelectedItem);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.txtItem);
            this.Controls.Add(this.lstItemSearch);
            this.Name = "ServiceSearchView";
            this.Activated += new System.EventHandler(this.ServiceSearchView_Activated);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ItemSearchView_KeyDown);
            this.Controls.SetChildIndex(this.lstItemSearch, 0);
            this.Controls.SetChildIndex(this.txtItem, 0);
            this.Controls.SetChildIndex(this.pcSearch, 0);
            this.Controls.SetChildIndex(this.btnSelectedItem, 0);
            this.Controls.SetChildIndex(this.radActive, 0);
            this.Controls.SetChildIndex(this.radInactive, 0);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lstItemSearch;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrName;
        private System.Windows.Forms.ColumnHeader hdrCode;
        private atACCFramework.UserControls.TextBoxExt txtItem;
        private System.Windows.Forms.PictureBox pcSearch;
        private atACCFramework.UserControls.atLabel btnSelectedItem;
        private System.Windows.Forms.RadioButton radInactive;
        private System.Windows.Forms.RadioButton radActive;
        private System.Windows.Forms.ColumnHeader hdrServiceGroup;
    }
}