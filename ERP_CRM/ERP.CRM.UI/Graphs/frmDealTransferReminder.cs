using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
using atACC.Common.Classes;
using atACC.CRM.ORM;

namespace atACC.CRM.UI.Graphs
{
    public partial class frmDealTransferReminder : UserControl
    {
        #region Public Variable
        public int DealTransferID { set; get; }
        public string DealName { set { lblDealName.Text = value; } }
        public string Customer { set { lblCustomer.Text = value; } }
        public string FromEmployee { set { lblFromEmployee.Text = value; } }
        public string ToEmployee { set { lblToEmployee.Text = value; } }
        public string TransferingReason { set { lblReason.Text = value; } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmDealTransferReminder()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealTransfer, DealTransferID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                atACCContextEntities3 dbCRM = atContext3.CreateContext();
                DealTransferNotification entDealTransferNotification = dbCRM.DealTransferNotifications.Where(x => x.FK_DealTransferID == DealTransferID).SingleOrDefault();
                dbCRM.DeleteObject(entDealTransferNotification);
                dbCRM.SaveChanges();
                RemoveReminder(null, null);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
