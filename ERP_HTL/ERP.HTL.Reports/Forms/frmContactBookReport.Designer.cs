namespace atACC.HTL.Reports
{
    partial class frmContactBookReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmContactBookReport));
            this.cmbCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblRoomOrHall = new System.Windows.Forms.Label();
            this.lblBlock = new atACCFramework.UserControls.atLabel();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.txtReferenceName = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpCategory = new atACCFramework.UserControls.atGroupBox();
            this.grpName = new atACCFramework.UserControls.atGroupBox();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.rbtCategory = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtName = new atACCFramework.UserControls.atRadioButton();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCategory.SuspendLayout();
            this.grpName.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHead);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // cmbCategory
            // 
            resources.ApplyResources(this.cmbCategory, "cmbCategory");
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DropDownHeight = 300;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCategory, resources.GetString("cmbCategory.Error"));
            this.cmbCategory.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCategory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCategory, ((int)(resources.GetObject("cmbCategory.IconPadding"))));
            this.cmbCategory.Name = "cmbCategory";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRoomOrHall
            // 
            resources.ApplyResources(this.lblRoomOrHall, "lblRoomOrHall");
            this.errProvider.SetError(this.lblRoomOrHall, resources.GetString("lblRoomOrHall.Error"));
            this.errProvider.SetIconAlignment(this.lblRoomOrHall, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRoomOrHall.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRoomOrHall, ((int)(resources.GetObject("lblRoomOrHall.IconPadding"))));
            this.lblRoomOrHall.Name = "lblRoomOrHall";
            // 
            // lblBlock
            // 
            resources.ApplyResources(this.lblBlock, "lblBlock");
            this.errProvider.SetError(this.lblBlock, resources.GetString("lblBlock.Error"));
            this.errProvider.SetIconAlignment(this.lblBlock, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBlock.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBlock, ((int)(resources.GetObject("lblBlock.IconPadding"))));
            this.lblBlock.Name = "lblBlock";
            this.lblBlock.RequiredField = false;
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // txtReferenceName
            // 
            resources.ApplyResources(this.txtReferenceName, "txtReferenceName");
            this.txtReferenceName.BackColor = System.Drawing.SystemColors.Window;
            this.txtReferenceName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtReferenceName, resources.GetString("txtReferenceName.Error"));
            this.txtReferenceName.Format = null;
            this.errProvider.SetIconAlignment(this.txtReferenceName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtReferenceName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtReferenceName, ((int)(resources.GetObject("txtReferenceName.IconPadding"))));
            this.txtReferenceName.isAllowNegative = false;
            this.txtReferenceName.isAllowSpecialChar = false;
            this.txtReferenceName.isNumbersOnly = false;
            this.txtReferenceName.isNumeric = false;
            this.txtReferenceName.isTouchable = false;
            this.txtReferenceName.Name = "txtReferenceName";
            this.txtReferenceName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpCategory);
            this.pnlMain.Controls.Add(this.grpName);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCategory
            // 
            resources.ApplyResources(this.grpCategory, "grpCategory");
            this.grpCategory.BackColor = System.Drawing.Color.Transparent;
            this.grpCategory.Controls.Add(this.cmbCategory);
            this.grpCategory.Controls.Add(this.lblBlock);
            this.errProvider.SetError(this.grpCategory, resources.GetString("grpCategory.Error"));
            this.errProvider.SetIconAlignment(this.grpCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCategory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpCategory, ((int)(resources.GetObject("grpCategory.IconPadding"))));
            this.grpCategory.Name = "grpCategory";
            this.grpCategory.TabStop = false;
            // 
            // grpName
            // 
            resources.ApplyResources(this.grpName, "grpName");
            this.grpName.BackColor = System.Drawing.Color.Transparent;
            this.grpName.Controls.Add(this.txtReferenceName);
            this.grpName.Controls.Add(this.txtName);
            this.grpName.Controls.Add(this.lblRoomOrHall);
            this.grpName.Controls.Add(this.label1);
            this.errProvider.SetError(this.grpName, resources.GetString("grpName.Error"));
            this.errProvider.SetIconAlignment(this.grpName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpName, ((int)(resources.GetObject("grpName.IconPadding"))));
            this.grpName.Name = "grpName";
            this.grpName.TabStop = false;
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtCategory);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.rbtName);
            this.pnlSearchBylist.Controls.Add(this.atLabel3);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // rbtCategory
            // 
            resources.ApplyResources(this.rbtCategory, "rbtCategory");
            this.errProvider.SetError(this.rbtCategory, resources.GetString("rbtCategory.Error"));
            this.errProvider.SetIconAlignment(this.rbtCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCategory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCategory, ((int)(resources.GetObject("rbtCategory.IconPadding"))));
            this.rbtCategory.Name = "rbtCategory";
            this.rbtCategory.UseVisualStyleBackColor = true;
            this.rbtCategory.CheckedChanged += new System.EventHandler(this.rbtCategory_CheckedChanged);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtName
            // 
            resources.ApplyResources(this.rbtName, "rbtName");
            this.errProvider.SetError(this.rbtName, resources.GetString("rbtName.Error"));
            this.errProvider.SetIconAlignment(this.rbtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtName, ((int)(resources.GetObject("rbtName.IconPadding"))));
            this.rbtName.Name = "rbtName";
            this.rbtName.UseVisualStyleBackColor = true;
            this.rbtName.CheckedChanged += new System.EventHandler(this.rbtName_CheckedChanged);
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // frmContactBookReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlSearchBylist);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmContactBookReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmContactBookReport_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmContactBookReport_atDesignClick);
            this.atValidate += new atACC.HTL.UI.ValidateEventHandler(this.frmContactBookReport_atValidate);
            this.Load += new System.EventHandler(this.frmContactBookReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCategory.ResumeLayout(false);
            this.grpCategory.PerformLayout();
            this.grpName.ResumeLayout(false);
            this.grpName.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.ComboBoxExt cmbCategory;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblRoomOrHall;
        private atACCFramework.UserControls.atLabel lblBlock;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.TextBoxExt txtReferenceName;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpName;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton rbtCategory;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtName;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atGroupBox grpCategory;
    }
}