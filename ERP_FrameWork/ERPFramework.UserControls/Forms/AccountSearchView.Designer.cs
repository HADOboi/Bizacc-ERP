namespace atACCFramework.UserControls
{
    partial class AccountSearchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountSearchView));
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radInactive = new System.Windows.Forms.RadioButton();
            this.radActive = new System.Windows.Forms.RadioButton();
            this.lstAccountSearch = new atACCFramework.UserControls.atListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrLedgerCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrMobileNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrContactPerson = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVATNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtItem = new atACCFramework.UserControls.TextBoxItemSearch();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pcSearch
            // 
            this.pcSearch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pcSearch.BackgroundImage")));
            this.pcSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pcSearch.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pcSearch.Location = new System.Drawing.Point(18, 14);
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.Size = new System.Drawing.Size(16, 23);
            this.pcSearch.TabIndex = 9;
            this.pcSearch.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(821, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radInactive);
            this.groupBox1.Controls.Add(this.radActive);
            this.groupBox1.Location = new System.Drawing.Point(6, 394);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(144, 36);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            // 
            // radInactive
            // 
            this.radInactive.AutoSize = true;
            this.radInactive.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radInactive.Location = new System.Drawing.Point(68, 11);
            this.radInactive.Name = "radInactive";
            this.radInactive.Size = new System.Drawing.Size(64, 17);
            this.radInactive.TabIndex = 1;
            this.radInactive.TabStop = true;
            this.radInactive.Text = "InActive";
            this.radInactive.UseVisualStyleBackColor = true;
            this.radInactive.CheckedChanged += new System.EventHandler(this.radInactive_CheckedChanged);
            // 
            // radActive
            // 
            this.radActive.AutoSize = true;
            this.radActive.Checked = true;
            this.radActive.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radActive.Location = new System.Drawing.Point(7, 11);
            this.radActive.Name = "radActive";
            this.radActive.Size = new System.Drawing.Size(55, 17);
            this.radActive.TabIndex = 0;
            this.radActive.TabStop = true;
            this.radActive.Text = "Active";
            this.radActive.UseVisualStyleBackColor = true;
            this.radActive.CheckedChanged += new System.EventHandler(this.radActive_CheckedChanged);
            // 
            // lstAccountSearch
            // 
            this.lstAccountSearch.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstAccountSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstAccountSearch.BackColor = System.Drawing.Color.White;
            this.lstAccountSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstAccountSearch.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrid,
            this.hdrCode,
            this.hdrLedgerCode,
            this.hdrName,
            this.hdrMobileNumber,
            this.hdrContactPerson,
            this.hdrVATNo});
            this.lstAccountSearch.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lstAccountSearch.FullRowSelect = true;
            this.lstAccountSearch.GridLines = true;
            this.lstAccountSearch.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstAccountSearch.HoverSelection = true;
            this.lstAccountSearch.Location = new System.Drawing.Point(5, 43);
            this.lstAccountSearch.Name = "lstAccountSearch";
            this.lstAccountSearch.ShowItemToolTips = true;
            this.lstAccountSearch.Size = new System.Drawing.Size(839, 349);
            this.lstAccountSearch.TabIndex = 11;
            this.lstAccountSearch.UseCompatibleStateImageBehavior = false;
            this.lstAccountSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstAccountSearch_KeyDown);
            this.lstAccountSearch.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstAccountSearch_MouseDoubleClick);
            // 
            // hdrid
            // 
            this.hdrid.Text = "Id";
            // 
            // hdrCode
            // 
            this.hdrCode.Text = "Code";
            // 
            // hdrLedgerCode
            // 
            this.hdrLedgerCode.Text = "Ledger Code";
            // 
            // hdrName
            // 
            this.hdrName.Text = "Name";
            // 
            // hdrMobileNumber
            // 
            this.hdrMobileNumber.Text = "Mobile Number";
            this.hdrMobileNumber.Width = 50;
            // 
            // hdrContactPerson
            // 
            this.hdrContactPerson.Text = "Contact Person";
            // 
            // hdrVATNo
            // 
            this.hdrVATNo.Text = "VAT No";
            // 
            // txtItem
            // 
            this.txtItem.BackColor = System.Drawing.SystemColors.Window;
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtItem.Font = new System.Drawing.Font("Open Sans", 12F);
            this.txtItem.Location = new System.Drawing.Point(40, 14);
            this.txtItem.Name = "txtItem";
            this.txtItem.Size = new System.Drawing.Size(775, 22);
            this.txtItem.TabIndex = 0;
            this.txtItem.WaterMark = " Search";
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            this.txtItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItem_KeyDown);
            this.txtItem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtItem_KeyPress);
            // 
            // AccountSearchView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 434);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstAccountSearch);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.txtItem);
            this.KeyPreview = true;
            this.Name = "AccountSearchView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AccountSearchView";
            this.Activated += new System.EventHandler(this.AccountSearchView_Activated);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AccountSearchView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pcSearch;
        private TextBoxItemSearch txtItem;
        private System.Windows.Forms.Button btnClose;
        private atListView lstAccountSearch;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrCode;
        private System.Windows.Forms.ColumnHeader hdrName;
        private System.Windows.Forms.ColumnHeader hdrMobileNumber;
        private System.Windows.Forms.ColumnHeader hdrContactPerson;
        private System.Windows.Forms.ColumnHeader hdrLedgerCode;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radInactive;
        private System.Windows.Forms.RadioButton radActive;
        private System.Windows.Forms.ColumnHeader hdrVATNo;
    }
}