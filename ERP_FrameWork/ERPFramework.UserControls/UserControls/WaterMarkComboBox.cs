using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using System.Runtime.InteropServices;

namespace atACCFramework.UserControls.UserControls
{
    public partial class WaterMarkComboBox : ComboBox
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, string lp);

        [Localizable(true)]
        private string mCue;

        public string WaterMark
        {
            get { return mCue; }
            set { mCue = value; updateCue(); }
        }
        private void updateCue()
        {
            if (this.IsHandleCreated && mCue != null)
            {
                SendMessage(this.Handle, 0x1501, (IntPtr)1, mCue);
            }
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            updateCue();
        }

        Label lblLine;
        public WaterMarkComboBox()
        {
            this.FlatStyle = FlatStyle.Flat;

            SetStyle(ControlStyles.SupportsTransparentBackColor |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;

            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                lblLine = new Label()
                {
                    Height = 1
                    ,
                    Dock = DockStyle.None
                    ,
                    Left = this.Left + 20
                    ,
                    Top = this.Height - 2
                    ,
                    Width = this.Width
                    ,
                    BackColor = Color.LightGray
                };
            }
            else
            {
                lblLine = new Label()
                {
                    Height = 1
                    ,
                    Dock = DockStyle.None
                    ,
                    Left = this.Left
                    ,
                    Top = this.Height - 2
                    ,
                    Width = this.Width - 20
                    ,
                    BackColor = Color.LightGray
                };
            }
            Controls.Add(lblLine);
            this.Invalidate(true);
        }

        #region Override Methods
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            lblLine.Width = this.Width - 20;
            lblLine.Top = this.Height - 2;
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
            base.Font = new Font("Open Sans", this.Font.Size);
            return base.CreateControlsInstance();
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
