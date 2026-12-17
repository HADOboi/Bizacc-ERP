
namespace RMS.Forms
{
    partial class DeliveryManWisePaymentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeliveryManWisePaymentView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dtfrom = new RMS.Controls.SkyDateTimePicker();
            this.lbluser = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.dtto = new RMS.Controls.SkyDateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnclose2 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.skyGroupBox1 = new RMS.Controls.SkyGroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.radAll = new RMS.Controls.RadioButtonTouch();
            this.label21 = new System.Windows.Forms.Label();
            this.radPaid = new RMS.Controls.RadioButtonTouch();
            this.label3 = new System.Windows.Forms.Label();
            this.radNotPaid = new RMS.Controls.RadioButtonTouch();
            this.btnDeliveryMan = new System.Windows.Forms.Button();
            this.dgdetails = new System.Windows.Forms.DataGridView();
            this.colvoucherdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCashPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.panel1.SuspendLayout();
            this.skyGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.dtfrom);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.label1);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Controls.Add(this.dtto);
            this.pnlheader.Controls.Add(this.label2);
            this.pnlheader.Name = "pnlheader";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // dtfrom
            // 
            resources.ApplyResources(this.dtfrom, "dtfrom");
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtfrom.Name = "dtfrom";
            this.dtfrom.ValueChanged += new System.EventHandler(this.dtfrom_ValueChanged);
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.Name = "lbluser";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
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
            // dtto
            // 
            resources.ApplyResources(this.dtto, "dtto");
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtto.Name = "dtto";
            this.dtto.ValueChanged += new System.EventHandler(this.dtto_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.pbar);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Controls.Add(this.btnclose2);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.Name = "pbar";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnclose2
            // 
            resources.ApplyResources(this.btnclose2, "btnclose2");
            this.btnclose2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnclose2.FlatAppearance.BorderSize = 0;
            this.btnclose2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnclose2.Name = "btnclose2";
            this.btnclose2.UseVisualStyleBackColor = false;
            this.btnclose2.Click += new System.EventHandler(this.btnclose2_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.skyGroupBox1);
            this.panel1.Controls.Add(this.btnDeliveryMan);
            this.panel1.Name = "panel1";
            // 
            // skyGroupBox1
            // 
            resources.ApplyResources(this.skyGroupBox1, "skyGroupBox1");
            this.skyGroupBox1.Controls.Add(this.label4);
            this.skyGroupBox1.Controls.Add(this.radAll);
            this.skyGroupBox1.Controls.Add(this.label21);
            this.skyGroupBox1.Controls.Add(this.radPaid);
            this.skyGroupBox1.Controls.Add(this.label3);
            this.skyGroupBox1.Controls.Add(this.radNotPaid);
            this.skyGroupBox1.Name = "skyGroupBox1";
            this.skyGroupBox1.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.Name = "label21";
            // 
            // radPaid
            // 
            resources.ApplyResources(this.radPaid, "radPaid");
            this.radPaid.Name = "radPaid";
            this.radPaid.UseVisualStyleBackColor = true;
            this.radPaid.CheckedChanged += new System.EventHandler(this.radPaid_CheckedChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // radNotPaid
            // 
            resources.ApplyResources(this.radNotPaid, "radNotPaid");
            this.radNotPaid.Name = "radNotPaid";
            this.radNotPaid.UseVisualStyleBackColor = true;
            this.radNotPaid.CheckedChanged += new System.EventHandler(this.radNotPaid_CheckedChanged);
            // 
            // btnDeliveryMan
            // 
            resources.ApplyResources(this.btnDeliveryMan, "btnDeliveryMan");
            this.btnDeliveryMan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnDeliveryMan.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDeliveryMan.FlatAppearance.BorderSize = 0;
            this.btnDeliveryMan.ForeColor = System.Drawing.Color.White;
            this.btnDeliveryMan.Name = "btnDeliveryMan";
            this.btnDeliveryMan.UseVisualStyleBackColor = false;
            this.btnDeliveryMan.Click += new System.EventHandler(this.btnDeliveryMan_Click);
            // 
            // dgdetails
            // 
            resources.ApplyResources(this.dgdetails, "dgdetails");
            this.dgdetails.AllowUserToAddRows = false;
            this.dgdetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgdetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgdetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgdetails.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgdetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgdetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgdetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colvoucherdate,
            this.colVoucherNo,
            this.colParty,
            this.colPartyName,
            this.colGrandTotal,
            this.colCashPaid,
            this.colCardPaid,
            this.colBalance});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgdetails.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgdetails.GridColor = System.Drawing.SystemColors.Control;
            this.dgdetails.Name = "dgdetails";
            this.dgdetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgdetails.RowHeadersVisible = false;
            this.dgdetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgdetails.RowTemplate.Height = 35;
            // 
            // colvoucherdate
            // 
            this.colvoucherdate.DataPropertyName = "VoucherDate";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colvoucherdate.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.colvoucherdate, "colvoucherdate");
            this.colvoucherdate.Name = "colvoucherdate";
            this.colvoucherdate.ReadOnly = true;
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "VoucherNo";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colVoucherNo.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.colVoucherNo, "colVoucherNo");
            this.colVoucherNo.Name = "colVoucherNo";
            this.colVoucherNo.ReadOnly = true;
            // 
            // colParty
            // 
            this.colParty.DataPropertyName = "Party";
            resources.ApplyResources(this.colParty, "colParty");
            this.colParty.Name = "colParty";
            this.colParty.ReadOnly = true;
            // 
            // colPartyName
            // 
            this.colPartyName.DataPropertyName = "PartyName";
            resources.ApplyResources(this.colPartyName, "colPartyName");
            this.colPartyName.Name = "colPartyName";
            this.colPartyName.ReadOnly = true;
            // 
            // colGrandTotal
            // 
            this.colGrandTotal.DataPropertyName = "GrandTotal";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            this.colGrandTotal.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.colGrandTotal, "colGrandTotal");
            this.colGrandTotal.Name = "colGrandTotal";
            this.colGrandTotal.ReadOnly = true;
            // 
            // colCashPaid
            // 
            this.colCashPaid.DataPropertyName = "CashPaid";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = null;
            this.colCashPaid.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.colCashPaid, "colCashPaid");
            this.colCashPaid.Name = "colCashPaid";
            // 
            // colCardPaid
            // 
            this.colCardPaid.DataPropertyName = "CardPaid";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N2";
            dataGridViewCellStyle7.NullValue = null;
            this.colCardPaid.DefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.colCardPaid, "colCardPaid");
            this.colCardPaid.Name = "colCardPaid";
            // 
            // colBalance
            // 
            this.colBalance.DataPropertyName = "Balance";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N2";
            dataGridViewCellStyle8.NullValue = null;
            this.colBalance.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.colBalance, "colBalance");
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            // 
            // DeliveryManWisePaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dgdetails);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DeliveryManWisePaymentView";
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.skyGroupBox1.ResumeLayout(false);
            this.skyGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnclose2;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Button btnDeliveryMan;
        private Controls.SkyDateTimePicker dtfrom;
        private System.Windows.Forms.Label label1;
        private Controls.SkyDateTimePicker dtto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgdetails;
        private Controls.SkyGroupBox skyGroupBox1;
        private Controls.RadioButtonTouch radPaid;
        private System.Windows.Forms.Label label4;
        private Controls.RadioButtonTouch radAll;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label3;
        private Controls.RadioButtonTouch radNotPaid;
        private System.Windows.Forms.ProgressBar pbar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colvoucherdate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCashPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
    }
}