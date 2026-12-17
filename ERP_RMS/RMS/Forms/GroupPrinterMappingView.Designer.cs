namespace RMS.Forms
{
    partial class GroupPrinterMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GroupPrinterMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnClearPrinter2 = new System.Windows.Forms.Button();
            this.btnFindPrinter2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtprintername2 = new RMS.Controls.TextBoxEx();
            this.dgdetails = new RMS.Controls.SkyGridView();
            this.colGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrinterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrinterName2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClearPrinter = new System.Windows.Forms.Button();
            this.btnClearGroup = new System.Windows.Forms.Button();
            this.btnFindPrinter = new System.Windows.Forms.Button();
            this.lblPrinterName = new System.Windows.Forms.Label();
            this.txtprintername = new RMS.Controls.TextBoxEx();
            this.btnFindGroup = new System.Windows.Forms.Button();
            this.lblGroupName = new System.Windows.Forms.Label();
            this.txtgroupName = new RMS.Controls.TextBoxEx();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).BeginInit();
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
            this.pnlFooter.Controls.Add(this.btnUpdate);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnUpdate
            // 
            resources.ApplyResources(this.btnUpdate, "btnUpdate");
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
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
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnClearPrinter2);
            this.skyPanel1.Controls.Add(this.btnFindPrinter2);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.txtprintername2);
            this.skyPanel1.Controls.Add(this.dgdetails);
            this.skyPanel1.Controls.Add(this.btnClearPrinter);
            this.skyPanel1.Controls.Add(this.btnClearGroup);
            this.skyPanel1.Controls.Add(this.btnFindPrinter);
            this.skyPanel1.Controls.Add(this.lblPrinterName);
            this.skyPanel1.Controls.Add(this.txtprintername);
            this.skyPanel1.Controls.Add(this.btnFindGroup);
            this.skyPanel1.Controls.Add(this.lblGroupName);
            this.skyPanel1.Controls.Add(this.txtgroupName);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnClearPrinter2
            // 
            resources.ApplyResources(this.btnClearPrinter2, "btnClearPrinter2");
            this.btnClearPrinter2.BackColor = System.Drawing.Color.Transparent;
            this.btnClearPrinter2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearPrinter2.FlatAppearance.BorderSize = 0;
            this.btnClearPrinter2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearPrinter2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearPrinter2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearPrinter2.Name = "btnClearPrinter2";
            this.btnClearPrinter2.TabStop = false;
            this.btnClearPrinter2.UseVisualStyleBackColor = false;
            this.btnClearPrinter2.Click += new System.EventHandler(this.btnClearPrinter2_Click);
            // 
            // btnFindPrinter2
            // 
            resources.ApplyResources(this.btnFindPrinter2, "btnFindPrinter2");
            this.btnFindPrinter2.BackColor = System.Drawing.Color.Transparent;
            this.btnFindPrinter2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindPrinter2.FlatAppearance.BorderSize = 0;
            this.btnFindPrinter2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindPrinter2.Name = "btnFindPrinter2";
            this.btnFindPrinter2.UseVisualStyleBackColor = false;
            this.btnFindPrinter2.Click += new System.EventHandler(this.btnFindPrinter2_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtprintername2
            // 
            resources.ApplyResources(this.txtprintername2, "txtprintername2");
            this.txtprintername2.Format = null;
            this.txtprintername2.isAllowNegative = false;
            this.txtprintername2.isNumeric = false;
            this.txtprintername2.Name = "txtprintername2";
            this.txtprintername2.ReadOnly = true;
            this.txtprintername2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dgdetails
            // 
            resources.ApplyResources(this.dgdetails, "dgdetails");
            this.dgdetails.AllowUserToAddRows = false;
            this.dgdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGroupName,
            this.colPrinterName,
            this.colPrinterName2});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgdetails.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgdetails.Name = "dgdetails";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgdetails.RowTemplate.Height = 35;
            this.dgdetails.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgdetails_MouseDoubleClick);
            // 
            // colGroupName
            // 
            this.colGroupName.DataPropertyName = "Name";
            this.colGroupName.FillWeight = 99.09859F;
            resources.ApplyResources(this.colGroupName, "colGroupName");
            this.colGroupName.Name = "colGroupName";
            this.colGroupName.ReadOnly = true;
            // 
            // colPrinterName
            // 
            this.colPrinterName.DataPropertyName = "PrinterName";
            this.colPrinterName.FillWeight = 100.4489F;
            resources.ApplyResources(this.colPrinterName, "colPrinterName");
            this.colPrinterName.Name = "colPrinterName";
            this.colPrinterName.ReadOnly = true;
            // 
            // colPrinterName2
            // 
            this.colPrinterName2.DataPropertyName = "PrinterName2";
            this.colPrinterName2.FillWeight = 100.4525F;
            resources.ApplyResources(this.colPrinterName2, "colPrinterName2");
            this.colPrinterName2.Name = "colPrinterName2";
            this.colPrinterName2.ReadOnly = true;
            // 
            // btnClearPrinter
            // 
            resources.ApplyResources(this.btnClearPrinter, "btnClearPrinter");
            this.btnClearPrinter.BackColor = System.Drawing.Color.Transparent;
            this.btnClearPrinter.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearPrinter.FlatAppearance.BorderSize = 0;
            this.btnClearPrinter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearPrinter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearPrinter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearPrinter.Name = "btnClearPrinter";
            this.btnClearPrinter.TabStop = false;
            this.btnClearPrinter.UseVisualStyleBackColor = false;
            this.btnClearPrinter.Click += new System.EventHandler(this.btnClearPrinter_Click);
            // 
            // btnClearGroup
            // 
            resources.ApplyResources(this.btnClearGroup, "btnClearGroup");
            this.btnClearGroup.BackColor = System.Drawing.Color.Transparent;
            this.btnClearGroup.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearGroup.FlatAppearance.BorderSize = 0;
            this.btnClearGroup.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearGroup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearGroup.Name = "btnClearGroup";
            this.btnClearGroup.TabStop = false;
            this.btnClearGroup.UseVisualStyleBackColor = false;
            this.btnClearGroup.Click += new System.EventHandler(this.btnClearGroup_Click);
            // 
            // btnFindPrinter
            // 
            resources.ApplyResources(this.btnFindPrinter, "btnFindPrinter");
            this.btnFindPrinter.BackColor = System.Drawing.Color.Transparent;
            this.btnFindPrinter.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindPrinter.FlatAppearance.BorderSize = 0;
            this.btnFindPrinter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindPrinter.Name = "btnFindPrinter";
            this.btnFindPrinter.UseVisualStyleBackColor = false;
            this.btnFindPrinter.Click += new System.EventHandler(this.btnFindPrinter_Click);
            // 
            // lblPrinterName
            // 
            resources.ApplyResources(this.lblPrinterName, "lblPrinterName");
            this.lblPrinterName.ForeColor = System.Drawing.Color.Black;
            this.lblPrinterName.Name = "lblPrinterName";
            // 
            // txtprintername
            // 
            resources.ApplyResources(this.txtprintername, "txtprintername");
            this.txtprintername.Format = null;
            this.txtprintername.isAllowNegative = false;
            this.txtprintername.isNumeric = false;
            this.txtprintername.Name = "txtprintername";
            this.txtprintername.ReadOnly = true;
            this.txtprintername.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnFindGroup
            // 
            resources.ApplyResources(this.btnFindGroup, "btnFindGroup");
            this.btnFindGroup.BackColor = System.Drawing.Color.Transparent;
            this.btnFindGroup.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindGroup.FlatAppearance.BorderSize = 0;
            this.btnFindGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindGroup.Name = "btnFindGroup";
            this.btnFindGroup.UseVisualStyleBackColor = false;
            this.btnFindGroup.Click += new System.EventHandler(this.btnFindGroup_Click);
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.lblGroupName.ForeColor = System.Drawing.Color.Black;
            this.lblGroupName.Name = "lblGroupName";
            // 
            // txtgroupName
            // 
            resources.ApplyResources(this.txtgroupName, "txtgroupName");
            this.txtgroupName.Format = null;
            this.txtgroupName.isAllowNegative = false;
            this.txtgroupName.isNumeric = false;
            this.txtgroupName.Name = "txtgroupName";
            this.txtgroupName.ReadOnly = true;
            this.txtgroupName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // GroupPrinterMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "GroupPrinterMappingView";
            this.Load += new System.EventHandler(this.GroupPrinterMappingView_Load);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.Button btnFindPrinter;
        private System.Windows.Forms.Label lblPrinterName;
        private Controls.TextBoxEx txtprintername;
        private System.Windows.Forms.Button btnFindGroup;
        private System.Windows.Forms.Label lblGroupName;
        private Controls.TextBoxEx txtgroupName;
        private Controls.SkyGridView dgdetails;
        public System.Windows.Forms.Button btnClearPrinter;
        public System.Windows.Forms.Button btnClearGroup;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Button btnClearPrinter2;
        private System.Windows.Forms.Button btnFindPrinter2;
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtprintername2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrinterName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrinterName2;
    }
}