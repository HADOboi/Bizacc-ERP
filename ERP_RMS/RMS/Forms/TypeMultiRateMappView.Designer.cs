namespace RMS.Forms
{
    partial class TypeMultiRateMappView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TypeMultiRateMappView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgdetails = new RMS.Controls.SkyGridView();
            this.colmultirate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colkottype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtmultirate = new RMS.Controls.TextBoxEx();
            this.txtkottype = new RMS.Controls.TextBoxEx();
            this.btnClearDineIn = new System.Windows.Forms.Button();
            this.btnkottype = new System.Windows.Forms.Button();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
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
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnUpdate);
            this.pnlFooter.Name = "pnlFooter";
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
            // dgdetails
            // 
            resources.ApplyResources(this.dgdetails, "dgdetails");
            this.dgdetails.AllowUserToAddRows = false;
            this.dgdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colmultirate,
            this.colkottype});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgdetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgdetails.Name = "dgdetails";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgdetails.RowTemplate.Height = 35;
            this.dgdetails.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgdetails_MouseDoubleClick);
            // 
            // colmultirate
            // 
            this.colmultirate.DataPropertyName = "RateName";
            this.colmultirate.FillWeight = 100.2288F;
            resources.ApplyResources(this.colmultirate, "colmultirate");
            this.colmultirate.Name = "colmultirate";
            this.colmultirate.ReadOnly = true;
            // 
            // colkottype
            // 
            this.colkottype.DataPropertyName = "KOTType";
            this.colkottype.FillWeight = 99.77114F;
            resources.ApplyResources(this.colkottype, "colkottype");
            this.colkottype.Name = "colkottype";
            this.colkottype.ReadOnly = true;
            // 
            // txtmultirate
            // 
            resources.ApplyResources(this.txtmultirate, "txtmultirate");
            this.txtmultirate.Format = null;
            this.txtmultirate.isAllowNegative = false;
            this.txtmultirate.isNumeric = false;
            this.txtmultirate.Name = "txtmultirate";
            this.txtmultirate.ReadOnly = true;
            this.txtmultirate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // btnClearDineIn
            // 
            resources.ApplyResources(this.btnClearDineIn, "btnClearDineIn");
            this.btnClearDineIn.BackColor = System.Drawing.Color.Transparent;
            this.btnClearDineIn.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearDineIn.FlatAppearance.BorderSize = 0;
            this.btnClearDineIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearDineIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearDineIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearDineIn.Name = "btnClearDineIn";
            this.btnClearDineIn.TabStop = false;
            this.btnClearDineIn.UseVisualStyleBackColor = false;
            this.btnClearDineIn.Click += new System.EventHandler(this.btnclearkottype_Click);
            // 
            // btnkottype
            // 
            resources.ApplyResources(this.btnkottype, "btnkottype");
            this.btnkottype.BackColor = System.Drawing.Color.Transparent;
            this.btnkottype.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnkottype.FlatAppearance.BorderSize = 0;
            this.btnkottype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnkottype.Name = "btnkottype";
            this.btnkottype.UseVisualStyleBackColor = false;
            this.btnkottype.Click += new System.EventHandler(this.btnkottype_Click);
            // 
            // TypeMultiRateMappView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnClearDineIn);
            this.Controls.Add(this.btnkottype);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.dgdetails);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtmultirate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtkottype);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TypeMultiRateMappView";
            this.Load += new System.EventHandler(this.TypeMultiRateMappView_Load);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private Controls.SkyGridView dgdetails;
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtmultirate;
        private System.Windows.Forms.Label label4;
        private Controls.TextBoxEx txtkottype;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnkottype;
        public System.Windows.Forms.Button btnClearDineIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colmultirate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colkottype;
    }
}