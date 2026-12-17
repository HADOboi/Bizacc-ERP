namespace atACC.HTL.Reports
{
    partial class frmRoomShiftReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRoomShiftReport));
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.rbtShiftDate = new atACCFramework.UserControls.atRadioButton();
            this.rbtVoucherDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtToRoom = new atACCFramework.UserControls.TextBoxExt();
            this.txtGuest = new atACCFramework.UserControls.TextBoxExt();
            this.lblFromRoom = new System.Windows.Forms.Label();
            this.lblGuest = new System.Windows.Forms.Label();
            this.txtFromRoom = new atACCFramework.UserControls.TextBoxExt();
            this.lblToRoom = new atACCFramework.UserControls.atLabel();
            this.lblHead = new atACCFramework.UserControls.atLabel();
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
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtShiftDate);
            this.pnlSearchBylist.Controls.Add(this.rbtVoucherDate);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.pnlSearchBylist.Controls.Add(this.atLabel3);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // rbtShiftDate
            // 
            resources.ApplyResources(this.rbtShiftDate, "rbtShiftDate");
            this.errProvider.SetError(this.rbtShiftDate, resources.GetString("rbtShiftDate.Error"));
            this.errProvider.SetIconAlignment(this.rbtShiftDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtShiftDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtShiftDate, ((int)(resources.GetObject("rbtShiftDate.IconPadding"))));
            this.rbtShiftDate.Name = "rbtShiftDate";
            this.rbtShiftDate.UseVisualStyleBackColor = true;
            // 
            // rbtVoucherDate
            // 
            resources.ApplyResources(this.rbtVoucherDate, "rbtVoucherDate");
            this.rbtVoucherDate.Checked = true;
            this.errProvider.SetError(this.rbtVoucherDate, resources.GetString("rbtVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.rbtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtVoucherDate, ((int)(resources.GetObject("rbtVoucherDate.IconPadding"))));
            this.rbtVoucherDate.Name = "rbtVoucherDate";
            this.rbtVoucherDate.TabStop = true;
            this.rbtVoucherDate.UseVisualStyleBackColor = true;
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
            this.pnlMain.Controls.Add(this.ucReportCriteria);
            this.pnlMain.Controls.Add(this.grpCommon);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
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
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.txtToRoom);
            this.grpCommon.Controls.Add(this.txtGuest);
            this.grpCommon.Controls.Add(this.lblFromRoom);
            this.grpCommon.Controls.Add(this.lblGuest);
            this.grpCommon.Controls.Add(this.txtFromRoom);
            this.grpCommon.Controls.Add(this.lblToRoom);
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
            // txtToRoom
            // 
            resources.ApplyResources(this.txtToRoom, "txtToRoom");
            this.txtToRoom.BackColor = System.Drawing.SystemColors.Window;
            this.txtToRoom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtToRoom, resources.GetString("txtToRoom.Error"));
            this.txtToRoom.Format = null;
            this.errProvider.SetIconAlignment(this.txtToRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtToRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtToRoom, ((int)(resources.GetObject("txtToRoom.IconPadding"))));
            this.txtToRoom.isAllowNegative = false;
            this.txtToRoom.isAllowSpecialChar = false;
            this.txtToRoom.isNumbersOnly = false;
            this.txtToRoom.isNumeric = false;
            this.txtToRoom.isTouchable = false;
            this.txtToRoom.Name = "txtToRoom";
            this.txtToRoom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblFromRoom
            // 
            resources.ApplyResources(this.lblFromRoom, "lblFromRoom");
            this.errProvider.SetError(this.lblFromRoom, resources.GetString("lblFromRoom.Error"));
            this.errProvider.SetIconAlignment(this.lblFromRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblFromRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblFromRoom, ((int)(resources.GetObject("lblFromRoom.IconPadding"))));
            this.lblFromRoom.Name = "lblFromRoom";
            // 
            // lblGuest
            // 
            resources.ApplyResources(this.lblGuest, "lblGuest");
            this.errProvider.SetError(this.lblGuest, resources.GetString("lblGuest.Error"));
            this.errProvider.SetIconAlignment(this.lblGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGuest, ((int)(resources.GetObject("lblGuest.IconPadding"))));
            this.lblGuest.Name = "lblGuest";
            // 
            // txtFromRoom
            // 
            resources.ApplyResources(this.txtFromRoom, "txtFromRoom");
            this.txtFromRoom.BackColor = System.Drawing.SystemColors.Window;
            this.txtFromRoom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtFromRoom, resources.GetString("txtFromRoom.Error"));
            this.txtFromRoom.Format = null;
            this.errProvider.SetIconAlignment(this.txtFromRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtFromRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtFromRoom, ((int)(resources.GetObject("txtFromRoom.IconPadding"))));
            this.txtFromRoom.isAllowNegative = false;
            this.txtFromRoom.isAllowSpecialChar = false;
            this.txtFromRoom.isNumbersOnly = false;
            this.txtFromRoom.isNumeric = false;
            this.txtFromRoom.isTouchable = false;
            this.txtFromRoom.Name = "txtFromRoom";
            this.txtFromRoom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblToRoom
            // 
            resources.ApplyResources(this.lblToRoom, "lblToRoom");
            this.errProvider.SetError(this.lblToRoom, resources.GetString("lblToRoom.Error"));
            this.errProvider.SetIconAlignment(this.lblToRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblToRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblToRoom, ((int)(resources.GetObject("lblToRoom.IconPadding"))));
            this.lblToRoom.Name = "lblToRoom";
            this.lblToRoom.RequiredField = false;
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
            // frmRoomShiftReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSearchBylist);
            this.Name = "frmRoomShiftReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmRoomShiftReport_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmRoomShiftReport_atDesignClick);
            this.Load += new System.EventHandler(this.frmRoomShiftReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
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

        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private System.Windows.Forms.Label lblFromRoom;
        private System.Windows.Forms.Label lblGuest;
        private atACCFramework.UserControls.TextBoxExt txtFromRoom;
        private atACCFramework.UserControls.atLabel lblToRoom;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.TextBoxExt txtGuest;
        private atACCFramework.UserControls.TextBoxExt txtToRoom;
        private atACCFramework.UserControls.atRadioButton rbtShiftDate;
        private atACCFramework.UserControls.atRadioButton rbtVoucherDate;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    }
}