
namespace RMS.Forms
{
    partial class ProductGroupModifierView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductGroupModifierView));
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btncancel = new System.Windows.Forms.Button();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtproductgroup = new RMS.Controls.TextBoxEx();
            this.btnFindProductgroup = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtmodifier = new RMS.Controls.TextBoxEx();
            this.label2 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.pnlFooter.SuspendLayout();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Controls.Add(this.btncancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 171);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(571, 60);
            this.pnlFooter.TabIndex = 147;
            // 
            // btncancel
            // 
            this.btncancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btncancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btncancel.FlatAppearance.BorderSize = 0;
            this.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncancel.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btncancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btncancel.Image = ((System.Drawing.Image)(resources.GetObject("btncancel.Image")));
            this.btncancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btncancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btncancel.Location = new System.Drawing.Point(442, 5);
            this.btncancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(120, 51);
            this.btncancel.TabIndex = 1;
            this.btncancel.Text = "  Close";
            this.btncancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btncancel.UseVisualStyleBackColor = false;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // pnlheader
            // 
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlheader.Location = new System.Drawing.Point(0, 0);
            this.pnlheader.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.pnlheader.Name = "pnlheader";
            this.pnlheader.Size = new System.Drawing.Size(571, 45);
            this.pnlheader.TabIndex = 146;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(7, 3);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 42);
            this.pictureBox1.TabIndex = 135;
            this.pictureBox1.TabStop = false;
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold);
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbluser.Location = new System.Drawing.Point(59, 12);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(246, 26);
            this.lbluser.TabIndex = 133;
            this.lbluser.Text = "Product Group Modifiers";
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
            this.btnClose.Location = new System.Drawing.Point(527, 1);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(43, 43);
            this.btnClose.TabIndex = 132;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtproductgroup
            // 
            this.txtproductgroup.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.txtproductgroup.Format = null;
            this.txtproductgroup.isAllowNegative = false;
            this.txtproductgroup.isNumeric = false;
            this.txtproductgroup.Location = new System.Drawing.Point(141, 64);
            this.txtproductgroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtproductgroup.Name = "txtproductgroup";
            this.txtproductgroup.ReadOnly = true;
            this.txtproductgroup.Size = new System.Drawing.Size(360, 28);
            this.txtproductgroup.TabIndex = 149;
            this.txtproductgroup.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnFindProductgroup
            // 
            this.btnFindProductgroup.BackColor = System.Drawing.Color.Transparent;
            this.btnFindProductgroup.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindProductgroup.FlatAppearance.BorderSize = 0;
            this.btnFindProductgroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindProductgroup.Font = new System.Drawing.Font("Open Sans SemiBold", 24F, System.Drawing.FontStyle.Bold);
            this.btnFindProductgroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindProductgroup.Image = ((System.Drawing.Image)(resources.GetObject("btnFindProductgroup.Image")));
            this.btnFindProductgroup.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnFindProductgroup.Location = new System.Drawing.Point(511, 58);
            this.btnFindProductgroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFindProductgroup.Name = "btnFindProductgroup";
            this.btnFindProductgroup.Size = new System.Drawing.Size(50, 40);
            this.btnFindProductgroup.TabIndex = 150;
            this.btnFindProductgroup.UseVisualStyleBackColor = false;
            this.btnFindProductgroup.Click += new System.EventHandler(this.btnFindProductgroup_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(16, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 20);
            this.label1.TabIndex = 151;
            this.label1.Text = "Product Group :";
            // 
            // txtmodifier
            // 
            this.txtmodifier.BackColor = System.Drawing.Color.White;
            this.txtmodifier.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.txtmodifier.Format = null;
            this.txtmodifier.isAllowNegative = false;
            this.txtmodifier.isNumeric = false;
            this.txtmodifier.Location = new System.Drawing.Point(141, 106);
            this.txtmodifier.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmodifier.Name = "txtmodifier";
            this.txtmodifier.Size = new System.Drawing.Size(360, 28);
            this.txtmodifier.TabIndex = 161;
            this.txtmodifier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(59, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 20);
            this.label2.TabIndex = 162;
            this.label2.Text = "Modifier :";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Image = ((System.Drawing.Image)(resources.GetObject("btnOK.Image")));
            this.btnOK.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(316, 5);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(120, 51);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "&Add";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // ProductGroupModifierView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(571, 231);
            this.Controls.Add(this.txtmodifier);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtproductgroup);
            this.Controls.Add(this.btnFindProductgroup);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ProductGroupModifierView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProductGroupModifierView";
            this.pnlFooter.ResumeLayout(false);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private Controls.TextBoxEx txtproductgroup;
        private System.Windows.Forms.Button btnFindProductgroup;
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtmodifier;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnOK;
    }
}