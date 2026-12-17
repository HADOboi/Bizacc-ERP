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
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.HTL.ORM;
using System.Data.SqlClient;
using atACC.HTL.Masters;
using atACC.HTL.Masters.Classes;

namespace atACC.HTL.Masters
{
    public partial class UserAccessRights : DialogBase
    {
        #region Constructor
        public UserAccessRights()
        {
            InitializeComponent();
            objLib = new CommonLibClasses();
            dbh = atHotelContext.CreateContext();
        }
        #endregion

        #region Private Variables
        List<HTL_LoginUser> entLoginUsers;
        List<UserAccessStatusRight> entOldUserAccessStatusRights;
        List<UserAccessStatusRight> entUserAccessStatusRights;
        List<RoomStatus> entRoomStatus;
        List<MasterValue> entTransactionType;
        UserAccessStatusRight entUserAccessStatusRight;
        atACCHotelEntities dbh;
        CommonLibClasses objLib;
        int entUser;
        #endregion

        #region Populate Events
        private void PopulateCombos()
        {
            entLoginUsers = dbh.HTL_LoginUsers.Where(x => x.id != 2 && x.id != 3).ToList();
            objLib.fnFillCombo(ref cmbUsers,entLoginUsers,"UserName","id");
        }
        private void PopulateGridCombos()
        {
            try
            {
                entRoomStatus = dbh.RoomStatus.Where(x => x.id == 1 || x.id == 6 || x.id == 7).ToList();
                Col_Status.DisplayMember = "Name";
                Col_Status.ValueMember = "id";
                Col_Status.DataSource = entRoomStatus;

                BindGrid();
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
                bindStatusAccessRights.DataSource = null;
                dgDetails.AutoGenerateColumns = false;
                bindStatusAccessRights.DataSource = entUserAccessStatusRights;
                dgDetails.DataSource = bindStatusAccessRights;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void UserAccessRights_atInitialise()
        {
            objLib = new CommonLibClasses();
            dbh = atHotelContext.CreateContext();
            MaximizeButton.Visible = false;
            MinimizeButton.Visible = false;
            PopulateCombos();
            PopulateGridCombos();
        }
        private void cmbUsers_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                entUser = cmbUsers.SelectedValue.ToInt32();
                entUserAccessStatusRights = dbh.UserAccessStatusRights.Where(x => x.FK_UserID == entUser).ToList();
                if (entUserAccessStatusRights == null)
                {
                    entUserAccessStatusRights = new List<UserAccessStatusRight>();
                }
                entOldUserAccessStatusRights = new List<UserAccessStatusRight>(entUserAccessStatusRights);
                BindGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool UserAccessRights_atValidate(object source)
        {

            try
            {
                 if (entUserAccessStatusRights.Where(x => x.FK_RoomStatusID != null).ToList().Count <= 0) 
                 {
                     atMessageBox.Show(MessageKeys.MsgAtleastOneOptionMustBeSelected); 
                     dgDetails.Focus(); 
                     return false; 
                 }
                 var grpResult = (from sp in entUserAccessStatusRights
                                 where (sp.FK_RoomStatusID ?? 0) != null
                                 group sp by new
                                 {
                                     sp.FK_RoomStatusID
                                 } into result
                                 select new
                                 {
                                     result.Key.FK_RoomStatusID,
                                     result.ToList().Count
                                 }).ToList();
                var Result2 = grpResult.Where(x => x.Count > 1).FirstOrDefault();
                if (Result2 != null)
                {
                    atMessageBox.Show(MessageKeys.MsgDuplicateValuesNotAllowed);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool UserAccessRights_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                int iSelectedUser = cmbUsers.SelectedValue.ToInt32();
                int TransactionType = (int)ENMVMTTransactionType.HTL_HouseKeeping;

                #region Delete
                var p1 = entOldUserAccessStatusRights.Select(x => new { id = x.id });
                var p2 = entUserAccessStatusRights.Select(x => new { id = x.id });
                var deletedAccessRights = p1.Except(p2);
                foreach (var deletedItem in deletedAccessRights)
                {
                    UserAccessStatusRight delIt = entOldUserAccessStatusRights.Where(x => x.id == deletedItem.id).First();
                    dbh.UserAccessStatusRights.DeleteObject(delIt);
                }
                #endregion

                #region Save
                foreach (UserAccessStatusRight entUserAccessStatusRight in entUserAccessStatusRights) 
                {
                    entUserAccessStatusRight.LoginUserID = GlobalFunctions.LoginUserID;
                    entUserAccessStatusRight.LocationID = GlobalFunctions.LoginLocationID;
                    entUserAccessStatusRight.FK_TransactionTypeID = TransactionType;
                    entUserAccessStatusRight.FK_UserID = iSelectedUser;
                    if (dbh.UserAccessStatusRights.Where(x => x.id == entUserAccessStatusRight.id).ToList().Count == 0)
                    {
                        dbh.UserAccessStatusRights.AddObject(entUserAccessStatusRight);
                    }
                    else
                    {
                        dbh.ObjectStateManager.ChangeObjectState(entUserAccessStatusRight, System.Data.EntityState.Modified);
                    }
                }
                #endregion

                dbh.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
                return false;
            }
        }
        private void UserAccessRights_atCancelClick(object source, CancelClickEventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion

    }
}
