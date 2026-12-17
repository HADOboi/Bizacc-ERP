namespace atACC.Common.SubForms
{
    partial class SearchSerialNumberView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchSerialNumberView));
            this.btnClose = new System.Windows.Forms.Button();
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.txtItem = new atACCFramework.UserControls.TextBoxItemSearch();
            this.lstItemSearch = new System.Windows.Forms.ListView();
            this.hdrSerialNumber1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrSerialNumber2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrProductID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrProductName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
            // 
            // txtItem
            // 
            resources.ApplyResources(this.txtItem, "txtItem");
            this.txtItem.BackColor = System.Drawing.SystemColors.Window;
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtItem.Name = "txtItem";
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            this.txtItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItem_KeyDown);
            // 
            // lstItemSearch
            // 
            resources.ApplyResources(this.lstItemSearch, "lstItemSearch");
            this.lstItemSearch.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstItemSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstItemSearch.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrSerialNumber1,
            this.hdrSerialNumber2,
            this.hdrProductID,
            this.hdrProductName});
            this.lstItemSearch.FullRowSelect = true;
            this.lstItemSearch.GridLines = true;
            this.lstItemSearch.HideSelection = false;
            this.lstItemSearch.Name = "lstItemSearch";
            this.lstItemSearch.ShowItemToolTips = true;
            this.lstItemSearch.UseCompatibleStateImageBehavior = false;
            this.lstItemSearch.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstItemSearch_MouseDoubleClick);
            // 
            // hdrSerialNumber1
            // 
            resources.ApplyResources(this.hdrSerialNumber1, "hdrSerialNumber1");
            // 
            // hdrSerialNumber2
            // 
            resources.ApplyResources(this.hdrSerialNumber2, "hdrSerialNumber2");
            // 
            // hdrProductID
            // 
            resources.ApplyResources(this.hdrProductID, "hdrProductID");
            // 
            // hdrProductName
            // 
            resources.ApplyResources(this.hdrProductName, "hdrProductName");
            // 
            // SearchSerialNumberView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lstItemSearch);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.txtItem);
            this.Controls.Add(this.btnClose);
            this.KeyPreview = true;
            this.Name = "SearchSerialNumberView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchSerialNumberView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pcSearch;
        private atACCFramework.UserControls.TextBoxItemSearch txtItem;
        private System.Windows.Forms.ListView lstItemSearch;
        private System.Windows.Forms.ColumnHeader hdrSerialNumber1;
        private System.Windows.Forms.ColumnHeader hdrSerialNumber2;
        private System.Windows.Forms.ColumnHeader hdrProductID;
        private System.Windows.Forms.ColumnHeader hdrProductName;
    }
}