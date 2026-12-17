using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using System.Runtime.InteropServices;
namespace atACCFramework.UserControls
{
    public partial class atUpDown : UserControl
    { 
       #region Events
       public event AtUpDownEventHandler UpClick;
       public event AtUpDownEventHandler DownClick;
       public new event KeyEventHandler KeyDown;
       #endregion

        public atUpDown()
        {
            InitializeComponent();
            btnLock.Enabled = GlobalFunctions2.blnQuickVoucherReview;
            atupdown1.Enabled = GlobalFunctions2.blnQuickVoucherReview;
            if (GlobalFunctions2.blnQuickVoucherReview)
            {
                if (Properties.Settings.Default.Locked)
                {
                    btnLock.BackgroundImage = Properties.Resources.Lock;
					atupdown1.Enabled = false;
                }
                else
                {
                    btnLock.BackgroundImage = Properties.Resources.Unlock;
					atupdown1.Enabled = true;
                }
            }
            else
            {
                btnLock.BackgroundImage = Properties.Resources.Lock;
				atupdown1.Enabled = false;
            }
           
        }
        
       
        #region Public Properties
        public int CurrentID { get { return atupdown1.CurrentID; } }
        public List<UpDownData> DataSource { get { return atupdown1.DataSource; } set { atupdown1.DataSource = value; } }
        public int SelectedIndex { get { return atupdown1.SelectedIndex; } set { atupdown1.SelectedIndex = value; } }
        public DomainUpDown.DomainUpDownItemCollection Items { get { return atupdown1.Items; } }
        public object SelectedItem { get { return atupdown1.SelectedItem; } set { atupdown1.SelectedItem = value; } }
        public new string Text { get { return atupdown1.Text; } set { atupdown1.Text = value; } }
        #endregion


        private bool atupdown1_UpClick(object source)
        {
            
            if (UpClick != null)
            {
                return UpClick(atupdown1);
            }
            else
            {
                return false;
            }
        }

        private bool atupdown1_DownClick(object source)
        {
            if (DownClick != null)
            {
                return DownClick(atupdown1);
            }
            else
            {
                return false;
            }
        }

        private void atupdown1_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (KeyDown != null)
            {
                KeyDown(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.Return && e.Handled == false)
            {
                System.Windows.Forms.SendKeys.Send("{TAB}");
            }
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.Locked)
            {
                Properties.Settings.Default.Locked = false;
                btnLock.BackgroundImage = Properties.Resources.Unlock;
                atupdown1.Enabled = true;
            }
            else
            {
                Properties.Settings.Default.Locked = true;
                btnLock.BackgroundImage = Properties.Resources.Lock;
                atupdown1.Enabled = false;
            }
            Properties.Settings.Default.Save();
        }
    }
}
