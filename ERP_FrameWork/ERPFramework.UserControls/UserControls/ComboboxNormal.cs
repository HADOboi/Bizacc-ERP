using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace atACCFramework.UserControls
{
    public class ComboBoxNormal : ComboBox
    {
        public ComboBoxNormal()
        {
           
        }

        #region Override Methods
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Handled == false)
            {
                if (e.KeyCode == Keys.Return)
                {
                    SendKeys.Send("{TAB}");
                }
                else if (e.KeyCode == Keys.F12)
                {
                    ShowList();
                    e.Handled = true;
                }
            }
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            this.BackColor = Color.FromArgb(204, 205, 249);
        }
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            this.BackColor = Color.White;
        }
        protected override void OnSelectedValueChanged(EventArgs e)
        {
            if (this.ValueMember == "")
                return;
            base.OnSelectedValueChanged(e);
        }
        protected override Control.ControlCollection CreateControlsInstance()
        {
            this.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            return base.CreateControlsInstance();
        }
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
        //protected override void WndProc(ref Message m)
        //{
        //     const int WM_PAINT = 0xF;
        //     int buttonWidth = SystemInformation.HorizontalScrollBarArrowWidth;
        //     base.WndProc(ref m);
        //     if(m.Msg == WM_PAINT)
        //     {
        //         using(var g = Graphics.FromHwnd(Handle))
        //         {
        //             using(var p = new Pen(this.ForeColor))
        //             {
        //                 g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        //                 //g.DrawLine(p, Width - buttonWidth, 0, Width - buttonWidth, Height);
        //             }	
        //         }
        //     }
        // }

        #endregion
        #region Private Methods
        private void ShowList()
        {
            frmListComboItems frmList = new frmListComboItems((IEnumerable<Object>)this.DataSource, this.DisplayMember, this.ValueMember);
            if (frmList.ShowDialog() == DialogResult.OK)
            {
                this.SelectedValue = frmList.SelectedItem.GetPropValue(this.ValueMember);
            }

        }
        #endregion
    }
}
