using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Drawing;
using System.Diagnostics;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
    public class TextBoxItemSearch : TextBox
    {
        private string mCue;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, string lp);
        public TextBoxItemSearch()
        {
            this.BorderStyle = BorderStyle.None;
            BorderStyle = System.Windows.Forms.BorderStyle.None;
            //AutoSize = false; //Allows you to change height to have bottom padding            
            Controls.Add(new Label() { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.LightGray });
            this.Invalidate(true);
        }
        [Localizable(true)]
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
        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (GlobalFunctions2.blnShowKeyboardonDoubletap)
            {
                try
                {
                    Process[] oskProcessArray = Process.GetProcessesByName("TabTip");
                    foreach (Process onscreenProcess in oskProcessArray)
                    {
                        onscreenProcess.Kill();
                    }
                    System.Diagnostics.Process.Start(@"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe");
                }
                catch
                {

                }
            }
            if (GlobalFunctions2.blnShowHandwritingonDoubletap)
            {
                try
                {
                    System.Diagnostics.Process.Start(@"C:\Program Files\Common Files\Microsoft Shared\ink\mip.exe");
                }
                catch
                {

                }
            }
        }
    }
}
