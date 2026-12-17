namespace atACCFramework.UserControls
{
    partial class ImageViewer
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
            this.label2 = new System.Windows.Forms.Label();
            this.skyPanel2 = new System.Windows.Forms.Panel();
            this.picImage = new System.Windows.Forms.PictureBox();
            this.skyPanel1 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnZoom = new System.Windows.Forms.Button();
            this.btnCenter = new System.Windows.Forms.Button();
            this.btnTile = new System.Windows.Forms.Button();
            this.btnStretch = new System.Windows.Forms.Button();
            this.btnOriginal = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.skyPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(2);
            this.label2.Size = new System.Drawing.Size(762, 26);
            this.label2.TabIndex = 33;
            this.label2.Text = "Image Viewer";
            // 
            // skyPanel2
            // 
            this.skyPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel2.Controls.Add(this.picImage);
            this.skyPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.skyPanel2.Location = new System.Drawing.Point(0, 64);
            this.skyPanel2.Name = "skyPanel2";
            this.skyPanel2.Size = new System.Drawing.Size(762, 383);
            this.skyPanel2.TabIndex = 34;
            // 
            // picImage
            // 
            this.picImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picImage.Location = new System.Drawing.Point(0, 0);
            this.picImage.Name = "picImage";
            this.picImage.Size = new System.Drawing.Size(760, 381);
            this.picImage.TabIndex = 0;
            this.picImage.TabStop = false;
            // 
            // skyPanel1
            // 
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnSave);
            this.skyPanel1.Controls.Add(this.btnClose);
            this.skyPanel1.Controls.Add(this.btnZoom);
            this.skyPanel1.Controls.Add(this.btnCenter);
            this.skyPanel1.Controls.Add(this.btnTile);
            this.skyPanel1.Controls.Add(this.btnStretch);
            this.skyPanel1.Controls.Add(this.btnOriginal);
            this.skyPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.skyPanel1.Location = new System.Drawing.Point(0, 26);
            this.skyPanel1.Name = "skyPanel1";
            this.skyPanel1.Size = new System.Drawing.Size(762, 38);
            this.skyPanel1.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(677, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(77, 29);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnZoom
            // 
            this.btnZoom.Location = new System.Drawing.Point(356, 6);
            this.btnZoom.Name = "btnZoom";
            this.btnZoom.Size = new System.Drawing.Size(80, 25);
            this.btnZoom.TabIndex = 4;
            this.btnZoom.Text = "Zoom";
            this.btnZoom.UseVisualStyleBackColor = true;
            this.btnZoom.Click += new System.EventHandler(this.btnZoom_Click);
            // 
            // btnCenter
            // 
            this.btnCenter.Location = new System.Drawing.Point(270, 6);
            this.btnCenter.Name = "btnCenter";
            this.btnCenter.Size = new System.Drawing.Size(80, 25);
            this.btnCenter.TabIndex = 3;
            this.btnCenter.Text = "Center";
            this.btnCenter.UseVisualStyleBackColor = true;
            this.btnCenter.Click += new System.EventHandler(this.btnCenter_Click);
            // 
            // btnTile
            // 
            this.btnTile.Location = new System.Drawing.Point(184, 6);
            this.btnTile.Name = "btnTile";
            this.btnTile.Size = new System.Drawing.Size(80, 25);
            this.btnTile.TabIndex = 2;
            this.btnTile.Text = "Tile";
            this.btnTile.UseVisualStyleBackColor = true;
            this.btnTile.Click += new System.EventHandler(this.btnTile_Click);
            // 
            // btnStretch
            // 
            this.btnStretch.Location = new System.Drawing.Point(98, 6);
            this.btnStretch.Name = "btnStretch";
            this.btnStretch.Size = new System.Drawing.Size(80, 25);
            this.btnStretch.TabIndex = 1;
            this.btnStretch.Text = "Stretch";
            this.btnStretch.UseVisualStyleBackColor = true;
            this.btnStretch.Click += new System.EventHandler(this.btnStretch_Click);
            // 
            // btnOriginal
            // 
            this.btnOriginal.Location = new System.Drawing.Point(12, 6);
            this.btnOriginal.Name = "btnOriginal";
            this.btnOriginal.Size = new System.Drawing.Size(80, 25);
            this.btnOriginal.TabIndex = 0;
            this.btnOriginal.Text = "Original";
            this.btnOriginal.UseVisualStyleBackColor = true;
            this.btnOriginal.Click += new System.EventHandler(this.btnOriginal_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(458, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 25);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ImageViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(762, 447);
            this.Controls.Add(this.skyPanel2);
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ImageViewer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ImageViewer";
            this.skyPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel skyPanel1;
        private System.Windows.Forms.Button btnStretch;
        private System.Windows.Forms.Button btnOriginal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel skyPanel2;
        private System.Windows.Forms.Button btnZoom;
        private System.Windows.Forms.Button btnCenter;
        private System.Windows.Forms.Button btnTile;
        private System.Windows.Forms.Button btnClose;
        public System.Windows.Forms.PictureBox picImage;
        private System.Windows.Forms.Button btnSave;
    }
}