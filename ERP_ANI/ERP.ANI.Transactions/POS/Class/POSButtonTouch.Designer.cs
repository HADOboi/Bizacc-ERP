namespace atACC.ANI.Transactions
{
    partial class POSButtonTouch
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
            this.lblproduct = new System.Windows.Forms.Label();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblproduct
            // 
            this.lblproduct.BackColor = System.Drawing.Color.Transparent;
            this.lblproduct.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblproduct.Font = new System.Drawing.Font("Open Sans SemiBold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproduct.Location = new System.Drawing.Point(0, 110);
            this.lblproduct.Name = "lblproduct";
            this.lblproduct.Size = new System.Drawing.Size(150, 40);
            this.lblproduct.TabIndex = 1;
            this.lblproduct.Text = "--";
            this.lblproduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblproduct.Click += new System.EventHandler(this.lblproduct_Click);
            // 
            // pnlImage
            // 
            this.pnlImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlImage.Location = new System.Drawing.Point(0, 0);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(150, 110);
            this.pnlImage.TabIndex = 2;
            this.pnlImage.Click += new System.EventHandler(this.lblproduct_Click);
            // 
            // POSButtonTouch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Controls.Add(this.pnlImage);
            this.Controls.Add(this.lblproduct);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "POSButtonTouch";
            this.Load += new System.EventHandler(this.POSButtonTouch_Load);
            this.Click += new System.EventHandler(this.POSButtonTouch_Click);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.POSButtonTouch_Paint);
            this.MouseHover += new System.EventHandler(this.POSButtonTouch_MouseHover);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblproduct;
        private System.Windows.Forms.Panel pnlImage;
    }
}
