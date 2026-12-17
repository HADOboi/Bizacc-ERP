namespace atACC.HTL.Reports
{
    partial class frmCheckInAdultDetailsReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckInAdultDetailsReport));
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlBack = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblVoucherNumber = new System.Windows.Forms.Label();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.txtCheckInVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtGuest = new atACCFramework.UserControls.TextBoxExt();
            this.lblSource = new atACCFramework.UserControls.atLabel();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblGuest = new atACCFramework.UserControls.atLabel();
            this.cmbSource = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbGuestType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtRoom = new atACCFramework.UserControls.TextBoxExt();
            this.lblRoomType = new atACCFramework.UserControls.atLabel();
            this.lblGuestType = new atACCFramework.UserControls.atLabel();
            this.cmbRoomType = new atACCFramework.UserControls.ComboBoxExt();
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy2 = new atACCFramework.UserControls.atPanel();
            this.rbtAllRooms = new atACCFramework.UserControls.atRadioButton();
            this.rbtRoom = new atACCFramework.UserControls.atRadioButton();
            this.rbtHall = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlSearchByCommon = new atACCFramework.UserControls.atPanel();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.rbtAllCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtGroupCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.rbtCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlBack.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlSearchBy2.SuspendLayout();
            this.pnlSearchByCommon.SuspendLayout();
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
            // pnlBack
            // 
            resources.ApplyResources(this.pnlBack, "pnlBack");
            this.pnlBack.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBack.Controls.Add(this.grpCommon);
            this.pnlBack.Controls.Add(this.ucReportCriteria);
            this.errProvider.SetError(this.pnlBack, resources.GetString("pnlBack.Error"));
            this.errProvider.SetIconAlignment(this.pnlBack, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBack.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBack, ((int)(resources.GetObject("pnlBack.IconPadding"))));
            this.pnlBack.Name = "pnlBack";
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblVoucherNumber);
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.txtCheckInVoucherNumber);
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.txtGuest);
            this.grpCommon.Controls.Add(this.lblSource);
            this.grpCommon.Controls.Add(this.lblRoom);
            this.grpCommon.Controls.Add(this.lblGuest);
            this.grpCommon.Controls.Add(this.cmbSource);
            this.grpCommon.Controls.Add(this.cmbGuestType);
            this.grpCommon.Controls.Add(this.txtRoom);
            this.grpCommon.Controls.Add(this.lblRoomType);
            this.grpCommon.Controls.Add(this.lblGuestType);
            this.grpCommon.Controls.Add(this.cmbRoomType);
            this.errProvider.SetError(this.grpCommon, resources.GetString("grpCommon.Error"));
            this.errProvider.SetIconAlignment(this.grpCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpCommon, ((int)(resources.GetObject("grpCommon.IconPadding"))));
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.errProvider.SetError(this.lblVoucherNumber, resources.GetString("lblVoucherNumber.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNumber, ((int)(resources.GetObject("lblVoucherNumber.IconPadding"))));
            this.lblVoucherNumber.Name = "lblVoucherNumber";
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
            // txtCheckInVoucherNumber
            // 
            resources.ApplyResources(this.txtCheckInVoucherNumber, "txtCheckInVoucherNumber");
            this.txtCheckInVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtCheckInVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCheckInVoucherNumber, resources.GetString("txtCheckInVoucherNumber.Error"));
            this.txtCheckInVoucherNumber.Format = null;
            this.errProvider.SetIconAlignment(this.txtCheckInVoucherNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCheckInVoucherNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCheckInVoucherNumber, ((int)(resources.GetObject("txtCheckInVoucherNumber.IconPadding"))));
            this.txtCheckInVoucherNumber.isAllowNegative = false;
            this.txtCheckInVoucherNumber.isAllowSpecialChar = false;
            this.txtCheckInVoucherNumber.isNumbersOnly = false;
            this.txtCheckInVoucherNumber.isNumeric = false;
            this.txtCheckInVoucherNumber.isTouchable = false;
            this.txtCheckInVoucherNumber.Name = "txtCheckInVoucherNumber";
            this.txtCheckInVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // txtGuest
            // 
            resources.ApplyResources(this.txtGuest, "txtGuest");
            this.txtGuest.BackColor = System.Drawing.SystemColors.Window;
            this.txtGuest.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtGuest, resources.GetString("txtGuest.Error"));
            this.txtGuest.Format = null;
            this.errProvider.SetIconAlignment(this.txtGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtGuest, ((int)(resources.GetObject("txtGuest.IconPadding"))));
            this.txtGuest.isAllowNegative = false;
            this.txtGuest.isAllowSpecialChar = false;
            this.txtGuest.isNumbersOnly = false;
            this.txtGuest.isNumeric = false;
            this.txtGuest.isTouchable = false;
            this.txtGuest.Name = "txtGuest";
            this.txtGuest.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtGuest.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGuest_KeyPress);
            // 
            // lblSource
            // 
            resources.ApplyResources(this.lblSource, "lblSource");
            this.errProvider.SetError(this.lblSource, resources.GetString("lblSource.Error"));
            this.errProvider.SetIconAlignment(this.lblSource, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSource.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSource, ((int)(resources.GetObject("lblSource.IconPadding"))));
            this.lblSource.Name = "lblSource";
            this.lblSource.RequiredField = false;
            // 
            // lblRoom
            // 
            resources.ApplyResources(this.lblRoom, "lblRoom");
            this.errProvider.SetError(this.lblRoom, resources.GetString("lblRoom.Error"));
            this.errProvider.SetIconAlignment(this.lblRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRoom, ((int)(resources.GetObject("lblRoom.IconPadding"))));
            this.lblRoom.Name = "lblRoom";
            // 
            // lblGuest
            // 
            resources.ApplyResources(this.lblGuest, "lblGuest");
            this.errProvider.SetError(this.lblGuest, resources.GetString("lblGuest.Error"));
            this.errProvider.SetIconAlignment(this.lblGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGuest, ((int)(resources.GetObject("lblGuest.IconPadding"))));
            this.lblGuest.Name = "lblGuest";
            this.lblGuest.RequiredField = false;
            // 
            // cmbSource
            // 
            resources.ApplyResources(this.cmbSource, "cmbSource");
            this.cmbSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSource.DropDownHeight = 300;
            this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSource, resources.GetString("cmbSource.Error"));
            this.cmbSource.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSource, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSource.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSource, ((int)(resources.GetObject("cmbSource.IconPadding"))));
            this.cmbSource.Name = "cmbSource";
            // 
            // cmbGuestType
            // 
            resources.ApplyResources(this.cmbGuestType, "cmbGuestType");
            this.cmbGuestType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGuestType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGuestType.DropDownHeight = 300;
            this.cmbGuestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbGuestType, resources.GetString("cmbGuestType.Error"));
            this.cmbGuestType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbGuestType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbGuestType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbGuestType, ((int)(resources.GetObject("cmbGuestType.IconPadding"))));
            this.cmbGuestType.Name = "cmbGuestType";
            // 
            // txtRoom
            // 
            resources.ApplyResources(this.txtRoom, "txtRoom");
            this.txtRoom.BackColor = System.Drawing.SystemColors.Window;
            this.txtRoom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRoom, resources.GetString("txtRoom.Error"));
            this.txtRoom.Format = null;
            this.errProvider.SetIconAlignment(this.txtRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRoom, ((int)(resources.GetObject("txtRoom.IconPadding"))));
            this.txtRoom.isAllowNegative = false;
            this.txtRoom.isAllowSpecialChar = false;
            this.txtRoom.isNumbersOnly = false;
            this.txtRoom.isNumeric = false;
            this.txtRoom.isTouchable = false;
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRoom.TextChanged += new System.EventHandler(this.txtRoom_TextChanged);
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
            // lblGuestType
            // 
            resources.ApplyResources(this.lblGuestType, "lblGuestType");
            this.errProvider.SetError(this.lblGuestType, resources.GetString("lblGuestType.Error"));
            this.errProvider.SetIconAlignment(this.lblGuestType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGuestType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGuestType, ((int)(resources.GetObject("lblGuestType.IconPadding"))));
            this.lblGuestType.Name = "lblGuestType";
            this.lblGuestType.RequiredField = false;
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
            // ucReportCriteria
            // 
            resources.ApplyResources(this.ucReportCriteria, "ucReportCriteria");
            this.ucReportCriteria.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucReportCriteria, resources.GetString("ucReportCriteria.Error"));
            this.ucReportCriteria.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.errProvider.SetIconAlignment(this.ucReportCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucReportCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucReportCriteria, ((int)(resources.GetObject("ucReportCriteria.IconPadding"))));
            this.ucReportCriteria.Name = "ucReportCriteria";
            this.ucReportCriteria.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.pnlSearchBy2);
            this.pnlSearchBylist.Controls.Add(this.pnlSearchByCommon);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // pnlSearchBy2
            // 
            resources.ApplyResources(this.pnlSearchBy2, "pnlSearchBy2");
            this.pnlSearchBy2.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy2.Controls.Add(this.rbtAllRooms);
            this.pnlSearchBy2.Controls.Add(this.rbtRoom);
            this.pnlSearchBy2.Controls.Add(this.rbtHall);
            this.pnlSearchBy2.Controls.Add(this.button1);
            this.errProvider.SetError(this.pnlSearchBy2, resources.GetString("pnlSearchBy2.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy2, ((int)(resources.GetObject("pnlSearchBy2.IconPadding"))));
            this.pnlSearchBy2.Name = "pnlSearchBy2";
            // 
            // rbtAllRooms
            // 
            resources.ApplyResources(this.rbtAllRooms, "rbtAllRooms");
            this.rbtAllRooms.Checked = true;
            this.errProvider.SetError(this.rbtAllRooms, resources.GetString("rbtAllRooms.Error"));
            this.errProvider.SetIconAlignment(this.rbtAllRooms, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAllRooms.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAllRooms, ((int)(resources.GetObject("rbtAllRooms.IconPadding"))));
            this.rbtAllRooms.Name = "rbtAllRooms";
            this.rbtAllRooms.TabStop = true;
            this.rbtAllRooms.UseVisualStyleBackColor = true;
            // 
            // rbtRoom
            // 
            resources.ApplyResources(this.rbtRoom, "rbtRoom");
            this.errProvider.SetError(this.rbtRoom, resources.GetString("rbtRoom.Error"));
            this.errProvider.SetIconAlignment(this.rbtRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtRoom, ((int)(resources.GetObject("rbtRoom.IconPadding"))));
            this.rbtRoom.Name = "rbtRoom";
            this.rbtRoom.UseVisualStyleBackColor = true;
            // 
            // rbtHall
            // 
            resources.ApplyResources(this.rbtHall, "rbtHall");
            this.errProvider.SetError(this.rbtHall, resources.GetString("rbtHall.Error"));
            this.errProvider.SetIconAlignment(this.rbtHall, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtHall.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtHall, ((int)(resources.GetObject("rbtHall.IconPadding"))));
            this.rbtHall.Name = "rbtHall";
            this.rbtHall.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // pnlSearchByCommon
            // 
            resources.ApplyResources(this.pnlSearchByCommon, "pnlSearchByCommon");
            this.pnlSearchByCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator3);
            this.pnlSearchByCommon.Controls.Add(this.rbtAllCheckIn);
            this.pnlSearchByCommon.Controls.Add(this.lblSearchBy);
            this.pnlSearchByCommon.Controls.Add(this.rbtGroupCheckIn);
            this.pnlSearchByCommon.Controls.Add(this.rbtCheckIn);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchByCommon, resources.GetString("pnlSearchByCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchByCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchByCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchByCommon, ((int)(resources.GetObject("pnlSearchByCommon.IconPadding"))));
            this.pnlSearchByCommon.Name = "pnlSearchByCommon";
            // 
            // btnSeperator3
            // 
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator3, resources.GetString("btnSeperator3.Error"));
            this.btnSeperator3.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator3, ((int)(resources.GetObject("btnSeperator3.IconPadding"))));
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // rbtAllCheckIn
            // 
            resources.ApplyResources(this.rbtAllCheckIn, "rbtAllCheckIn");
            this.rbtAllCheckIn.Checked = true;
            this.errProvider.SetError(this.rbtAllCheckIn, resources.GetString("rbtAllCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtAllCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAllCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAllCheckIn, ((int)(resources.GetObject("rbtAllCheckIn.IconPadding"))));
            this.rbtAllCheckIn.Name = "rbtAllCheckIn";
            this.rbtAllCheckIn.TabStop = true;
            this.rbtAllCheckIn.UseVisualStyleBackColor = true;
            this.rbtAllCheckIn.CheckedChanged += new System.EventHandler(this.rbtAllCheckIn_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtGroupCheckIn
            // 
            resources.ApplyResources(this.rbtGroupCheckIn, "rbtGroupCheckIn");
            this.errProvider.SetError(this.rbtGroupCheckIn, resources.GetString("rbtGroupCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupCheckIn, ((int)(resources.GetObject("rbtGroupCheckIn.IconPadding"))));
            this.rbtGroupCheckIn.Name = "rbtGroupCheckIn";
            this.rbtGroupCheckIn.UseVisualStyleBackColor = true;
            this.rbtGroupCheckIn.CheckedChanged += new System.EventHandler(this.rbtGroupCheckIn_CheckedChanged);
            // 
            // rbtCheckIn
            // 
            resources.ApplyResources(this.rbtCheckIn, "rbtCheckIn");
            this.errProvider.SetError(this.rbtCheckIn, resources.GetString("rbtCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCheckIn, ((int)(resources.GetObject("rbtCheckIn.IconPadding"))));
            this.rbtCheckIn.Name = "rbtCheckIn";
            this.rbtCheckIn.UseVisualStyleBackColor = true;
            this.rbtCheckIn.CheckedChanged += new System.EventHandler(this.rbtCheckIn_CheckedChanged);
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
            // frmCheckInAdultDetailsReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlBack);
            this.Controls.Add(this.pnlSearchBylist);
            this.Name = "frmCheckInAdultDetailsReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmCheckInAdultDetailsReport_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmCheckInAdultDetailsReport_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckInAdultDetailsReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckInAdultDetailsReport_Load);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            this.Controls.SetChildIndex(this.pnlBack, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlBack.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBy2.ResumeLayout(false);
            this.pnlSearchBy2.PerformLayout();
            this.pnlSearchByCommon.ResumeLayout(false);
            this.pnlSearchByCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atPanel pnlBack;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.TextBoxExt txtGuest;
        private atACCFramework.UserControls.atLabel lblSource;
        private System.Windows.Forms.Label lblRoom;
        private atACCFramework.UserControls.atLabel lblGuest;
        private atACCFramework.UserControls.ComboBoxExt cmbSource;
        private atACCFramework.UserControls.ComboBoxExt cmbGuestType;
        private atACCFramework.UserControls.TextBoxExt txtRoom;
        private atACCFramework.UserControls.atLabel lblRoomType;
        private atACCFramework.UserControls.atLabel lblGuestType;
        private atACCFramework.UserControls.ComboBoxExt cmbRoomType;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Label lblVoucherNumber;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.TextBoxExt txtCheckInVoucherNumber;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atPanel pnlSearchBy2;
        private atACCFramework.UserControls.atRadioButton rbtAllRooms;
        private atACCFramework.UserControls.atRadioButton rbtRoom;
        private atACCFramework.UserControls.atRadioButton rbtHall;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atPanel pnlSearchByCommon;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atRadioButton rbtAllCheckIn;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtGroupCheckIn;
        private atACCFramework.UserControls.atRadioButton rbtCheckIn;
        private System.Windows.Forms.Button btnSeperator4;
    }
}