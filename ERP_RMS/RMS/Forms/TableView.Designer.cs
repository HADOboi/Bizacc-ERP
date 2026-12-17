namespace RMS.Forms
{
    partial class TableView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TableView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnclose2 = new System.Windows.Forms.Button();
            this.dgdetails = new RMS.Controls.SkyGridView();
            this.coltablename = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.txtnoofchairs = new RMS.Controls.TextBoxEx();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txttablename = new RMS.Controls.TextBoxEx();
            this.txtdescription = new RMS.Controls.TextBoxEx();
            this.txtfloor = new RMS.Controls.TextBoxEx();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFindFloor = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.imgtable = new RMS.Controls.SkyAttachFrame();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).BeginInit();
            this.skyPanel1.SuspendLayout();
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
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnNew);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnDelete);
            this.pnlFooter.Controls.Add(this.btnclose2);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFooter_Paint);
            // 
            // btnNew
            // 
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            // dgdetails
            // 
            resources.ApplyResources(this.dgdetails, "dgdetails");
            this.dgdetails.AllowUserToAddRows = false;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgdetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coltablename});
            this.dgdetails.Name = "dgdetails";
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.dgdetails.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgdetails.RowTemplate.Height = 35;
            this.dgdetails.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgdetails_MouseDoubleClick);
            // 
            // coltablename
            // 
            this.coltablename.DataPropertyName = "Name";
            this.coltablename.FillWeight = 128.934F;
            resources.ApplyResources(this.coltablename, "coltablename");
            this.coltablename.Name = "coltablename";
            this.coltablename.ReadOnly = true;
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BackColor = System.Drawing.Color.White;
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.dgdetails);
            this.skyPanel1.Controls.Add(this.txtnoofchairs);
            this.skyPanel1.Controls.Add(this.label4);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Controls.Add(this.txttablename);
            this.skyPanel1.Controls.Add(this.txtdescription);
            this.skyPanel1.Controls.Add(this.txtfloor);
            this.skyPanel1.Controls.Add(this.label3);
            this.skyPanel1.Controls.Add(this.btnFindFloor);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.imgtable);
            this.skyPanel1.Name = "skyPanel1";
            this.skyPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.skyPanel1_Paint);
            // 
            // txtnoofchairs
            // 
            resources.ApplyResources(this.txtnoofchairs, "txtnoofchairs");
            this.txtnoofchairs.Format = null;
            this.txtnoofchairs.isAllowNegative = false;
            this.txtnoofchairs.isNumeric = true;
            this.txtnoofchairs.Name = "txtnoofchairs";
            this.txtnoofchairs.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // txttablename
            // 
            resources.ApplyResources(this.txttablename, "txttablename");
            this.txttablename.Format = null;
            this.txttablename.isAllowNegative = false;
            this.txttablename.isNumeric = false;
            this.txttablename.Name = "txttablename";
            this.txttablename.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtdescription
            // 
            resources.ApplyResources(this.txtdescription, "txtdescription");
            this.txtdescription.Format = null;
            this.txtdescription.isAllowNegative = false;
            this.txtdescription.isNumeric = false;
            this.txtdescription.Name = "txtdescription";
            this.txtdescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtfloor
            // 
            resources.ApplyResources(this.txtfloor, "txtfloor");
            this.txtfloor.Format = null;
            this.txtfloor.isAllowNegative = false;
            this.txtfloor.isNumeric = false;
            this.txtfloor.Name = "txtfloor";
            this.txtfloor.ReadOnly = true;
            this.txtfloor.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // imgtable
            // 
            resources.ApplyResources(this.imgtable, "imgtable");
            this.imgtable.AllowDrop = true;
            this.imgtable.BackColor = System.Drawing.Color.Transparent;
            this.imgtable.CurrentImage = null;
            this.imgtable.ImageData = null;
            this.imgtable.Name = "imgtable";
            // 
            // TableView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TableView";
            this.Load += new System.EventHandler(this.TableView_Load);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnclose2;
        private Controls.TextBoxEx txttablename;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnFindFloor;
        private Controls.TextBoxEx txtfloor;
        private System.Windows.Forms.Label label1;
        private Controls.SkyGridView dgdetails;
        private Controls.TextBoxEx txtdescription;
        private System.Windows.Forms.Label label3;
        private Controls.SkyAttachFrame imgtable;
        private Controls.TextBoxEx txtnoofchairs;
        private System.Windows.Forms.Label label4;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn coltablename;
    }
}