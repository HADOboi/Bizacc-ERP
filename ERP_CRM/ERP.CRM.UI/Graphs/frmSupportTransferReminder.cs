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
    public partial class frmSupportTransferReminder : UserControl
    {
        #region Public Variable
        public int SupportTransferID { set; get; }
        public string Customer { set { lblCustomer.Text = value; } }
        public string TokenNumber { set { lblTokenNumber.Text = value; } }
        public string FromEmployee { set { lblFromEmployee.Text = value; } }
        public string ToEmployee { set { lblToEmployee.Text = value; } }
        public string TransferingReason { set { lblReason.Text = value; } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmSupportTransferReminder()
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
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportTransfer, SupportTransferID);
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
                SupportTransferNotification entSupportTransferNotification = dbCRM.SupportTransferNotifications.Where(x => x.FK_SupportTransferID == SupportTransferID).SingleOrDefault();
                dbCRM.DeleteObject(entSupportTransferNotification);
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
