
namespace RMS.Reports
{
    partial class CloseSessionView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloseSessionView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnshow = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgdetails = new System.Windows.Forms.DataGridView();
            this.lblMobileNumber = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numKeyBoardPOS1 = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.label3 = new System.Windows.Forms.Label();
            this.btnstatus = new System.Windows.Forms.Button();
            this.btnUser = new System.Windows.Forms.Button();
            this.bindDenominations = new System.Windows.Forms.BindingSource(this.components);
            this.txtopening = new RMS.Controls.TextBoxEx();
            this.txtremarks = new RMS.Controls.TextBoxEx();
            this.txtcardCollected = new RMS.Controls.TextBoxEx();
            this.txtcashCollected = new RMS.Controls.TextBoxEx();
            this.colname = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colqty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter.SuspendLayout();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenominations)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnsearch);
            this.pnlFooter.Controls.Add(this.btnupdate);
            this.pnlFooter.Controls.Add(this.btnclear);
            this.pnlFooter.Controls.Add(this.btnshow);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 529);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(693, 60);
            this.pnlFooter.TabIndex = 146;
            // 
            // btnsearch
            // 
            this.btnsearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnsearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnsearch.FlatAppearance.BorderSize = 0;
            this.btnsearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsearch.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnsearch.Image = ((System.Drawing.Image)(resources.GetObject("btnsearch.Image")));
            this.btnsearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsearch.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnsearch.Location = new System.Drawing.Point(38, 4);
            this.btnsearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(120, 48);
            this.btnsearch.TabIndex = 4;
            this.btnsearch.Text = " &Search";
            this.btnsearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnupdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnupdate.FlatAppearance.BorderSize = 0;
            this.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnupdate.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnupdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnupdate.Image = ((System.Drawing.Image)(resources.GetObject("btnupdate.Image")));
            this.btnupdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnupdate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnupdate.Location = new System.Drawing.Point(431, 4);
            this.btnupdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(120, 48);
            this.btnupdate.TabIndex = 3;
            this.btnupdate.Text = " &Update";
            this.btnupdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnclear
            // 
            this.btnclear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnclear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnclear.FlatAppearance.BorderSize = 0;
            this.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclear.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnclear.Image = ((System.Drawing.Image)(resources.GetObject("btnclear.Image")));
            this.btnclear.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnclear.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnclear.Location = new System.Drawing.Point(300, 4);
            this.btnclear.Margin = new System.Windows.Forms.Padding(4);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(120, 48);
            this.btnclear.TabIndex = 2;
            this.btnclear.Text = " &Clear";
            this.btnclear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnshow
            // 
            this.btnshow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnshow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnshow.FlatAppearance.BorderSize = 0;
            this.btnshow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnshow.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnshow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnshow.Image = ((System.Drawing.Image)(resources.GetObject("btnshow.Image")));
            this.btnshow.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnshow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnshow.Location = new System.Drawing.Point(169, 4);
            this.btnshow.Margin = new System.Windows.Forms.Padding(4);
            this.btnshow.Name = "btnshow";
            this.btnshow.Size = new System.Drawing.Size(120, 48);
            this.btnshow.TabIndex = 1;
            this.btnshow.Text = "&Show";
            this.btnshow.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnshow.UseVisualStyleBackColor = false;
            this.btnshow.Click += new System.EventHandler(this.btnshow_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(562, 4);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 48);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "&Close";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pnlheader
            // 
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlheader.Location = new System.Drawing.Point(0, 0);
            this.pnlheader.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.pnlheader.Name = "pnlheader";
            this.pnlheader.Size = new System.Drawing.Size(693, 45);
            this.pnlheader.TabIndex = 145;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(6, 3);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 37);
            this.pictureBox1.TabIndex = 137;
            this.pictureBox1.TabStop = false;
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold);
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbluser.Location = new System.Drawing.Point(59, 10);
            this.lbluser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(136, 26);
            this.lbluser.TabIndex = 133;
            this.lbluser.Text = "Close Session";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 18F);
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(647, 1);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(45, 42);
            this.btnClose.TabIndex = 132;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgdetails
            // 
            this.dgdetails.AllowUserToAddRows = false;
            this.dgdetails.AllowUserToResizeColumns = false;
            this.dgdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgdetails.ColumnHeadersHeight = 40;
            this.dgdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colname,
            this.colqty,
            this.colAmount});
            this.dgdetails.Location = new System.Drawing.Point(12, 107);
            this.dgdetails.Name = "dgdetails";
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgdetails.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgdetails.RowTemplate.Height = 30;
            this.dgdetails.Size = new System.Drawing.Size(432, 261);
            this.dgdetails.TabIndex = 150;
            this.dgdetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgdetails_CellEndEdit);
            // 
            // lblMobileNumber
            // 
            this.lblMobileNumber.AutoSize = true;
            this.lblMobileNumber.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.lblMobileNumber.ForeColor = System.Drawing.Color.Black;
            this.lblMobileNumber.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblMobileNumber.Location = new System.Drawing.Point(327, 377);
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.Size = new System.Drawing.Size(117, 20);
            this.lblMobileNumber.TabIndex = 162;
            this.lblMobileNumber.Text = "Cash Collected :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(328, 411);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 20);
            this.label1.TabIndex = 164;
            this.label1.Text = "Card Collected :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(367, 445);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 166;
            this.label2.Text = "Remarks :";
            // 
            // numKeyBoardPOS1
            // 
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            this.numKeyBoardPOS1.Font = new System.Drawing.Font("Open Sans", 10F);
            this.numKeyBoardPOS1.Location = new System.Drawing.Point(454, 111);
            this.numKeyBoardPOS1.Margin = new System.Windows.Forms.Padding(4);
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            this.numKeyBoardPOS1.Size = new System.Drawing.Size(231, 248);
            this.numKeyBoardPOS1.TabIndex = 168;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(335, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 20);
            this.label3.TabIndex = 170;
            this.label3.Text = "Opening Cash:";
            // 
            // btnstatus
            // 
            this.btnstatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnstatus.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnstatus.FlatAppearance.BorderSize = 0;
            this.btnstatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnstatus.Font = new System.Drawing.Font("Open Sans SemiBold", 14F, System.Drawing.FontStyle.Bold);
            this.btnstatus.ForeColor = System.Drawing.Color.White;
            this.btnstatus.Image = ((System.Drawing.Image)(resources.GetObject("btnstatus.Image")));
            this.btnstatus.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnstatus.Location = new System.Drawing.Point(450, 477);
            this.btnstatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnstatus.Name = "btnstatus";
            this.btnstatus.Size = new System.Drawing.Size(236, 45);
            this.btnstatus.TabIndex = 167;
            this.btnstatus.Text = "Status";
            this.btnstatus.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnstatus.UseVisualStyleBackColor = false;
            this.btnstatus.Click += new System.EventHandler(this.btnstatus_Click);
            // 
            // btnUser
            // 
            this.btnUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnUser.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnUser.FlatAppearance.BorderSize = 0;
            this.btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUser.Font = new System.Drawing.Font("Open Sans SemiBold", 14F, System.Drawing.FontStyle.Bold);
            this.btnUser.ForeColor = System.Drawing.Color.White;
            this.btnUser.Image = ((System.Drawing.Image)(resources.GetObject("btnUser.Image")));
            this.btnUser.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnUser.Location = new System.Drawing.Point(12, 55);
            this.btnUser.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(317, 45);
            this.btnUser.TabIndex = 149;
            this.btnUser.Text = "Select User";
            this.btnUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUser.UseVisualStyleBackColor = false;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // txtopening
            // 
            this.txtopening.BackColor = System.Drawing.Color.White;
            this.txtopening.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.txtopening.Format = null;
            this.txtopening.isAllowNegative = false;
            this.txtopening.isNumeric = true;
            this.txtopening.Location = new System.Drawing.Point(450, 65);
            this.txtopening.Name = "txtopening";
            this.txtopening.Size = new System.Drawing.Size(236, 28);
            this.txtopening.TabIndex = 169;
            this.txtopening.Text = "0";
            this.txtopening.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtopening.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtremarks
            // 
            this.txtremarks.BackColor = System.Drawing.Color.White;
            this.txtremarks.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.txtremarks.Format = null;
            this.txtremarks.isAllowNegative = false;
            this.txtremarks.isNumeric = false;
            this.txtremarks.Location = new System.Drawing.Point(450, 442);
            this.txtremarks.Name = "txtremarks";
            this.txtremarks.Size = new System.Drawing.Size(236, 28);
            this.txtremarks.TabIndex = 165;
            this.txtremarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtcardCollected
            // 
            this.txtcardCollected.BackColor = System.Drawing.Color.White;
            this.txtcardCollected.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.txtcardCollected.Format = null;
            this.txtcardCollected.isAllowNegative = false;
            this.txtcardCollected.isNumeric = true;
            this.txtcardCollected.Location = new System.Drawing.Point(450, 408);
            this.txtcardCollected.Name = "txtcardCollected";
            this.txtcardCollected.Size = new System.Drawing.Size(236, 28);
            this.txtcardCollected.TabIndex = 163;
            this.txtcardCollected.Text = "0";
            this.txtcardCollected.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtcardCollected.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtcashCollected
            // 
            this.txtcashCollected.BackColor = System.Drawing.Color.White;
            this.txtcashCollected.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.txtcashCollected.Format = null;
            this.txtcashCollected.isAllowNegative = false;
            this.txtcashCollected.isNumeric = true;
            this.txtcashCollected.Location = new System.Drawing.Point(450, 374);
            this.txtcashCollected.Name = "txtcashCollected";
            this.txtcashCollected.Size = new System.Drawing.Size(236, 28);
            this.txtcashCollected.TabIndex = 161;
            this.txtcashCollected.Text = "0";
            this.txtcashCollected.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtcashCollected.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // colname
            // 
            this.colname.DataPropertyName = "FK_DenominationID";
            this.colname.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colname.FillWeight = 151.4957F;
            this.colname.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colname.HeaderText = "Name";
            this.colname.Name = "colname";
            this.colname.ReadOnly = true;
            this.colname.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colname.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colqty
            // 
            this.colqty.DataPropertyName = "Qty";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colqty.DefaultCellStyle = dataGridViewCellStyle2;
            this.colqty.FillWeight = 76.14214F;
            this.colqty.HeaderText = "Qty";
            this.colqty.Name = "colqty";
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Amount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle3;
            this.colAmount.FillWeight = 72.36215F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            // 
            // CloseSessionView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(693, 589);
            this.Controls.Add(this.txtopening);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numKeyBoardPOS1);
            this.Controls.Add(this.btnstatus);
            this.Controls.Add(this.txtremarks);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtcardCollected);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtcashCollected);
            this.Controls.Add(this.lblMobileNumber);
            this.Controls.Add(this.dgdetails);
            this.Controls.Add(this.btnUser);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CloseSessionView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CloseCashView";
            this.pnlFooter.ResumeLayout(false);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenominations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnshow;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        public System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.DataGridView dgdetails;
        private Controls.TextBoxEx txtcashCollected;
        private System.Windows.Forms.Label lblMobileNumber;
        private Controls.TextBoxEx txtcardCollected;
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtremarks;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.Button btnstatus;
        private atACCFramework.UserControls.NumKeyBoardPOS numKeyBoardPOS1;
        private Controls.TextBoxEx txtopening;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.BindingSource bindDenominations;
        private System.Windows.Forms.DataGridViewComboBoxColumn colname;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    }
}