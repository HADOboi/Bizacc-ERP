using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using System.Data.Entity;
using System.Data.Objects.SqlClient;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.HTL.ORM;

namespace atACC.HTL.Transactions.Sub_Forms
{
    public partial class AllocateRoomAndHalls : FormBase
    {
        #region Private Varibales
        atACCHotelEntities dbh;
        CommonLibClasses objLib;
        List<RoomTypes> entRoomTypes;
        List<RoomTypes> entHallTypes;
        public int RoomTypeID; 
        public int NoofRooms;
        public int HallTypeID;
        public int NoOfHalls;
        #endregion

        #region Constructor
        public AllocateRoomAndHalls(int _NoOfRooms,int _NoOfHalls)
        {
            InitializeComponent();
            txtNoOfRooms.Value = _NoOfRooms;
            txtNoOfHalls.Value = _NoOfHalls;
        }
        #endregion

        #region Populate Function
        private void PopulateRoomTypes()
        {
            entRoomTypes = dbh.RoomTypes.Where(x=>x.IsHallType == false ).ToList();
            cmbRoomTypes.DataSource = entRoomTypes;
            cmbRoomTypes.DisplayMember = "Name";
            cmbRoomTypes.ValueMember = "id";

            entHallTypes = dbh.RoomTypes.Where(x => x.IsHallType == true).ToList();
            cmbHallTypes.DataSource = entHallTypes;
            cmbHallTypes.DisplayMember = "Name";
            cmbHallTypes.ValueMember = "id";
        }
        #endregion

        #region Form Events
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void AllocateRoomAndHalls_Load(object sender, EventArgs e)
        {
            try
            {
                dbh = atHotelContext.CreateContext();
                PopulateRoomTypes();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                RoomTypeID = cmbRoomTypes.SelectedValue.ToInt32();
                NoofRooms = txtNoOfRooms.Value.ToInt32();

                HallTypeID = cmbHallTypes.SelectedValue.ToInt32();
                NoOfHalls = txtNoOfHalls.Value.ToInt32();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
