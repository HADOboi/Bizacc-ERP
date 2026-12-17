using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace atACCFramework.UserControls
{
    public class atLabel : System.Windows.Forms.Label
    {
        public bool RequiredField { get; set; }
        public bool Editable { get; set; }
        public bool Edited { get; set; }
        public delegate void EditCompletedEventHandler(atLabel source);
        public event EditCompletedEventHandler EditCompleted;
        #region Override Methods
        protected override void InitLayout()
        {
            //base.Font = new Font("Open Sans", base.Font.Size);
            base.InitLayout();
        }
        protected override void OnMouseDoubleClick(System.Windows.Forms.MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (Editable)
            {
                System.Windows.Forms.TextBox txt = new System.Windows.Forms.TextBox();
                txt.Text = this.Text;
                txt.Location = this.Location;
                txt.Size = this.Size;
                txt.Font = this.Font;
                txt.RightToLeft = this.RightToLeft;
                txt.TextAlign = GetTextAlign(this.TextAlign);
                txt.LostFocus -= new EventHandler(txt_LostFocus);
                txt.LostFocus += new EventHandler(txt_LostFocus);
                txt.KeyDown -= new System.Windows.Forms.KeyEventHandler(txt_KeyDown);
                txt.KeyDown += new System.Windows.Forms.KeyEventHandler(txt_KeyDown);
                this.Parent.Controls.Add(txt);
                this.Visible = false;
                txt.Focus();
            }
        }

        void txt_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if(e.KeyCode == System.Windows.Forms.Keys.Enter)
                System.Windows.Forms.SendKeys.Send("{Tab}");
        }

        

        void txt_LostFocus(object sender, EventArgs e)
        {
            SetCaption((System.Windows.Forms.TextBox)sender);

        }
        #endregion
        private void SetCaption(System.Windows.Forms.TextBox txt)
        {
            this.Edited = true;
            this.Text = txt.Text;
            txt.Visible = false;
            this.Visible = true;

            if (EditCompleted != null) EditCompleted(this);
        }
        private System.Windows.Forms.HorizontalAlignment GetTextAlign(ContentAlignment lblAlign)
        {
            switch (lblAlign)
            { 
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                case ContentAlignment.TopRight:
                    return System.Windows.Forms.HorizontalAlignment.Right;
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                case ContentAlignment.TopLeft:
                    return System.Windows.Forms.HorizontalAlignment.Left;
                default:
                    return System.Windows.Forms.HorizontalAlignment.Center;
            }
        }
    }


}
