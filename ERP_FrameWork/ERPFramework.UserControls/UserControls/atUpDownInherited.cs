using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using System.Windows.Forms;
using System.Drawing;
using System.Runtime.InteropServices;
namespace atACCFramework.UserControls
{
    public class atUpDownInherited : DomainUpDown
    {
        [DllImport("user32.dll", EntryPoint = "SendMessageA")]
        private static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, object lParam);

        [DllImport("user32")]
        private static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("user32")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        const int WM_ERASEBKGND = 0x14;
        const int WM_PAINT = 0xF;
        const int WM_NC_HITTEST = 0x84;
        const int WM_NC_PAINT = 0x85;
        const int WM_PRINTCLIENT = 0x318;
        const int WM_SETCURSOR = 0x20;
        public atUpDownInherited()
        {
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
        }
        private Pen BorderPen = new Pen(Color.LightGray, 2);
        protected override void WndProc(ref Message m)
        {
            IntPtr hDC = IntPtr.Zero;
            Graphics gdc = null;
            switch (m.Msg)
            {
                case WM_NC_PAINT:
                    hDC = GetWindowDC(m.HWnd);
                    gdc = Graphics.FromHdc(hDC);
                    SendMessage(this.Handle, WM_ERASEBKGND, hDC, 0);
                    SendPrintClientMsg();
                    SendMessage(this.Handle, WM_PAINT, IntPtr.Zero, 0);
                    OverrideControlBorder(gdc);
                    m.Result = (IntPtr)1;	// indicate msg has been processed
                    ReleaseDC(m.HWnd, hDC);
                    gdc.Dispose();
                    break;
                case WM_PAINT:
                    base.WndProc(ref m);
                    hDC = GetWindowDC(m.HWnd);
                    gdc = Graphics.FromHdc(hDC);
                    OverrideControlBorder(gdc);
                    ReleaseDC(m.HWnd, hDC);
                    gdc.Dispose();
                    break;
                /*
                // We don't need this anymore, handle by WM_SETCURSOR
                case WM_NC_HITTEST: 
                    base.WndProc(ref m);
                    if (DroppedDown)
                    {
                        OverrideDropDown(gdc);
                        OverrideControlBorder(gdc);
                    }
                    break;
                */
                case WM_SETCURSOR:
                    base.WndProc(ref m);
                    // The value 3 is discovered by trial on error, and cover all kinds of scenarios
                    // InvalidateSince < 2 wil have problem if the control is not in focus and dropdown is clicked

                    break;
                default:
                    base.WndProc(ref m);
                    break;
            }
        }
        private void SendPrintClientMsg()
        {
            // We send this message for the control to redraw the client area
            Graphics gClient = this.CreateGraphics();
            IntPtr ptrClientDC = gClient.GetHdc();
            SendMessage(this.Handle, WM_PRINTCLIENT, ptrClientDC, 0);
            gClient.ReleaseHdc(ptrClientDC);
            gClient.Dispose();
        }
        private void OverrideControlBorder(Graphics g)
        {
            g.DrawRectangle(new Pen(Color.White, 2), new Rectangle(0, 0, this.Width, this.Height));
            g.DrawLine(BorderPen, new Point(0, this.Height), new Point(this.Width-18, this.Height));
            if (GlobalFunctions2.LanguageCulture == "ar-QA")
            {
                g.DrawLine(BorderPen, new Point(17, this.Height), new Point(this.Width , this.Height));
            }
            else
            {
                g.DrawLine(BorderPen, new Point(0, this.Height), new Point(this.Width - 17, this.Height));
            }
            //if (this.Focused == false || this.Enabled == false)
            //    g.DrawRectangle(BorderPenControl, new Rectangle(0, 0, this.Width, this.Height));
            //else
            //    g.DrawRectangle(BorderPen, new Rectangle(0, 0, this.Width, this.Height));
        }
        protected override void OnLostFocus(System.EventArgs e)
        {
            base.OnLostFocus(e);
            this.Invalidate();
        }
        protected override void OnGotFocus(System.EventArgs e)
        {
            base.OnGotFocus(e);
            this.Invalidate();
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
       #region Events
       public event AtUpDownEventHandler UpClick;
       public event AtUpDownEventHandler DownClick;
       #endregion
       #region Private Methods
       private void ReloadRecords()
       {
           if (this.FindForm() is SearchFormBase2)
           {
               SearchFormBase2 _parent = (SearchFormBase2)this.FindForm();
               if (CurrentID > 0)
               {
                   _parent.ReLoadData(CurrentID);
                   _parent.onPopulate();
                    _parent.AfterOnPopulate();
                    _initialText = Text;
                }
               else if (CurrentID == -1)
               {
                   _parent.NewClick();
               }
           }
           else 
           {
               IPOSView posObj = (IPOSView)this.FindForm();
               if (posObj != null)
               {
                   if (CurrentID > 0)
                   {
                       posObj.ReLoadData(CurrentID);
                        _initialText = Text;
                    }
                   else if (CurrentID == -1)
                   {
                       posObj.ClearAll();
                   }
               }
           }
       }
       #endregion
       #region Override Methods
       protected override void OnKeyPress(KeyPressEventArgs e)
       {
           if (!GlobalFunctions2.blnQuickVoucherReview)
           {
               e.Handled = true;
               return;
           }
           if (Properties.Settings.Default.Locked)
           {
               e.Handled = true;
               return;
               
           }
           base.OnKeyPress(e);
       }
       public override void UpButton()
       {
           if (!GlobalFunctions2.blnQuickVoucherReview)
           {
               return;
           }
           if (Properties.Settings.Default.Locked)
           {
               return;
           }
           int iCurrentIndex = this.SelectedIndex;
           base.UpButton();
           if (UpClick != null)
           {
               UpClick(this);
           }
           if (iCurrentIndex==0)
           {
               if (this.FindForm() is SearchFormBase2)
               {
                   SearchFormBase2 _parent = (SearchFormBase2)this.FindForm();
                   _parent.NewClick();
               }
               else
               {
                    IPOSView posObj = (IPOSView)this.FindForm();
                    if (posObj != null)
                    {
                        posObj.ClearAll();
                        posObj.GetSeqNo("");
                    }
               }
           }
           else
           {
               ReloadRecords();
           }
       }
       public override void DownButton()
       {
           if (!GlobalFunctions2.blnQuickVoucherReview)
           {
               return;
           }
           if (Properties.Settings.Default.Locked)
           {
               return;
           }
           int iCurrentID = CurrentID;
           base.DownButton();
           if (DownClick != null)
           {
               DownClick(this);
           }
           if (iCurrentID == 0)
           {
               if (_DataSource!=null && _DataSource.Count > 0)
               {
                   this.SelectedIndex = 0;
               }
           }
           ReloadRecords();
           
       }
        private string _initialText;
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            _initialText = Text;
        }
        protected override void OnValidating(System.ComponentModel.CancelEventArgs e)
       {
           base.OnValidating(e);
            if (_initialText != Text)
            {
                if (this.FindForm() is SearchFormBase2)
                {
                    SearchFormBase2 _parent = (SearchFormBase2)this.FindForm();
                    _parent.ReLoadData(this.Text);
                }
                else
                {
                    IPOSView posObj = (IPOSView)this.FindForm();
                    if (posObj != null)
                    {
                        posObj.ReLoadData(this.Text);
                    }

                }
            }
       }
       protected override void OnKeyDown(KeyEventArgs e)
       {
           base.OnKeyDown(e);
          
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
       #endregion
       public int CurrentID
       {
           get
           {
               if (_DataSource == null) { return 0; }
               UpDownData _updowndata= _DataSource.Where(x => x.Value == this.Text).FirstOrDefault();
               if (_updowndata != null)
               {
                   return _updowndata.id;
               }
               else
               {
                   return 0;
               }
           }
       }
       List<UpDownData> _DataSource;
       public List<UpDownData> DataSource
       {
           get
           {
               return _DataSource;
           }
           set
           {
               _DataSource = value;
               this.Items.Clear();
               if (_DataSource == null) { return; }
               foreach (string str in _DataSource.Select(x=>x.Value))
               {
                   this.Items.Add(str);
               }
           }
       }
    }
}
