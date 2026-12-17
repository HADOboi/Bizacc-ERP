namespace RMS.Reports
{
    partial class SalesReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesReportView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.lblcomplimentary = new System.Windows.Forms.Label();
            this.chkcomplimentary = new RMS.Controls.CheckBoxTouch();
            this.label1 = new System.Windows.Forms.Label();
            this.chktime = new RMS.Controls.CheckBoxTouch();
            this.btnClearDepot = new System.Windows.Forms.Button();
            this.txtDepot = new RMS.Controls.TextBoxEx();
            this.btnFindDepot = new System.Windows.Forms.Button();
            this.lblDepot = new System.Windows.Forms.Label();
            this.btnClearServiceProvider = new System.Windows.Forms.Button();
            this.btnFindServiceProvider = new System.Windows.Forms.Button();
            this.btnClearFloor = new System.Windows.Forms.Button();
            this.btnFindFloor = new System.Windows.Forms.Button();
            this.btnClearDeliveryMan = new System.Windows.Forms.Button();
            this.btnFindDeliveryMan = new System.Windows.Forms.Button();
            this.lblServiceProvider = new System.Windows.Forms.Label();
            this.lblFloor = new System.Windows.Forms.Label();
            this.lblDeliveryMan = new System.Windows.Forms.Label();
            this.txtServiceProvider = new RMS.Controls.TextBoxEx();
            this.txtFloor = new RMS.Controls.TextBoxEx();
            this.txtDeliveryMan = new RMS.Controls.TextBoxEx();
            this.txtwaiter = new RMS.Controls.TextBoxEx();
            this.lblBilled = new System.Windows.Forms.Label();
            this.btnFindWaiter = new System.Windows.Forms.Button();
            this.chkbilled = new RMS.Controls.CheckBoxTouch();
            this.grpSummaryDetail = new System.Windows.Forms.GroupBox();
            this.lblHourly = new System.Windows.Forms.Label();
            this.rbtHourly = new RMS.Controls.RadioButtonTouch();
            this.lblConsolidated = new System.Windows.Forms.Label();
            this.rbtConsolidated = new RMS.Controls.RadioButtonTouch();
            this.lblDeatail = new System.Windows.Forms.Label();
            this.radDetail = new RMS.Controls.RadioButtonTouch();
            this.lblSummary = new System.Windows.Forms.Label();
            this.radSummary = new RMS.Controls.RadioButtonTouch();
            this.btnclearwaiter = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.dtfrom = new System.Windows.Forms.DateTimePicker();
            this.txtkottype = new RMS.Controls.TextBoxEx();
            this.btnKottype = new System.Windows.Forms.Button();
            this.dtto = new System.Windows.Forms.DateTimePicker();
            this.btnclearbranch = new System.Windows.Forms.Button();
            this.txtbranch = new RMS.Controls.TextBoxEx();
            this.btnbranchsearch = new System.Windows.Forms.Button();
            this.lblWaiter = new System.Windows.Forms.Label();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblKOTType = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.grpSummaryDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Name = "pnlheader";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.Name = "lbluser";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnPreview);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnPreview
            // 
            resources.ApplyResources(this.btnPreview, "btnPreview");
            this.btnPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPreview.FlatAppearance.BorderSize = 0;
            this.btnPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BackColor = System.Drawing.Color.White;
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.lblcomplimentary);
            this.skyPanel1.Controls.Add(this.chkcomplimentary);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.chktime);
            this.skyPanel1.Controls.Add(this.btnClearDepot);
            this.skyPanel1.Controls.Add(this.txtDepot);
            this.skyPanel1.Controls.Add(this.btnFindDepot);
            this.skyPanel1.Controls.Add(this.lblDepot);
            this.skyPanel1.Controls.Add(this.btnClearServiceProvider);
            this.skyPanel1.Controls.Add(this.btnFindServiceProvider);
            this.skyPanel1.Controls.Add(this.btnClearFloor);
            this.skyPanel1.Controls.Add(this.btnFindFloor);
            this.skyPanel1.Controls.Add(this.btnClearDeliveryMan);
            this.skyPanel1.Controls.Add(this.btnFindDeliveryMan);
            this.skyPanel1.Controls.Add(this.lblServiceProvider);
            this.skyPanel1.Controls.Add(this.lblFloor);
            this.skyPanel1.Controls.Add(this.lblDeliveryMan);
            this.skyPanel1.Controls.Add(this.txtServiceProvider);
            this.skyPanel1.Controls.Add(this.txtFloor);
            this.skyPanel1.Controls.Add(this.txtDeliveryMan);
            this.skyPanel1.Controls.Add(this.txtwaiter);
            this.skyPanel1.Controls.Add(this.lblBilled);
            this.skyPanel1.Controls.Add(this.btnFindWaiter);
            this.skyPanel1.Controls.Add(this.chkbilled);
            this.skyPanel1.Controls.Add(this.grpSummaryDetail);
            this.skyPanel1.Controls.Add(this.btnclearwaiter);
            this.skyPanel1.Controls.Add(this.button1);
            this.skyPanel1.Controls.Add(this.dtfrom);
            this.skyPanel1.Controls.Add(this.txtkottype);
            this.skyPanel1.Controls.Add(this.btnKottype);
            this.skyPanel1.Controls.Add(this.dtto);
            this.skyPanel1.Controls.Add(this.btnclearbranch);
            this.skyPanel1.Controls.Add(this.txtbranch);
            this.skyPanel1.Controls.Add(this.btnbranchsearch);
            this.skyPanel1.Controls.Add(this.lblWaiter);
            this.skyPanel1.Controls.Add(this.lblFromDate);
            this.skyPanel1.Controls.Add(this.lblKOTType);
            this.skyPanel1.Controls.Add(this.lblToDate);
            this.skyPanel1.Controls.Add(this.lblBranch);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // lblcomplimentary
            // 
            resources.ApplyResources(this.lblcomplimentary, "lblcomplimentary");
            this.lblcomplimentary.ForeColor = System.Drawing.Color.Black;
            this.lblcomplimentary.Name = "lblcomplimentary";
            // 
            // chkcomplimentary
            // 
            resources.ApplyResources(this.chkcomplimentary, "chkcomplimentary");
            this.chkcomplimentary.Name = "chkcomplimentary";
            this.chkcomplimentary.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // chktime
            // 
            resources.ApplyResources(this.chktime, "chktime");
            this.chktime.Name = "chktime";
            this.chktime.UseVisualStyleBackColor = true;
            this.chktime.CheckedChanged += new System.EventHandler(this.checkBoxTouch1_CheckedChanged);
            // 
            // btnClearDepot
            // 
            resources.ApplyResources(this.btnClearDepot, "btnClearDepot");
            this.btnClearDepot.BackColor = System.Drawing.Color.Transparent;
            this.btnClearDepot.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearDepot.FlatAppearance.BorderSize = 0;
            this.btnClearDepot.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearDepot.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearDepot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearDepot.Name = "btnClearDepot";
            this.btnClearDepot.TabStop = false;
            this.btnClearDepot.UseVisualStyleBackColor = false;
            this.btnClearDepot.Click += new System.EventHandler(this.btnClearDepot_Click);
            // 
            // txtDepot
            // 
            resources.ApplyResources(this.txtDepot, "txtDepot");
            this.txtDepot.Format = null;
            this.txtDepot.isAllowNegative = false;
            this.txtDepot.isNumeric = false;
            this.txtDepot.Name = "txtDepot";
            this.txtDepot.ReadOnly = true;
            this.txtDepot.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnFindDepot
            // 
            resources.ApplyResources(this.btnFindDepot, "btnFindDepot");
            this.btnFindDepot.BackColor = System.Drawing.Color.Transparent;
            this.btnFindDepot.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindDepot.FlatAppearance.BorderSize = 0;
            this.btnFindDepot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindDepot.Name = "btnFindDepot";
            this.btnFindDepot.UseVisualStyleBackColor = false;
            this.btnFindDepot.Click += new System.EventHandler(this.btnFindDepot_Click);
            // 
            // lblDepot
            // 
            resources.ApplyResources(this.lblDepot, "lblDepot");
            this.lblDepot.ForeColor = System.Drawing.Color.Black;
            this.lblDepot.Name = "lblDepot";
            // 
            // btnClearServiceProvider
            // 
            resources.ApplyResources(this.btnClearServiceProvider, "btnClearServiceProvider");
            this.btnClearServiceProvider.BackColor = System.Drawing.Color.Transparent;
            this.btnClearServiceProvider.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearServiceProvider.FlatAppearance.BorderSize = 0;
            this.btnClearServiceProvider.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearServiceProvider.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearServiceProvider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearServiceProvider.Name = "btnClearServiceProvider";
            this.btnClearServiceProvider.TabStop = false;
            this.btnClearServiceProvider.UseVisualStyleBackColor = false;
            this.btnClearServiceProvider.Click += new System.EventHandler(this.btnClearServiceProvider_Click);
            // 
            // btnFindServiceProvider
            // 
            resources.ApplyResources(this.btnFindServiceProvider, "btnFindServiceProvider");
            this.btnFindServiceProvider.BackColor = System.Drawing.Color.Transparent;
            this.btnFindServiceProvider.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindServiceProvider.FlatAppearance.BorderSize = 0;
            this.btnFindServiceProvider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindServiceProvider.Name = "btnFindServiceProvider";
            this.btnFindServiceProvider.UseVisualStyleBackColor = false;
            this.btnFindServiceProvider.Click += new System.EventHandler(this.btnFindServiceProvider_Click);
            // 
            // btnClearFloor
            // 
            resources.ApplyResources(this.btnClearFloor, "btnClearFloor");
            this.btnClearFloor.BackColor = System.Drawing.Color.Transparent;
            this.btnClearFloor.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearFloor.FlatAppearance.BorderSize = 0;
            this.btnClearFloor.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearFloor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearFloor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearFloor.Name = "btnClearFloor";
            this.btnClearFloor.TabStop = false;
            this.btnClearFloor.UseVisualStyleBackColor = false;
            this.btnClearFloor.Click += new System.EventHandler(this.btnClearFloor_Click);
            // 
            // btnFindFloor
            // 
            resources.ApplyResources(this.btnFindFloor, "btnFindFloor");
            this.btnFindFloor.BackColor = System.Drawing.Color.Transparent;
            this.btnFindFloor.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindFloor.FlatAppearance.BorderSize = 0;
            this.btnFindFloor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindFloor.Name = "btnFindFloor";
            this.btnFindFloor.UseVisualStyleBackColor = false;
            this.btnFindFloor.Click += new System.EventHandler(this.btnFindFloor_Click);
            // 
            // btnClearDeliveryMan
            // 
            resources.ApplyResources(this.btnClearDeliveryMan, "btnClearDeliveryMan");
            this.btnClearDeliveryMan.BackColor = System.Drawing.Color.Transparent;
            this.btnClearDeliveryMan.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearDeliveryMan.FlatAppearance.BorderSize = 0;
            this.btnClearDeliveryMan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearDeliveryMan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearDeliveryMan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearDeliveryMan.Name = "btnClearDeliveryMan";
            this.btnClearDeliveryMan.TabStop = false;
            this.btnClearDeliveryMan.UseVisualStyleBackColor = false;
            this.btnClearDeliveryMan.Click += new System.EventHandler(this.btnClearDeliveryMan_Click);
            // 
            // btnFindDeliveryMan
            // 
            resources.ApplyResources(this.btnFindDeliveryMan, "btnFindDeliveryMan");
            this.btnFindDeliveryMan.BackColor = System.Drawing.Color.Transparent;
            this.btnFindDeliveryMan.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindDeliveryMan.FlatAppearance.BorderSize = 0;
            this.btnFindDeliveryMan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindDeliveryMan.Name = "btnFindDeliveryMan";
            this.btnFindDeliveryMan.UseVisualStyleBackColor = false;
            this.btnFindDeliveryMan.Click += new System.EventHandler(this.btnFindDeliveryMan_Click);
            // 
            // lblServiceProvider
            // 
            resources.ApplyResources(this.lblServiceProvider, "lblServiceProvider");
            this.lblServiceProvider.ForeColor = System.Drawing.Color.Black;
            this.lblServiceProvider.Name = "lblServiceProvider";
            // 
            // lblFloor
            // 
            resources.ApplyResources(this.lblFloor, "lblFloor");
            this.lblFloor.ForeColor = System.Drawing.Color.Black;
            this.lblFloor.Name = "lblFloor";
            // 
            // lblDeliveryMan
            // 
            resources.ApplyResources(this.lblDeliveryMan, "lblDeliveryMan");
            this.lblDeliveryMan.ForeColor = System.Drawing.Color.Black;
            this.lblDeliveryMan.Name = "lblDeliveryMan";
            // 
            // txtServiceProvider
            // 
            resources.ApplyResources(this.txtServiceProvider, "txtServiceProvider");
            this.txtServiceProvider.Format = null;
            this.txtServiceProvider.isAllowNegative = false;
            this.txtServiceProvider.isNumeric = false;
            this.txtServiceProvider.Name = "txtServiceProvider";
            this.txtServiceProvider.ReadOnly = true;
            this.txtServiceProvider.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtFloor
            // 
            resources.ApplyResources(this.txtFloor, "txtFloor");
            this.txtFloor.Format = null;
            this.txtFloor.isAllowNegative = false;
            this.txtFloor.isNumeric = false;
            this.txtFloor.Name = "txtFloor";
            this.txtFloor.ReadOnly = true;
            this.txtFloor.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtDeliveryMan
            // 
            resources.ApplyResources(this.txtDeliveryMan, "txtDeliveryMan");
            this.txtDeliveryMan.Format = null;
            this.txtDeliveryMan.isAllowNegative = false;
            this.txtDeliveryMan.isNumeric = false;
            this.txtDeliveryMan.Name = "txtDeliveryMan";
            this.txtDeliveryMan.ReadOnly = true;
            this.txtDeliveryMan.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtwaiter
            // 
            resources.ApplyResources(this.txtwaiter, "txtwaiter");
            this.txtwaiter.Format = null;
            this.txtwaiter.isAllowNegative = false;
            this.txtwaiter.isNumeric = false;
            this.txtwaiter.Name = "txtwaiter";
            this.txtwaiter.ReadOnly = true;
            this.txtwaiter.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBilled
            // 
            resources.ApplyResources(this.lblBilled, "lblBilled");
            this.lblBilled.ForeColor = System.Drawing.Color.Black;
            this.lblBilled.Name = "lblBilled";
            // 
            // btnFindWaiter
            // 
            resources.ApplyResources(this.btnFindWaiter, "btnFindWaiter");
            this.btnFindWaiter.BackColor = System.Drawing.Color.Transparent;
            this.btnFindWaiter.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindWaiter.FlatAppearance.BorderSize = 0;
            this.btnFindWaiter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindWaiter.Name = "btnFindWaiter";
            this.btnFindWaiter.UseVisualStyleBackColor = false;
            this.btnFindWaiter.Click += new System.EventHandler(this.btnFindWaiter_Click);
            // 
            // chkbilled
            // 
            resources.ApplyResources(this.chkbilled, "chkbilled");
            this.chkbilled.Name = "chkbilled";
            this.chkbilled.UseVisualStyleBackColor = true;
            // 
            // grpSummaryDetail
            // 
            resources.ApplyResources(this.grpSummaryDetail, "grpSummaryDetail");
            this.grpSummaryDetail.Controls.Add(this.lblHourly);
            this.grpSummaryDetail.Controls.Add(this.rbtHourly);
            this.grpSummaryDetail.Controls.Add(this.lblConsolidated);
            this.grpSummaryDetail.Controls.Add(this.rbtConsolidated);
            this.grpSummaryDetail.Controls.Add(this.lblDeatail);
            this.grpSummaryDetail.Controls.Add(this.radDetail);
            this.grpSummaryDetail.Controls.Add(this.lblSummary);
            this.grpSummaryDetail.Controls.Add(this.radSummary);
            this.grpSummaryDetail.Name = "grpSummaryDetail";
            this.grpSummaryDetail.TabStop = false;
            // 
            // lblHourly
            // 
            resources.ApplyResources(this.lblHourly, "lblHourly");
            this.lblHourly.ForeColor = System.Drawing.Color.Black;
            this.lblHourly.Name = "lblHourly";
            // 
            // rbtHourly
            // 
            resources.ApplyResources(this.rbtHourly, "rbtHourly");
            this.rbtHourly.Name = "rbtHourly";
            this.rbtHourly.UseVisualStyleBackColor = true;
            // 
            // lblConsolidated
            // 
            resources.ApplyResources(this.lblConsolidated, "lblConsolidated");
            this.lblConsolidated.ForeColor = System.Drawing.Color.Black;
            this.lblConsolidated.Name = "lblConsolidated";
            // 
            // rbtConsolidated
            // 
            resources.ApplyResources(this.rbtConsolidated, "rbtConsolidated");
            this.rbtConsolidated.Name = "rbtConsolidated";
            this.rbtConsolidated.UseVisualStyleBackColor = true;
            this.rbtConsolidated.CheckedChanged += new System.EventHandler(this.rbtConsolidated_CheckedChanged);
            // 
            // lblDeatail
            // 
            resources.ApplyResources(this.lblDeatail, "lblDeatail");
            this.lblDeatail.ForeColor = System.Drawing.Color.Black;
            this.lblDeatail.Name = "lblDeatail";
            // 
            // radDetail
            // 
            resources.ApplyResources(this.radDetail, "radDetail");
            this.radDetail.Name = "radDetail";
            this.radDetail.UseVisualStyleBackColor = true;
            // 
            // lblSummary
            // 
            resources.ApplyResources(this.lblSummary, "lblSummary");
            this.lblSummary.ForeColor = System.Drawing.Color.Black;
            this.lblSummary.Name = "lblSummary";
            // 
            // radSummary
            // 
            resources.ApplyResources(this.radSummary, "radSummary");
            this.radSummary.Checked = true;
            this.radSummary.Name = "radSummary";
            this.radSummary.TabStop = true;
            this.radSummary.UseVisualStyleBackColor = true;
            // 
            // btnclearwaiter
            // 
            resources.ApplyResources(this.btnclearwaiter, "btnclearwaiter");
            this.btnclearwaiter.BackColor = System.Drawing.Color.Transparent;
            this.btnclearwaiter.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnclearwaiter.FlatAppearance.BorderSize = 0;
            this.btnclearwaiter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnclearwaiter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnclearwaiter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnclearwaiter.Name = "btnclearwaiter";
            this.btnclearwaiter.TabStop = false;
            this.btnclearwaiter.UseVisualStyleBackColor = false;
            this.btnclearwaiter.Click += new System.EventHandler(this.btnclearwaiter_Click);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.button1.Name = "button1";
            this.button1.TabStop = false;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtfrom
            // 
            resources.ApplyResources(this.dtfrom, "dtfrom");
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtfrom.Name = "dtfrom";
            // 
            // txtkottype
            // 
            resources.ApplyResources(this.txtkottype, "txtkottype");
            this.txtkottype.Format = null;
            this.txtkottype.isAllowNegative = false;
            this.txtkottype.isNumeric = false;
            this.txtkottype.Name = "txtkottype";
            this.txtkottype.ReadOnly = true;
            this.txtkottype.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnKottype
            // 
            resources.ApplyResources(this.btnKottype, "btnKottype");
            this.btnKottype.BackColor = System.Drawing.Color.Transparent;
            this.btnKottype.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnKottype.FlatAppearance.BorderSize = 0;
            this.btnKottype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnKottype.Name = "btnKottype";
            this.btnKottype.UseVisualStyleBackColor = false;
            this.btnKottype.Click += new System.EventHandler(this.btnKottype_Click);
            // 
            // dtto
            // 
            resources.ApplyResources(this.dtto, "dtto");
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtto.Name = "dtto";
            // 
            // btnclearbranch
            // 
            resources.ApplyResources(this.btnclearbranch, "btnclearbranch");
            this.btnclearbranch.BackColor = System.Drawing.Color.Transparent;
            this.btnclearbranch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnclearbranch.FlatAppearance.BorderSize = 0;
            this.btnclearbranch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnclearbranch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnclearbranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnclearbranch.Name = "btnclearbranch";
            this.btnclearbranch.TabStop = false;
            this.btnclearbranch.UseVisualStyleBackColor = false;
            this.btnclearbranch.Click += new System.EventHandler(this.btnclearbranch_Click);
            // 
            // txtbranch
            // 
            resources.ApplyResources(this.txtbranch, "txtbranch");
            this.txtbranch.Format = null;
            this.txtbranch.isAllowNegative = false;
            this.txtbranch.isNumeric = false;
            this.txtbranch.Name = "txtbranch";
            this.txtbranch.ReadOnly = true;
            this.txtbranch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnbranchsearch
            // 
            resources.ApplyResources(this.btnbranchsearch, "btnbranchsearch");
            this.btnbranchsearch.BackColor = System.Drawing.Color.Transparent;
            this.btnbranchsearch.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnbranchsearch.FlatAppearance.BorderSize = 0;
            this.btnbranchsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnbranchsearch.Name = "btnbranchsearch";
            this.btnbranchsearch.UseVisualStyleBackColor = false;
            this.btnbranchsearch.Click += new System.EventHandler(this.btnbranchsearch_Click);
            // 
            // lblWaiter
            // 
            resources.ApplyResources(this.lblWaiter, "lblWaiter");
            this.lblWaiter.ForeColor = System.Drawing.Color.Black;
            this.lblWaiter.Name = "lblWaiter";
            // 
            // lblFromDate
            // 
            resources.ApplyResources(this.lblFromDate, "lblFromDate");
            this.lblFromDate.ForeColor = System.Drawing.Color.Black;
            this.lblFromDate.Name = "lblFromDate";
            // 
            // lblKOTType
            // 
            resources.ApplyResources(this.lblKOTType, "lblKOTType");
            this.lblKOTType.ForeColor = System.Drawing.Color.Black;
            this.lblKOTType.Name = "lblKOTType";
            // 
            // lblToDate
            // 
            resources.ApplyResources(this.lblToDate, "lblToDate");
            this.lblToDate.ForeColor = System.Drawing.Color.Black;
            this.lblToDate.Name = "lblToDate";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.ForeColor = System.Drawing.Color.Black;
            this.lblBranch.Name = "lblBranch";
            // 
            // SalesReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SalesReportView";
            this.Load += new System.EventHandler(this.SalesReportView_Load);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.grpSummaryDetail.ResumeLayout(false);
            this.grpSummaryDetail.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnCancel;
        public System.Windows.Forms.Button btnclearbranch;
        private Controls.TextBoxEx txtbranch;
        private System.Windows.Forms.Button btnbranchsearch;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtto;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtfrom;
        public System.Windows.Forms.Button btnclearwaiter;
        private System.Windows.Forms.Label lblWaiter;
        private System.Windows.Forms.Button btnFindWaiter;
        private Controls.TextBoxEx txtwaiter;
        public System.Windows.Forms.Button button1;
        private Controls.TextBoxEx txtkottype;
        private System.Windows.Forms.Button btnKottype;
        private System.Windows.Forms.Label lblKOTType;
        private System.Windows.Forms.GroupBox grpSummaryDetail;
        private System.Windows.Forms.Label lblSummary;
        private Controls.RadioButtonTouch radSummary;
        private System.Windows.Forms.Label lblDeatail;
        private Controls.RadioButtonTouch radDetail;
        private System.Windows.Forms.Label lblBilled;
        private Controls.CheckBoxTouch chkbilled;
        private System.Windows.Forms.Label lblConsolidated;
        private Controls.RadioButtonTouch rbtConsolidated;
        private Controls.SkyPanel skyPanel1;
        public System.Windows.Forms.Button btnClearServiceProvider;
        private System.Windows.Forms.Button btnFindServiceProvider;
        public System.Windows.Forms.Button btnClearFloor;
        private System.Windows.Forms.Button btnFindFloor;
        public System.Windows.Forms.Button btnClearDeliveryMan;
        private System.Windows.Forms.Button btnFindDeliveryMan;
        private System.Windows.Forms.Label lblServiceProvider;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.Label lblDeliveryMan;
        private Controls.TextBoxEx txtServiceProvider;
        private Controls.TextBoxEx txtFloor;
        private Controls.TextBoxEx txtDeliveryMan;
        public System.Windows.Forms.Button btnClearDepot;
        private Controls.TextBoxEx txtDepot;
        private System.Windows.Forms.Button btnFindDepot;
        private System.Windows.Forms.Label lblDepot;
        private System.Windows.Forms.Label lblHourly;
        private Controls.RadioButtonTouch rbtHourly;
        private System.Windows.Forms.Label label1;
        private Controls.CheckBoxTouch chktime;
        private System.Windows.Forms.Label lblcomplimentary;
        private Controls.CheckBoxTouch chkcomplimentary;
    }
}