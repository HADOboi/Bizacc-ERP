namespace atACC.HTL.Reports
{
    partial class frmEnquiryReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEnquiryReport));
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.atPanel5 = new atACCFramework.UserControls.atPanel();
            this.rbtDeparture = new atACCFramework.UserControls.atRadioButton();
            this.rbtArrival = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.rbtEnquiry = new atACCFramework.UserControls.atRadioButton();
            this.chkAll = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRoomType = new atACCFramework.UserControls.atLabel();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblMobile = new atACCFramework.UserControls.atLabel();
            this.lblName = new System.Windows.Forms.Label();
            this.cmbRoomType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbMobile = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEnquiryType = new atACCFramework.UserControls.atLabel();
            this.cmbEnquiryType = new atACCFramework.UserControls.ComboBoxExt();
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.atPanel5.SuspendLayout();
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
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.atPanel5);
            this.pnlSearchBylist.Controls.Add(this.chkAll);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.pnlSearchBylist.Controls.Add(this.atLabel3);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // atPanel5
            // 
            resources.ApplyResources(this.atPanel5, "atPanel5");
            this.atPanel5.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel5.Controls.Add(this.rbtDeparture);
            this.atPanel5.Controls.Add(this.rbtArrival);
            this.atPanel5.Controls.Add(this.btnSeperator2);
            this.atPanel5.Controls.Add(this.rbtEnquiry);
            this.errProvider.SetError(this.atPanel5, resources.GetString("atPanel5.Error"));
            this.errProvider.SetIconAlignment(this.atPanel5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel5, ((int)(resources.GetObject("atPanel5.IconPadding"))));
            this.atPanel5.Name = "atPanel5";
            // 
            // rbtDeparture
            // 
            resources.ApplyResources(this.rbtDeparture, "rbtDeparture");
            this.errProvider.SetError(this.rbtDeparture, resources.GetString("rbtDeparture.Error"));
            this.errProvider.SetIconAlignment(this.rbtDeparture, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDeparture.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDeparture, ((int)(resources.GetObject("rbtDeparture.IconPadding"))));
            this.rbtDeparture.Name = "rbtDeparture";
            this.rbtDeparture.UseVisualStyleBackColor = true;
            // 
            // rbtArrival
            // 
            resources.ApplyResources(this.rbtArrival, "rbtArrival");
            this.errProvider.SetError(this.rbtArrival, resources.GetString("rbtArrival.Error"));
            this.errProvider.SetIconAlignment(this.rbtArrival, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtArrival.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtArrival, ((int)(resources.GetObject("rbtArrival.IconPadding"))));
            this.rbtArrival.Name = "rbtArrival";
            this.rbtArrival.UseVisualStyleBackColor = true;
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // rbtEnquiry
            // 
            resources.ApplyResources(this.rbtEnquiry, "rbtEnquiry");
            this.rbtEnquiry.Checked = true;
            this.errProvider.SetError(this.rbtEnquiry, resources.GetString("rbtEnquiry.Error"));
            this.errProvider.SetIconAlignment(this.rbtEnquiry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtEnquiry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtEnquiry, ((int)(resources.GetObject("rbtEnquiry.IconPadding"))));
            this.rbtEnquiry.Name = "rbtEnquiry";
            this.rbtEnquiry.TabStop = true;
            this.rbtEnquiry.UseVisualStyleBackColor = true;
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.errProvider.SetError(this.chkAll, resources.GetString("chkAll.Error"));
            this.errProvider.SetIconAlignment(this.chkAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkAll, ((int)(resources.GetObject("chkAll.IconPadding"))));
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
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
            this.pnlMain.Controls.Add(this.ucReportCriteria);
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
            this.grpCommon.Controls.Add(this.cmbEmployee);
            this.grpCommon.Controls.Add(this.txtName);
            this.grpCommon.Controls.Add(this.cmbAgent);
            this.grpCommon.Controls.Add(this.lblRoomType);
            this.grpCommon.Controls.Add(this.lblAgent);
            this.grpCommon.Controls.Add(this.lblEmployee);
            this.grpCommon.Controls.Add(this.lblMobile);
            this.grpCommon.Controls.Add(this.lblName);
            this.grpCommon.Controls.Add(this.cmbRoomType);
            this.grpCommon.Controls.Add(this.cmbMobile);
            this.grpCommon.Controls.Add(this.lblEnquiryType);
            this.grpCommon.Controls.Add(this.cmbEnquiryType);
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
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbEmployee, resources.GetString("cmbEmployee.Error"));
            this.cmbEmployee.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbEmployee, ((int)(resources.GetObject("cmbEmployee.IconPadding"))));
            this.cmbEmployee.Name = "cmbEmployee";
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
            this.txtName.TextChanged += new System.EventHandler(this.txtEnquiry_TextChanged);
            // 
            // cmbAgent
            // 
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAgent, resources.GetString("cmbAgent.Error"));
            this.cmbAgent.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAgent, ((int)(resources.GetObject("cmbAgent.IconPadding"))));
            this.cmbAgent.Name = "cmbAgent";
            // 
            // lblRoomType
            // 
            resources.ApplyResources(this.lblRoomType, "lblRoomType");
            this.errProvider.SetError(this.lblRoomType, resources.GetString("lblRoomType.Error"));
            this.errProvider.SetIconAlignment(this.lblRoomType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRoomType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRoomType, ((int)(resources.GetObject("lblRoomType.IconPadding"))));
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.RequiredField = false;
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.errProvider.SetError(this.lblAgent, resources.GetString("lblAgent.Error"));
            this.errProvider.SetIconAlignment(this.lblAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAgent, ((int)(resources.GetObject("lblAgent.IconPadding"))));
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.errProvider.SetError(this.lblEmployee, resources.GetString("lblEmployee.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployee, ((int)(resources.GetObject("lblEmployee.IconPadding"))));
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblMobile
            // 
            resources.ApplyResources(this.lblMobile, "lblMobile");
            this.errProvider.SetError(this.lblMobile, resources.GetString("lblMobile.Error"));
            this.errProvider.SetIconAlignment(this.lblMobile, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMobile.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMobile, ((int)(resources.GetObject("lblMobile.IconPadding"))));
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.RequiredField = false;
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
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
            // cmbMobile
            // 
            resources.ApplyResources(this.cmbMobile, "cmbMobile");
            this.cmbMobile.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMobile.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMobile.DropDownHeight = 300;
            this.cmbMobile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbMobile, resources.GetString("cmbMobile.Error"));
            this.cmbMobile.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbMobile, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMobile.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbMobile, ((int)(resources.GetObject("cmbMobile.IconPadding"))));
            this.cmbMobile.Name = "cmbMobile";
            // 
            // lblEnquiryType
            // 
            resources.ApplyResources(this.lblEnquiryType, "lblEnquiryType");
            this.errProvider.SetError(this.lblEnquiryType, resources.GetString("lblEnquiryType.Error"));
            this.errProvider.SetIconAlignment(this.lblEnquiryType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEnquiryType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEnquiryType, ((int)(resources.GetObject("lblEnquiryType.IconPadding"))));
            this.lblEnquiryType.Name = "lblEnquiryType";
            this.lblEnquiryType.RequiredField = false;
            // 
            // cmbEnquiryType
            // 
            resources.ApplyResources(this.cmbEnquiryType, "cmbEnquiryType");
            this.cmbEnquiryType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEnquiryType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEnquiryType.DropDownHeight = 300;
            this.cmbEnquiryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbEnquiryType, resources.GetString("cmbEnquiryType.Error"));
            this.cmbEnquiryType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEnquiryType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEnquiryType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbEnquiryType, ((int)(resources.GetObject("cmbEnquiryType.IconPadding"))));
            this.cmbEnquiryType.Name = "cmbEnquiryType";
            // 
            // ucReportCriteria
            // 
            resources.ApplyResources(this.ucReportCriteria, "ucReportCriteria");
            this.ucReportCriteria.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucReportCriteria, resources.GetString("ucReportCriteria.Error"));
            this.ucReportCriteria.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.errProvider.SetIconAlignment(this.ucReportCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucReportCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucReportCriteria, ((int)(resources.GetObject("ucReportCriteria.IconPadding"))));
            this.ucReportCriteria.Name = "ucReportCriteria";
            this.ucReportCriteria.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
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
            // frmEnquiryReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSearchBylist);
            this.Name = "frmEnquiryReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmEnquiryReport_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmEnquiryReport_atDesignClick);
            this.atValidate += new atACC.HTL.UI.ValidateEventHandler(this.frmEnquiryReport_atValidate);
            this.Load += new System.EventHandler(this.frmEnquiryReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.atPanel5.ResumeLayout(false);
            this.atPanel5.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atCheckBox chkAll;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblMobile;
        private atACCFramework.UserControls.ComboBoxExt cmbMobile;
        private atACCFramework.UserControls.ComboBoxExt cmbEnquiryType;
        private atACCFramework.UserControls.atLabel lblEnquiryType;
        private atACCFramework.UserControls.ComboBoxExt cmbRoomType;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblName;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblRoomType;
        private atACCFramework.UserControls.atPanel atPanel5;
        private atACCFramework.UserControls.atRadioButton rbtDeparture;
        private atACCFramework.UserControls.atRadioButton rbtArrival;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atRadioButton rbtEnquiry;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    }
}