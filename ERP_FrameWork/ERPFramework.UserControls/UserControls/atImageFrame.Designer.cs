namespace atACCFramework.UserControls
{
    partial class atImageFrame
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(atImageFrame));
            this.picbox = new System.Windows.Forms.PictureBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSeperate1 = new System.Windows.Forms.Button();
            this.btnSeperate2 = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picbox)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // picbox
            // 
            this.picbox.BackColor = System.Drawing.Color.White;
            this.picbox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picbox.BackgroundImage")));
            this.picbox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picbox.Location = new System.Drawing.Point(1, 0);
            this.picbox.Name = "picbox";
            this.picbox.Size = new System.Drawing.Size(120, 120);
            this.picbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox.TabIndex = 0;
            this.picbox.TabStop = false;
            this.picbox.WaitOnLoad = true;
            this.picbox.DragDrop += new System.Windows.Forms.DragEventHandler(this.picbox_DragDrop);
            this.picbox.DragEnter += new System.Windows.Forms.DragEventHandler(this.picbox_DragEnter);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.Transparent;
            this.pnlFooter.Controls.Add(this.btnSeperate1);
            this.pnlFooter.Controls.Add(this.btnSeperate2);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnBrowse);
            this.pnlFooter.Controls.Add(this.btnStart);
            this.pnlFooter.Location = new System.Drawing.Point(1, 123);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(120, 30);
            this.pnlFooter.TabIndex = 1;
            // 
            // btnSeperate1
            // 
            this.btnSeperate1.BackColor = System.Drawing.Color.White;
            this.btnSeperate1.Enabled = false;
            this.btnSeperate1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSeperate1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperate1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperate1.Location = new System.Drawing.Point(74, 7);
            this.btnSeperate1.Name = "btnSeperate1";
            this.btnSeperate1.Size = new System.Drawing.Size(2, 17);
            this.btnSeperate1.TabIndex = 78;
            this.btnSeperate1.UseVisualStyleBackColor = false;
            // 
            // btnSeperate2
            // 
            this.btnSeperate2.BackColor = System.Drawing.Color.White;
            this.btnSeperate2.Enabled = false;
            this.btnSeperate2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSeperate2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperate2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperate2.Location = new System.Drawing.Point(42, 7);
            this.btnSeperate2.Name = "btnSeperate2";
            this.btnSeperate2.Size = new System.Drawing.Size(2, 17);
            this.btnSeperate2.TabIndex = 77;
            this.btnSeperate2.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnClear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Image = ((System.Drawing.Image)(resources.GetObject("btnClear.Image")));
            this.btnClear.Location = new System.Drawing.Point(48, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(21, 23);
            this.btnClear.TabIndex = 1;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.Transparent;
            this.btnBrowse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnBrowse.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnBrowse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Image = ((System.Drawing.Image)(resources.GetObject("btnBrowse.Image")));
            this.btnBrowse.Location = new System.Drawing.Point(15, 3);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(21, 23);
            this.btnBrowse.TabIndex = 0;
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnStart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnStart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Image = ((System.Drawing.Image)(resources.GetObject("btnStart.Image")));
            this.btnStart.Location = new System.Drawing.Point(79, 3);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(21, 23);
            this.btnStart.TabIndex = 2;
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // atImageFrame
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.picbox);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Open Sans", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Transparent;
            this.Name = "atImageFrame";
            this.Size = new System.Drawing.Size(122, 154);
            this.Load += new System.EventHandler(this.atImageFrame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picbox)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picbox;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnSeperate1;
        private System.Windows.Forms.Button btnSeperate2;
    }
}
