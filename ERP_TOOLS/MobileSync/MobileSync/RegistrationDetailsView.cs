using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LocalORM;
using atACC.CommonExtensions;
namespace MobileSync
{
    public partial class RegistrationDetailsView : Form
    {
        public Point downPoint = Point.Empty;
        public RegistrationDetailsView()
        {
            InitializeComponent();
            List<MobileRegistration> entMobileRegistrations;
            using(SettingsDbEntities sdb=new SettingsDbEntities())
            {
                entMobileRegistrations = sdb.MobileRegistrations.OrderByDescending(x => x.SubscriptionEndDays).ToList();
                dgRegDetails.AutoGenerateColumns = false;
                dgRegDetails.DataSource = entMobileRegistrations;
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void pnlMain_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }

        private void pnlMain_MouseMove(object sender, MouseEventArgs e)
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

        
        private void pnlMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
    }
}
