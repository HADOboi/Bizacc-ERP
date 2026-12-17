using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.Interfaces;
//using atACC.Common;
using System.Globalization;
using atACC.CommonExtensions;
namespace atACCFramework.BaseClasses
{
    public partial class FormBase : Form, IFormBase
    {
        #region PrivateVariables
        public Point downPoint = Point.Empty;
        #endregion

        #region Constructor
        public FormBase()
        {
            if (GlobalFunctions2.LanguageCulture == null)
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions2.LanguageCulture);
            }
            DoubleBuffered = true;
            InitializeComponent();
            if (GlobalFunctions2._oemData != null)
            {
                this.Icon = GlobalFunctions2.byteArrayToImage(GlobalFunctions2._oemData.IConData).ToIcon();
            }
        }
        #endregion

        #region Form Events
        private void FormBase_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Silver, 2),
                          this.DisplayRectangle);  
        }
        private void FormBase_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void FormBase_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void FormBase_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
        #endregion
    }
}
