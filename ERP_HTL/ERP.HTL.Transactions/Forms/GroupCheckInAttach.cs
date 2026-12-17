using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.HTL.ORM;
using atACC.CommonExtensions;
using System.Data.SqlClient;
using atACC.HTL.Masters;
using System.IO;
using System.Net.Mail;
using atACC.HTL.Transactions.Sub_Forms;

namespace atACC.HTL.Transactions
{
    public partial class GroupCheckInAttach : FormBase
    {
        #region Private Variables
        public int SelectedID { get; set; }
        public string SelectedVNo { get; set; }
        #endregion

        #region Constructor
        public GroupCheckInAttach()
        {
            InitializeComponent();
            PopulateGrid();
        }
        #endregion

        #region Private Methods
        private void PopulateGrid()
        {
            atACCHotelEntities dbh = atHotelContext.CreateContext();
            dgDetails.DataSource = (from gc in dbh.GroupCheckIns
                                    join g in dbh.Guests on gc.FK_GuestID equals g.id
                                    select new
                                    {
                                        gc.id,
                                        gc.VoucherDate,
                                        gc.VoucherNo,
                                        Guest = g.Name,
                                        gc.ArrivalDate,
                                        gc.DepartureDate,
                                        gc.NoofDays
                                    }).ToList();
        }
        #endregion

        #region Form Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgDetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if(dgDetails.SelectedRows.Count > 0)
            {
                SelectedID = dgDetails.SelectedRows[0].Cells[col_ID.Name].Value.ToInt32();
                SelectedVNo = dgDetails.SelectedRows[0].Cells[col_VoucherNo.Name].Value.ToString2();
                this.DialogResult = DialogResult.OK;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            dgDetails_MouseDoubleClick(null, null);
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion
    }
}
