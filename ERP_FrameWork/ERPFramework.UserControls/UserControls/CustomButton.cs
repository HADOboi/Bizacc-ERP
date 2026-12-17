using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace atACCFramework.UserControls
{
    [DefaultEvent("Click")]
    public class CustomButton : Panel
    {
        //private Image _DisabledImage;
        //private Image _InImage;
        //private Image _Image;

        private Color _DisabledColor = SystemColors.InactiveBorder ;
        private Color _InColor = SystemColors.Desktop ;
        private Color _Color = SystemColors.Highlight ;


        private bool _Disabled;

        private bool _SelectTypeButton;
        private bool _Selected;
        string _Text = "";

        //public Image DisabledImage
        //{
        //    get
        //    {
        //        return _DisabledImage;
        //    }
        //    set
        //    {
        //        _DisabledImage = value;
        //        if (_Disabled)
        //            SetBackground(_DisabledImage);
        //            //this.BackgroundImage = new Bitmap(_DisabledImage);
        //    }

        //}
        //public Image InImage
        //{
        //    get
        //    {
        //        return _InImage;
        //    }
        //    set
        //    {
        //        _InImage = value;

        //    }
        //}
        //public Image Image
        //{
        //    get
        //    {
        //        return _Image;
        //    }
        //    set
        //    {
        //        _Image = value;
        //        if (!_Disabled)
        //            SetBackground(_Image);
        //            //this.BackgroundImage =  new Bitmap( _Image);
        //    }
        //}

        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        public Color DisabledColor
        {
            get
            {
                return _DisabledColor;
            }
            set
            {
                _DisabledColor = value;
                if (_Disabled)
                    SetBackColor(_DisabledColor);
                //this.BackgroundImage = new Bitmap(_DisabledImage);
            }

        }
        public Color InColor
        {
            get
            {
                return _InColor ;
            }
            set
            {
                _InColor = value;

            }
        }
        public Color Color
        {
            get
            {
                return _Color;
            }
            set
            {
                _Color = value;
                if (!_Disabled)
                    SetBackColor(_Color);
                //this.BackgroundImage =  new Bitmap( _Image);
            }
        }

        public ContentAlignment TextAlign
        {
            get;
            set;
        }
        public ContentAlignment IconAlign
        {
            get;
            set;
        }
        public Image Icon
        {
            get;
            set;
        }
        public int TextAdjestmentHeight
        {
            get;
            set;
        }
        public int IconAdjestmentHeight
        {
            get;
            set;
        }
        public bool Disabled
        {
            get
            {
                return _Disabled;
            }
            set
            {
                _Disabled = value;
                if (!_Disabled)
                {
                    SetBackColor(_Color);
                }
                else
                {
                    SetBackColor(_DisabledColor);
                }
                    //if (_Image != null)
                    //{
                    //    SetBackground(_Image);
                       
                    //}
                    ////this.BackgroundImage = new Bitmap(_Image);
                    //else
                    //{
                    //    SetBackground(_DisabledImage);
                    //    SetBackColor(_DisabledColor );
                    //}
                        //this.BackgroundImage = new Bitmap(_DisabledImage);

                //  this.Enabled =! _Disabled;
            }
        }
        public bool SelectTypeButton
        {
            get
            {
                return _SelectTypeButton;
            }
            set
            {
                _SelectTypeButton = value;
                if (!_Disabled)
                {
                    //SetBackground(_Image);
                    SetBackColor(_Color);
                }
                //this.BackgroundImage = new Bitmap(_Image);
                else
                {
                    //SetBackground(_DisabledImage);
                    SetBackColor(_DisabledColor);
                }
                    //this.BackgroundImage = new Bitmap(_DisabledImage);
            }
        }
        public bool AllowMultiSelect
        {
            get;
            set;
        }
        public bool Selected
        {
            get
            {
                return _Selected;
            }
            set
            {
                _Selected = value;
                if (!_Selected)
                {
                    //SetBackground(_Image);
                    SetBackColor(_Color);
                }
                //this.BackgroundImage = new Bitmap(_Image);
                else
                {
                    //SetBackground(_InImage);
                    SetBackColor(_InColor );
                }
                    //this.BackgroundImage = new Bitmap(_InImage);
                if (value)
                {
                    if (_SelectTypeButton && !AllowMultiSelect)
                    {
                        var t = this.Parent.Controls.OfType<CustomButton>().AsEnumerable<CustomButton>();
                        foreach (CustomButton item in t)
                        {
                            if (item == this) continue;
                            item.Selected = false;
                        }
                    }
                }
            }
        }
        [Browsable(true)]
        public override string Text
        {
            get
            {
                return _Text;
            }
            set
            {
                _Text = value;
            }
        }


        public CustomButton()
        {
            this.AllowMultiSelect = false;
            this.TextAdjestmentHeight = 0;
            this.IconAdjestmentHeight = 0;
            this.IconAlign = ContentAlignment.MiddleCenter;
            this.TextAlign = ContentAlignment.MiddleCenter;
            //   this.DisabledImage =  global::Controls.Resource.Glassnew;


            _Selected = false;
            _SelectTypeButton = false;
           // this.SetStyle(ControlStyles.UseTextForAccessibility | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);


            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
       ControlStyles.ResizeRedraw | ControlStyles.Selectable |
       ControlStyles.SupportsTransparentBackColor | ControlStyles.UserMouse |
       ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;


            _Disabled = false;
           
            this.Cursor = Cursors.Hand;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.BackColor = Color.Transparent;
            _Text = "";


            this.BackgroundImage = null;
        }


        private Image _CurrentIMage;
        private Color _CurrentColor = SystemColors.Highlight;
        private void SetBackground( Image img)
        {
            if (img != null)
            {
                _CurrentIMage = img;
                this.Invalidate();               
            }
        }

        private void SetBackColor(Color Color)
        {
            if (Color != null)
            {
                _CurrentColor = Color;
                this.Invalidate();
            }
        }
        public void PerformClick()
        {

            this.OnClick(EventArgs.Empty);

        }
        protected override void OnMouseEnter(EventArgs e)
        {
            //if (!_Disabled)
            //    this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            base.OnMouseEnter(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (!_Disabled && e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (!_SelectTypeButton)
                {
                    //SetBackground(_Image);
                    SetBackColor(_InColor );
                    //this.BackgroundImage = new Bitmap(_Image);
                    // this.BorderStyle = System.Windows.Forms.BorderStyle.None;
                }
                else
                {
                    if (!_Selected)
                    {
                        //SetBackground(_Image);
                        SetBackColor(_Color);
                        //this.BackgroundImage = new Bitmap(_Image);
                        //   this.BorderStyle = System.Windows.Forms.BorderStyle.None;
                    }
                    else
                    {
                        //SetBackground(_InImage);
                        SetBackColor(_InColor);
                        //this.BackgroundImage = new Bitmap(_InImage);
                    }
                }

                if (_SelectTypeButton && !AllowMultiSelect)
                {
                    var t = this.Parent.Controls.OfType<CustomButton>().AsEnumerable<CustomButton>();
                    foreach (CustomButton item in t)
                    {
                        if (item == this) continue;
                        item.Selected = false;
                    }
                }
            }
            base.OnMouseUp(e);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!_Disabled && e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                _Selected = !_Selected;
                //SetBackground(_InImage);
                SetBackColor(_InColor );
                //this.BackgroundImage = new Bitmap(_InImage);
                
                // this.BorderStyle = System.Windows.Forms.BorderStyle.None;
            }
            base.OnMouseDown(e);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            if (!_Disabled)
            {
                if (!_SelectTypeButton)
                {
                    //SetBackground(_Image);
                    SetBackColor(_Color);
                    //this.BackgroundImage = new Bitmap(_Image);
                    //   this.BorderStyle = System.Windows.Forms.BorderStyle.None;
                }
                else
                {
                    if (!_Selected)
                    {
                        //SetBackground(_Image);
                        SetBackColor(_Color);
                        //this.BackgroundImage = new Bitmap(_Image);
                        //  this.BorderStyle = System.Windows.Forms.BorderStyle.None;
                    }
                }
            }
            base.OnMouseLeave(e);
        }
        protected override void OnClick(EventArgs e)
        {
            if (!_Disabled)
            {

                base.OnClick(e);
            }

        }


        public static GraphicsPath CreateRoundRectPath(Rectangle rect, Size size)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddLine(rect.Left, rect.Top, rect.Right, rect.Top);
            gp.AddLine(rect.Right, rect.Top, rect.Right, rect.Bottom);
            gp.AddLine(rect.Right, rect.Bottom, rect.Left, rect.Bottom);
            gp.AddLine(rect.Left, rect.Bottom - size.Height / 2, rect.Left, rect.Top + size.Height / 2);
            gp.AddArc(rect.Left, rect.Top, size.Width, size.Height, 180, 90);
            return gp;
        }

        public static GraphicsPath CreateRoundRectPath(System.Windows.Forms.AnchorStyles Style, Rectangle rect, Size size)
        {
            GraphicsPath gp = new GraphicsPath();

            gp.AddLine(rect.Left + size.Width / 2, rect.Top, rect.Right - size.Width / 2, rect.Top);
            gp.AddArc(rect.Right - size.Width, rect.Top, size.Width, size.Height, 270, 90);

            gp.AddLine(rect.Right, rect.Top + size.Height / 2, rect.Right, rect.Bottom - size.Width / 2);
            gp.AddArc(rect.Right - size.Width, rect.Bottom - size.Height, size.Width, size.Height, 0, 90);

            gp.AddLine(rect.Right - size.Width / 2, rect.Bottom, rect.Left + size.Width / 2, rect.Bottom);
            gp.AddArc(rect.Left, rect.Bottom - size.Height, size.Width, size.Height, 90, 90);

            gp.AddLine(rect.Left, rect.Bottom - size.Height / 2, rect.Left, rect.Top + size.Height / 2);
            gp.AddArc(rect.Left, rect.Top, size.Width, size.Height, 180, 90);

            return gp;
        }


        public static Color Darkenen(Color inColor, double inAmount)
        {
            return Color.FromArgb(
              inColor.A,
              (int)Math.Min(255, inColor.R - 255 / inAmount),
              (int)Math.Min(255, inColor.G - 255 / inAmount),
              (int)Math.Min(255, inColor.B - 255 / inAmount));
        }

        public static Color Lighten(Color inColor, double inAmount)
        {
            return Color.FromArgb(
              inColor.A,
              (int)Math.Min(255, inColor.R + 255 * inAmount),
              (int)Math.Min(255, inColor.G + 255 * inAmount),
              (int)Math.Min(255, inColor.B + 255 * inAmount));
        }

        private void DrawBorder(Graphics g)
        {
            Rectangle Recct = new Rectangle(this.ClientRectangle.X, this.ClientRectangle.Y, this.ClientRectangle.Width-1 , this.ClientRectangle.Height-1 );
            GraphicsPath path = CreateRoundRectPath(AnchorStyles.None, Recct, new Size(40, 40));
            path = new GraphicsPath();
            path.AddRectangle(Recct);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // LinearGradientBrush Br = new LinearGradientBrush(this.ClientRectangle, Color.Black ,Color.Black, LinearGradientMode.Vertical);

            // Br.WrapMode = WrapMode.TileFlipXY;
            //g.DrawPath(SystemPens.Highlight, path);
            Pen p = new Pen(Lighten(_CurrentColor , .6));

            g.DrawPath(p, path);
        }


        private void DrawButton(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            # region Draw Button
            GraphicsPath path = CreateRoundRectPath(AnchorStyles.Left | AnchorStyles.Top, this.ClientRectangle , new Size(40, 40));
            path = new GraphicsPath();
            path.AddRectangle(new Rectangle(this.ClientRectangle.X, this.ClientRectangle.Y, this.ClientRectangle.Width - 1, this.ClientRectangle.Height - 1));
            LinearGradientBrush Br = new LinearGradientBrush(this.ClientRectangle, _CurrentColor, Lighten(_CurrentColor, .6), LinearGradientMode.Vertical);
            Br.WrapMode = WrapMode.TileFlipXY;
            //e.Graphics.FillRectangle(Br, this.ClientRectangle);
            g.FillPath(Br, path);

           
            #endregion
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            DrawButton(e.Graphics);
            DrawBorder(e.Graphics);
            //if (_CurrentIMage != null)
            //    DrawBackground(e.Graphics);
            if (this.Text != string.Empty)
                DrawText(e.Graphics);
            if (this.Icon != null)
            {

                try
                {
                    DrawImage(e.Graphics); // DrawIcon(e.Graphics);
                }
                catch
                {

                }
            }

            base.OnPaint(e);
        }
        private void DrawBackground(Graphics g)
        {


            try
            {

                g.DrawImage(_CurrentIMage, this.ClientRectangle);
            }
            catch (Exception)
            {

            }
            
        }
        private void DrawIcon(Graphics g)
        {
            Graphics graphics = g;
            graphics.DrawImage(this.Icon, new Rectangle(5, 5, this.ClientRectangle.Width - 10, this.ClientRectangle.Height - 10 - IconAdjestmentHeight));
        }

        private void DrawImage(Graphics g)
        {
            float finalWidth = (float)this.ClientRectangle.Width / 2;
            float finalHeight = (float)this.ClientRectangle.Height / 2;
            float x = 0;
            float y = 0;
            switch (this.IconAlign)
            {
                case ContentAlignment.TopLeft:
                    break;
                case ContentAlignment.TopCenter:
                    x = (this.ClientRectangle.Width - finalWidth) / 2;
                    break;
                case ContentAlignment.TopRight:
                    x = (this.ClientRectangle.Width - finalWidth);
                    break;
                case ContentAlignment.MiddleLeft:
                    y = (this.ClientRectangle.Height - finalHeight) / 2;
                    break;
                case ContentAlignment.MiddleCenter:
                    y = (this.ClientRectangle.Height - finalHeight) / 2;
                    x = (this.ClientRectangle.Width - finalWidth) / 2;
                    break;
                case ContentAlignment.MiddleRight:
                    y = (this.ClientRectangle.Height - finalHeight) / 2;
                    x = (this.ClientRectangle.Width - finalWidth);
                    break;
                case ContentAlignment.BottomLeft:
                    y = (this.ClientRectangle.Height - finalHeight);
                    break;
                case ContentAlignment.BottomCenter:
                    y = (this.ClientRectangle.Height - finalHeight);
                    x = (this.ClientRectangle.Width - finalWidth) / 2;
                    break;
                case ContentAlignment.BottomRight:
                    y = (this.ClientRectangle.Height - finalHeight);
                    x = (this.ClientRectangle.Width - finalWidth);
                    break;
            }



            System.Drawing.Rectangle destRect = new Rectangle((int)x + this.IconAdjestmentHeight, (int)y + this.IconAdjestmentHeight, (int)finalWidth, (int)finalHeight);
            System.Drawing.Rectangle srcRect = new Rectangle(0, 0, this.Icon.Width, this.Icon.Height);
            g.DrawImage(this.Icon, destRect, srcRect, GraphicsUnit.Pixel);
        }
        private void DrawText(Graphics g)
        {
            Graphics graphics = g;


            Brush _TextBrush = new SolidBrush(this.ForeColor);




            StringFormat frmat = new StringFormat();
            Int32 lNum = (Int32)Math.Log((Double)this.TextAlign, 2);
            frmat.LineAlignment = (StringAlignment)(lNum / 4);
            frmat.Alignment = (StringAlignment)(lNum % 4);
            graphics.DrawString(_Text, this.Font, _TextBrush, new Rectangle(TextAdjestmentHeight / 2, TextAdjestmentHeight / 2, this.ClientRectangle.Width - TextAdjestmentHeight, this.ClientRectangle.Height - TextAdjestmentHeight), frmat);



        }

    }
}


