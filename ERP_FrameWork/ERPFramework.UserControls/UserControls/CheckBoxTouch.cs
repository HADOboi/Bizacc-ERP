using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace atACCFramework.UserControls
{
    public class CheckBoxTouch : CheckBox
    {
        public CheckBoxTouch()
        {
           
        }
        #region Override Methods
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
        protected override void OnMouseDown(MouseEventArgs e)
        {
            this.Focus();
            base.OnMouseDown(e);
        }
        protected override void OnPaint(PaintEventArgs pevent)
        {
            if (this.AutoSize)
            {
                base.OnPaint(pevent);
            }
            else
            {
                pevent.Graphics.FillRectangle(new SolidBrush(this.BackColor), this.ClientRectangle);
                int contentHeight = this.Height - (this.Padding.Top + this.Padding.Bottom);
                Rectangle radioRectangle = new Rectangle(new Point(this.Padding.Left, this.Padding.Top), new Size(contentHeight, contentHeight));
                ControlPaint.DrawCheckBox(pevent.Graphics,
                    radioRectangle,
                    (this.FlatStyle == FlatStyle.Flat ? ButtonState.Flat : ButtonState.Normal) | (this.Checked ? ButtonState.Checked : ButtonState.Normal));
                StringFormat stringFormat = new StringFormat();
                stringFormat.LineAlignment = (int)(this.TextAlign & (ContentAlignment.MiddleCenter | ContentAlignment.MiddleLeft | ContentAlignment.MiddleRight)) != 0 ? StringAlignment.Center : (int)(this.TextAlign & (ContentAlignment.TopCenter | ContentAlignment.TopLeft | ContentAlignment.TopRight)) != 0 ? StringAlignment.Near : StringAlignment.Far;
                stringFormat.Alignment = (int)(this.TextAlign & (ContentAlignment.MiddleCenter | ContentAlignment.TopCenter | ContentAlignment.BottomCenter)) != 0 ? StringAlignment.Center : (int)(this.TextAlign & (ContentAlignment.BottomLeft | ContentAlignment.TopLeft | ContentAlignment.MiddleLeft)) != 0 ? StringAlignment.Near : StringAlignment.Far;
                stringFormat.HotkeyPrefix = this.UseMnemonic ? (this.ShowKeyboardCues ? System.Drawing.Text.HotkeyPrefix.Show : System.Drawing.Text.HotkeyPrefix.Hide) : System.Drawing.Text.HotkeyPrefix.None;
                pevent.Graphics.DrawString(this.Text,
                    this.Font,
                    new SolidBrush(this.ForeColor),
                    new RectangleF(contentHeight, this.Padding.Top, this.Width - contentHeight - this.Padding.Left - this.Padding.Right, contentHeight),
                    stringFormat);
            }
        }
        #endregion
    }
}
