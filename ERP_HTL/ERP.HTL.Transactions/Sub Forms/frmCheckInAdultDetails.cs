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
    public partial class frmCheckInAdultDetails : FormBase
    {
        #region Constructor
        public frmCheckInAdultDetails()
        {
            InitializeComponent();
            objLib = new CommonLibClasses();
            dbh = atHotelContext.CreateContext();
        }
        public frmCheckInAdultDetails(List<CheckInAdultDetails> _entCheckInAdultDetails,int _Adults,int _Child,bool _IsCheckIn,int? _CheckInDTLID)
        {
            InitializeComponent();
            objLib = new CommonLibClasses();
            dbh = atHotelContext.CreateContext();
            _entCheckInAdultDetails.RemoveAll(x => x.Name == null);
            entCheckInAdultDetails = _entCheckInAdultDetails;
            IsCheckIn = _IsCheckIn;
            CheckInDTLID = _CheckInDTLID.ToInt32();
            lblAdultValue.Text = _Adults.ToString2();
            lblChildValue.Text = _Child.ToString2();
            PopulateGridCombos();
            BindGrid();
        }
        #endregion

        #region Private Variables
        List<CheckInAdultDetails> entCheckInAdultDetails;
        List<MasterValue> entGender;
        List<MasterValue> entProofTypes;
        atACCHotelEntities dbh;
        CommonLibClasses objLib;
        int Adult, Child, CheckInDTLID;
        bool IsCheckIn;
        #endregion

        #region Populate Events
        private void PopulateGridCombos()
        {
            try
            {
                entGender = dbh.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.Gender).ToList();
                Col_Gender.DisplayMember = "Description";
                Col_Gender.ValueMember = "id";
                Col_Gender.DataSource = entGender;

                entProofTypes = dbh.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ProofTypes).ToList();
                Col_ProofType.DisplayMember = "Description";
                Col_ProofType.ValueMember = "id";
                Col_ProofType.DataSource = entProofTypes;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindGrid()
        {
            try
            {
               
                dgDetails.DataSource = null;
                bindCheckInAdultDetails.DataSource = null;
                dgDetails.AutoGenerateColumns = false;
                bindCheckInAdultDetails.DataSource = entCheckInAdultDetails;
                dgDetails.DataSource = bindCheckInAdultDetails;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                row.Cells[Col_SlNo.Name].Value = i; 
                i = i + 1;
            }
        }
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (!bindCheckInAdultDetails.AllowNew) { return; }
            dgDetails.CurrentRow.Cells[Col_SlNo.Name].Value = dgDetails.CurrentRow.Cells[Col_SlNo.Name].RowIndex + 1;
        }
        private bool Validation()
        {
            try
            {
                if ((dgDetails.Rows.Count - 1) > lblAdultValue.Text.ToDecimal())
                {
                    atMessageBox.Show(MessageKeys.MsgEnteredAdultsIsGreaterThanNumberOfAdults);
                    return false;
                }
                foreach (DataGridViewRow dgRow in dgDetails.Rows) 
                {
                    dgRow.ErrorText = "";
                    CheckInAdultDetails _CheckInAdultDetails = (CheckInAdultDetails)dgRow.DataBoundItem;
                    if (_CheckInAdultDetails != null)
                    {
                        if (_CheckInAdultDetails.FK_ProofType != null && _CheckInAdultDetails.ProofNumber == null)
                        {
                            dgRow.ErrorText = MessageKeys.MsgProofNumberMustBeEntered;
                            dgDetails.CurrentCell = dgRow.Cells[Col_ProofNumber.Name];
                            return false;
                        }
                        if (_CheckInAdultDetails.FK_ProofType == null && _CheckInAdultDetails.ProofNumber != null)
                        {
                            dgRow.ErrorText = MessageKeys.MsgProofTypeMustBeChosen;
                            dgDetails.CurrentCell = dgRow.Cells[Col_ProofType.Name]; 
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Grid Events
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
        }
        #endregion

        #region Form Events
        private void frmCheckInAdultDetails_Load(object sender, EventArgs e)
        {
            LoadFullSerialNo();
            RoomShift _roomshift = dbh.RoomShifts.Where(x => x.FK_FromGroupCheckInDTLID == CheckInDTLID).SingleOrDefault();
            if (_roomshift != null)
            {
                pnlMain.Enabled = false;
                lblCheckOutStatus.Text = MessageKeys.MsgRoomShifted;
                lblCheckOutStatus.Visible = true;
            }
            else
            {
                lblCheckOutStatus.Text = "";
                lblCheckOutStatus.Visible = false;
            }
        }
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
        private void btnOK_Click(object sender, EventArgs e)
        {
             try
             {
                 dgDetails.EndEdit();
                 if (!Validation()) { return; }
                 foreach (CheckInAdultDetails CheckInAdultDetail in entCheckInAdultDetails)
                 {
                     CheckInAdultDetail.IsCheckIn = IsCheckIn;
                     if (IsCheckIn == false)
                     {
                         CheckInAdultDetail.FK_GroupCheckInDTLID = CheckInDTLID;
                     }
                 }
                 this.DialogResult = DialogResult.OK;
             }
             catch (Exception ex)
             {
                 ExceptionManager.Publish(ex);
                 atMessageBox.Show(ex, ENOperation.OK);
             }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion
    }
}
