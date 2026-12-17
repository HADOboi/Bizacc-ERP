using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace RMS.Controls
{
    public partial class POSButtonTouch : UserControl
    {
        public PictureBox picimg;
        public Label lblproduct;

        public event EventHandler Clicked;
        public int RoundedRadius { get; set; }
        public override string Text
        {
            get { return lblproduct.Text; }
            set { lblproduct.Text = value; }
        }
        private GraphicsPath GetRoundPath(RectangleF Rect, int radius)
        {
            float r2 = radius / 2f;
            GraphicsPath GraphPath = new GraphicsPath();
            GraphPath.AddArc(Rect.X, Rect.Y, radius, radius, 180, 90);
            GraphPath.AddLine(Rect.X + r2, Rect.Y, Rect.Width - r2, Rect.Y);
            GraphPath.AddArc(Rect.X + Rect.Width - radius, Rect.Y, radius, radius, 270, 90);
            GraphPath.AddLine(Rect.Width, Rect.Y + r2, Rect.Width, Rect.Height - r2);
            GraphPath.AddArc(Rect.X + Rect.Width - radius,
                             Rect.Y + Rect.Height - radius, radius, radius, 0, 90);
            GraphPath.AddLine(Rect.Width - r2, Rect.Height, Rect.X + r2, Rect.Height);
            GraphPath.AddArc(Rect.X, Rect.Y + Rect.Height - radius, radius, radius, 90, 90);
            GraphPath.AddLine(Rect.X, Rect.Height - r2, Rect.X, Rect.Y + r2);
            GraphPath.CloseFigure();
            return GraphPath;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (RoundedRadius == 0) { return; }
            RectangleF Rect = new RectangleF(0, 0, this.Width, this.Height);
            using (GraphicsPath GraphPath = GetRoundPath(Rect, RoundedRadius))
            {
                this.Region = new Region(GraphPath);
                using (Pen pen = new Pen(Color.CadetBlue, 1.75f))
                {
                    pen.Alignment = PenAlignment.Inset;
                    e.Graphics.DrawPath(pen, GraphPath);
                }
            }
        }
        public POSButtonTouch()
        {
            InitializeComponent();
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

        }
        private void POSButtonTouch_Load(object sender, EventArgs e)
        {

        }
        private void POSButtonTouch_Click(object sender, EventArgs e)
        {
            if (Clicked != null)
            {
                Clicked(sender, e);
            }

            
        }

        private void lblproduct_Click(object sender, EventArgs e)
        {

        }

        private void POSButtonTouch_MouseHover(object sender, EventArgs e)
        {


        }

        private void InitializeComponent()
        {
            this.lblproduct = new System.Windows.Forms.Label();
            this.picimg = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picimg)).BeginInit();
            this.SuspendLayout();
            // 
            // lblproduct
            // 
            this.lblproduct.BackColor = System.Drawing.Color.Transparent;
            this.lblproduct.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblproduct.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproduct.Location = new System.Drawing.Point(0, 86);
            this.lblproduct.Margin = new System.Windows.Forms.Padding(0);
            this.lblproduct.Name = "lblproduct";
            this.lblproduct.Size = new System.Drawing.Size(135, 29);
            this.lblproduct.TabIndex = 2;
            this.lblproduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblproduct.Click += new System.EventHandler(this.lblproduct_Click_1);
            // 
            // picimg
            // 
            this.picimg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picimg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picimg.Location = new System.Drawing.Point(0, 0);
            this.picimg.Name = "picimg";
            this.picimg.Size = new System.Drawing.Size(135, 83);
            this.picimg.TabIndex = 3;
            this.picimg.TabStop = false;
            this.picimg.Click += new System.EventHandler(this.picimg_Click);
            // 
            // POSButtonTouch
            // 
            this.Controls.Add(this.picimg);
            this.Controls.Add(this.lblproduct);
            this.Name = "POSButtonTouch";
            this.Size = new System.Drawing.Size(135, 115);
            this.Click += new System.EventHandler(this.POSButtonTouch_Click_1);
            ((System.ComponentModel.ISupportInitialize)(this.picimg)).EndInit();
            this.ResumeLayout(false);

        }

        private void picimg_Click(object sender, EventArgs e)
        {
            if (Clicked != null)
            {
                Clicked(sender, e);
            }
        }

        private void POSButtonTouch_Click_1(object sender, EventArgs e)
        {
            if (Clicked != null)
            {
                Clicked(sender, e);
            }
        }

        private void lblproduct_Click_1(object sender, EventArgs e)
        {
            if (Clicked != null)
            {
                Clicked(sender, e);
            }
        }
    }
}
