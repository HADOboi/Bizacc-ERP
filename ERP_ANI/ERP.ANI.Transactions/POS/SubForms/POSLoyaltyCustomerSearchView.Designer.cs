namespace atACC.ANI.Transactions.POS.SubForms
{
    partial class POSLoyaltyCustomerSearchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POSLoyaltyCustomerSearchView));
            this.numkeypad = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.txtItem = new atACCFramework.UserControls.TextBoxExt();
            this.lstItemSearch = new atACCFramework.UserControls.atListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrMobileNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrCardNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrCardID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnClear = new atACCFramework.UserControls.atPOSButton();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.pcSearch = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // numkeypad
            // 
            this.numkeypad.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numkeypad, "numkeypad");
            this.numkeypad.Name = "numkeypad";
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            this.hdrName,
            this.hdrMobileNumber,
            this.hdrAddress,
            this.hdrCardNo,
            this.hdrCardID});
            resources.ApplyResources(this.lstItemSearch, "lstItemSearch");
            this.lstItemSearch.FullRowSelect = true;
            this.lstItemSearch.GridLines = true;
            this.lstItemSearch.HideSelection = false;
            this.lstItemSearch.Name = "lstItemSearch";
            this.lstItemSearch.ShowItemToolTips = true;
            this.lstItemSearch.UseCompatibleStateImageBehavior = false;
            this.lstItemSearch.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstItemSearch_MouseDoubleClick);
            // 
            // hdrid
            // 
            resources.ApplyResources(this.hdrid, "hdrid");
            // 
            // hdrName
            // 
            resources.ApplyResources(this.hdrName, "hdrName");
            // 
            // hdrMobileNumber
            // 
            resources.ApplyResources(this.hdrMobileNumber, "hdrMobileNumber");
            // 
            // hdrAddress
            // 
            resources.ApplyResources(this.hdrAddress, "hdrAddress");
            // 
            // hdrCardNo
            // 
            resources.ApplyResources(this.hdrCardNo, "hdrCardNo");
            // 
            // hdrCardID
            // 
            resources.ApplyResources(this.hdrCardID, "hdrCardID");
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gainsboro;
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.DimGray;
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnNew.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DimGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
            // 
            // POSLoyaltyCustomerSearchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.numkeypad);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.txtItem);
            this.Controls.Add(this.lstItemSearch);
            this.Name = "POSLoyaltyCustomerSearchView";
            this.Activated += new System.EventHandler(this.POSLoyaltyCustomerSearchView_Activated);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.POSLoyaltyCustomerSearchView_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.POSLoyaltyCustomerSearchView_KeyPress);
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.NumKeyBoardPOS numkeypad;
        private System.Windows.Forms.PictureBox pcSearch;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.TextBoxExt txtItem;
        private atACCFramework.UserControls.atListView lstItemSearch;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrName;
        private System.Windows.Forms.ColumnHeader hdrMobileNumber;
        private System.Windows.Forms.ColumnHeader hdrAddress;
        private System.Windows.Forms.ColumnHeader hdrCardNo;
        private System.Windows.Forms.ColumnHeader hdrCardID;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atPOSButton btnClear;
        private System.Windows.Forms.Button btnNew;
    }
}