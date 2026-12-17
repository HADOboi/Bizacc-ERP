namespace atACC.HTL.Reports
{
    partial class frmHallListReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHallListReport));
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.radHallType = new atACCFramework.UserControls.atRadioButton();
            this.radFloor = new atACCFramework.UserControls.atRadioButton();
            this.radBlock = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.radHall = new atACCFramework.UserControls.atRadioButton();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBlock = new atACCFramework.UserControls.ComboBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblBlock = new atACCFramework.UserControls.atLabel();
            this.lblFloor = new atACCFramework.UserControls.atLabel();
            this.lblDepartmentCode = new System.Windows.Forms.Label();
            this.cmbFloor = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbRoomType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHall = new System.Windows.Forms.Label();
            this.lblHallType = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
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
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.radHallType);
            this.pnlSearchBylist.Controls.Add(this.radFloor);
            this.pnlSearchBylist.Controls.Add(this.radBlock);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.radHall);
            this.pnlSearchBylist.Controls.Add(this.atLabel3);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // radHallType
            // 
            resources.ApplyResources(this.radHallType, "radHallType");
            this.errProvider.SetError(this.radHallType, resources.GetString("radHallType.Error"));
            this.errProvider.SetIconAlignment(this.radHallType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radHallType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radHallType, ((int)(resources.GetObject("radHallType.IconPadding"))));
            this.radHallType.Name = "radHallType";
            this.radHallType.UseVisualStyleBackColor = true;
            this.radHallType.CheckedChanged += new System.EventHandler(this.radHallType_CheckedChanged);
            // 
            // radFloor
            // 
            resources.ApplyResources(this.radFloor, "radFloor");
            this.errProvider.SetError(this.radFloor, resources.GetString("radFloor.Error"));
            this.errProvider.SetIconAlignment(this.radFloor, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radFloor.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radFloor, ((int)(resources.GetObject("radFloor.IconPadding"))));
            this.radFloor.Name = "radFloor";
            this.radFloor.UseVisualStyleBackColor = true;
            this.radFloor.CheckedChanged += new System.EventHandler(this.radFloor_CheckedChanged);
            // 
            // radBlock
            // 
            resources.ApplyResources(this.radBlock, "radBlock");
            this.errProvider.SetError(this.radBlock, resources.GetString("radBlock.Error"));
            this.errProvider.SetIconAlignment(this.radBlock, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radBlock.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radBlock, ((int)(resources.GetObject("radBlock.IconPadding"))));
            this.radBlock.Name = "radBlock";
            this.radBlock.UseVisualStyleBackColor = true;
            this.radBlock.CheckedChanged += new System.EventHandler(this.radBlock_CheckedChanged);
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
            // radHall
            // 
            resources.ApplyResources(this.radHall, "radHall");
            this.errProvider.SetError(this.radHall, resources.GetString("radHall.Error"));
            this.errProvider.SetIconAlignment(this.radHall, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radHall.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radHall, ((int)(resources.GetObject("radHall.IconPadding"))));
            this.radHall.Name = "radHall";
            this.radHall.UseVisualStyleBackColor = true;
            this.radHall.CheckedChanged += new System.EventHandler(this.radHall_CheckedChanged);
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpCommon);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.cmbBlock);
            this.grpCommon.Controls.Add(this.txtCode);
            this.grpCommon.Controls.Add(this.txtName);
            this.grpCommon.Controls.Add(this.lblBlock);
            this.grpCommon.Controls.Add(this.lblFloor);
            this.grpCommon.Controls.Add(this.lblDepartmentCode);
            this.grpCommon.Controls.Add(this.cmbFloor);
            this.grpCommon.Controls.Add(this.cmbRoomType);
            this.grpCommon.Controls.Add(this.lblHall);
            this.grpCommon.Controls.Add(this.lblHallType);
            this.errProvider.SetError(this.grpCommon, resources.GetString("grpCommon.Error"));
            this.errProvider.SetIconAlignment(this.grpCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpCommon, ((int)(resources.GetObject("grpCommon.IconPadding"))));
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // cmbBlock
            // 
            resources.ApplyResources(this.cmbBlock, "cmbBlock");
            this.cmbBlock.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBlock.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBlock.DropDownHeight = 300;
            this.cmbBlock.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBlock, resources.GetString("cmbBlock.Error"));
            this.cmbBlock.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBlock, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBlock.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBlock, ((int)(resources.GetObject("cmbBlock.IconPadding"))));
            this.cmbBlock.Name = "cmbBlock";
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCode, resources.GetString("txtCode.Error"));
            this.txtCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCode, ((int)(resources.GetObject("txtCode.IconPadding"))));
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumbersOnly = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCode.TextChanged += new System.EventHandler(this.txtCode_TextChanged);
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
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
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
            // lblFloor
            // 
            resources.ApplyResources(this.lblFloor, "lblFloor");
            this.errProvider.SetError(this.lblFloor, resources.GetString("lblFloor.Error"));
            this.errProvider.SetIconAlignment(this.lblFloor, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblFloor.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblFloor, ((int)(resources.GetObject("lblFloor.IconPadding"))));
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.RequiredField = false;
            // 
            // lblDepartmentCode
            // 
            resources.ApplyResources(this.lblDepartmentCode, "lblDepartmentCode");
            this.errProvider.SetError(this.lblDepartmentCode, resources.GetString("lblDepartmentCode.Error"));
            this.errProvider.SetIconAlignment(this.lblDepartmentCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepartmentCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDepartmentCode, ((int)(resources.GetObject("lblDepartmentCode.IconPadding"))));
            this.lblDepartmentCode.Name = "lblDepartmentCode";
            // 
            // cmbFloor
            // 
            resources.ApplyResources(this.cmbFloor, "cmbFloor");
            this.cmbFloor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFloor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFloor.DropDownHeight = 300;
            this.cmbFloor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbFloor, resources.GetString("cmbFloor.Error"));
            this.cmbFloor.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbFloor, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbFloor.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbFloor, ((int)(resources.GetObject("cmbFloor.IconPadding"))));
            this.cmbFloor.Name = "cmbFloor";
            // 
            // cmbRoomType
            // 
            resources.ApplyResources(this.cmbRoomType, "cmbRoomType");
            this.cmbRoomType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoomType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoomType.DropDownHeight = 300;
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRoomType, resources.GetString("cmbRoomType.Error"));
            this.cmbRoomType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRoomType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRoomType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRoomType, ((int)(resources.GetObject("cmbRoomType.IconPadding"))));
            this.cmbRoomType.Name = "cmbRoomType";
            // 
            // lblHall
            // 
            resources.ApplyResources(this.lblHall, "lblHall");
            this.errProvider.SetError(this.lblHall, resources.GetString("lblHall.Error"));
            this.errProvider.SetIconAlignment(this.lblHall, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHall.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHall, ((int)(resources.GetObject("lblHall.IconPadding"))));
            this.lblHall.Name = "lblHall";
            // 
            // lblHallType
            // 
            resources.ApplyResources(this.lblHallType, "lblHallType");
            this.errProvider.SetError(this.lblHallType, resources.GetString("lblHallType.Error"));
            this.errProvider.SetIconAlignment(this.lblHallType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHallType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHallType, ((int)(resources.GetObject("lblHallType.IconPadding"))));
            this.lblHallType.Name = "lblHallType";
            this.lblHallType.RequiredField = false;
            // 
            // frmHallListReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlSearchBylist);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmHallListReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmCheckListHall_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmCheckListHall_atDesignClick);
            this.atValidate += new atACC.HTL.UI.ValidateEventHandler(this.frmCheckListHall_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListHall_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListHall_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton radHallType;
        private atACCFramework.UserControls.atRadioButton radFloor;
        private atACCFramework.UserControls.atRadioButton radBlock;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton radHall;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbBlock;
        private atACCFramework.UserControls.atLabel lblBlock;
        private atACCFramework.UserControls.ComboBoxExt cmbRoomType;
        private atACCFramework.UserControls.atLabel lblHallType;
        private atACCFramework.UserControls.ComboBoxExt cmbFloor;
        private atACCFramework.UserControls.atLabel lblFloor;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblDepartmentCode;
        private System.Windows.Forms.Label lblHall;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    }
}