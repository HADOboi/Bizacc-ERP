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
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
namespace atACC.ADM.Tools
{
    public partial class SequenceConfugurationView : DialogBase
    {
        #region Private Variable
        atACCContextEntities db;
        List<MasterValue> entTransactionTypes;
        List<MasterValue> entResetOn;
        List<MasterValue> entSequenceEntryTypes;
        List<SequenceConfigurationDTL> entSequenceConfigurationDTLs;
        List<SequenceConfigurationDTL> entSequenceConfigurationDTLsOld;
        SequenceConfigurationHDR entSequenceConfigurationHdr;
        CommonLibClasses objLib;
        
        #endregion

        #region Constructor
        public SequenceConfugurationView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ADM_SequenceConfigurationView;
        }
        #endregion

        #region Private Methods
        private void InitEntities()
        {
            entTransactionTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTTransactionType).OrderBy(x=>x.Name).ToList();
            entResetOn = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SequenceResetTypes).OrderBy(x=>x.Name).ToList();
            entSequenceEntryTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SequenceEntryType).OrderBy(x=>x.Name).ToList();
            entSequenceConfigurationDTLs = new List<SequenceConfigurationDTL>();
            entSequenceConfigurationHdr = new SequenceConfigurationHDR();
            entSequenceConfigurationDTLsOld = new List<SequenceConfigurationDTL>(entSequenceConfigurationDTLs);
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbTransaction, entTransactionTypes, "Name", "id");
            objLib.fnFillCombo(ref cmbResetOn, entResetOn, "Name", "id");
            col_Type.DisplayMember = "Name";
            col_Type.ValueMember = "id";
            col_Type.DataSource = entSequenceEntryTypes;
        }
        private void ClearAll()
        {
            NewRecord = true;
            db = atContext.CreateContext();
            entSequenceConfigurationHdr = new SequenceConfigurationHDR();
            entSequenceConfigurationDTLs = new List<SequenceConfigurationDTL>();
            entSequenceConfigurationDTLsOld = new List<SequenceConfigurationDTL>(entSequenceConfigurationDTLs);
            cmbResetOn.SelectedIndex = -1;
            txtFormat.Text = "";
            txtStartNo.Text = "";
            txtIncrementBy.Text = "";
            chkStatus.Checked = false;
            BindGrid();
        }
        private void ReloadData()
        {
            db = atContext.CreateContext();
            if (cmbTransaction.SelectedValue == null) { return; }
            ClearAll();
            int iTransactionTypeID=cmbTransaction.SelectedValue.ToString().ToInt32();
            entSequenceConfigurationHdr = db.SequenceConfigurationHDRs.Where(x => x.FK_TransactionTypeID == iTransactionTypeID).SingleOrDefault();
            if (entSequenceConfigurationHdr != null)
            {
                NewRecord = false;
                txtStartNo.Text = entSequenceConfigurationHdr.StartNo.ToString();
                txtIncrementBy.Text = entSequenceConfigurationHdr.IncrementBy.ToString();
                txtFormat.Text = entSequenceConfigurationHdr.SequenceFormat;
                chkStatus.Checked = entSequenceConfigurationHdr.Status.toBool();
                cmbResetOn.SelectedValue = entSequenceConfigurationHdr.FK_ResetOn;
                entSequenceConfigurationDTLs = db.SequenceConfigurationDTLs.Where(x => x.FK_SequenceConfigurationHDRID == entSequenceConfigurationHdr.id).OrderBy(x=>x.Priority).ToList();
                entSequenceConfigurationDTLsOld = new List<SequenceConfigurationDTL>(entSequenceConfigurationDTLs);
                BindGrid();
            }
           
          
        }
        private void BindGrid()
        {
            bindDtls.DataSource = null;
            dgDetails.DataSource = null;
            dgDetails.AutoGenerateColumns = false;
            bindDtls.DataSource = entSequenceConfigurationDTLs;
            dgDetails.DataSource = bindDtls;
        }
        #endregion

        #region Form Events
        private void SequenceConfugurationView_atInitialise()
        {
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            InitEntities();
            PopulateCombos();
            BindGrid();
            MinimizeButton.Visible = false;
            MaximizeButton.Visible = false;
        }
        private bool SequenceConfugurationView_atValidate(object source)
        {
            if (cmbTransaction.SelectedValue == null)
            {
                errProvider.SetError(cmbTransaction,MessageKeys.MsgTransactionMustBeSelected); return false;
            }
            if (cmbResetOn.SelectedValue == null)
            {
                errProvider.SetError(cmbResetOn, MessageKeys.MsgResetOnMustBeSelected); return false;
            }
            if (txtStartNo.Text.Trim() == "")
            {
                errProvider.SetError(txtStartNo, MessageKeys.MsgStartNumberMustBeEntered); return false;
            }
            if (txtIncrementBy.Text.Trim() == "")
            {
                errProvider.SetError(txtIncrementBy, MessageKeys.MsgIncrementByMustBeEntered); return false;
            }
            if (entSequenceConfigurationDTLs.Where(x => x.FK_Type != null).ToList().Count <= 0) { errProvider.SetError(cmbTransaction, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
            return true;
        }

        private bool SequenceConfugurationView_atOkClick(object source, OKClickEventArgs e)
        {
            if (NewRecord)
            {
                entSequenceConfigurationHdr = new SequenceConfigurationHDR();
            }
            entSequenceConfigurationHdr.FK_TransactionTypeID = cmbTransaction.SelectedValue.ToString().ToInt32();
            entSequenceConfigurationHdr.FK_ResetOn = cmbResetOn.SelectedValue.ToString().ToInt32();
            entSequenceConfigurationHdr.StartNo = txtStartNo.Text.ToInt32();
            entSequenceConfigurationHdr.IncrementBy = txtIncrementBy.Text.ToInt32();
            entSequenceConfigurationHdr.SequenceFormat = txtFormat.Text;
            entSequenceConfigurationHdr.Status = chkStatus.Checked;
            if (NewRecord)
            {
                db.SequenceConfigurationHDRs.AddObject(entSequenceConfigurationHdr);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entSequenceConfigurationHdr, EntityState.Modified);
            }
            
            #region Removing Deleted Grid Items
            var a1 = entSequenceConfigurationDTLsOld.Select(x => new { id = x.id });
            var a2 = entSequenceConfigurationDTLs.Select(y => new { id = y.id });
            var deletedItems = a1.Except(a2);
            foreach (var deletedItem in deletedItems)
            {
                SequenceConfigurationDTL delItem = entSequenceConfigurationDTLsOld.Where(x => x.id == deletedItem.id).First();
                db.SequenceConfigurationDTLs.DeleteObject(delItem);
                entSequenceConfigurationDTLs.Remove(delItem);
            }
            #endregion
            #region Adding Or Updating DTLs
            int i = 1;
            foreach (SequenceConfigurationDTL sequenceDTL in bindDtls.List)
            {
                if (sequenceDTL.FK_Type != null)
                {
                    sequenceDTL.FK_SequenceConfigurationHDRID = entSequenceConfigurationHdr.id;
                    sequenceDTL.ContextID = iContextID;
                    sequenceDTL.LocationID = GlobalFunctions.LoginLocationID;
                    sequenceDTL.LoginUserID = GlobalFunctions.LoginUserID;
                    sequenceDTL.Priority = i;
                    i++;
                    if (db.SequenceConfigurationDTLs.Where(x => x.id == sequenceDTL.id).ToList().Count == 0)
                    {
                        db.SequenceConfigurationDTLs.AddObject(sequenceDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(sequenceDTL, System.Data.EntityState.Modified);
                    }
                }
            }
            db.SaveChanges();
            cmbTransaction.SelectedIndex = -1;
            ClearAll();
            #endregion

            return true;
        }
        #endregion

        #region Grid Events
        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Value.Name)
            {
                SequenceConfigurationDTL dtl = (SequenceConfigurationDTL)dgDetails.CurrentRow.DataBoundItem;
                if (dtl != null)
                {
                    if (dtl.FK_Type != (int)ENMVSequenceEntryType.String)
                    {
                        e.Cancel = true;
                    }
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
        #endregion

        #region Control Events
        private void cmbTransaction_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadData();
        }
        private void btnUp_Click(object sender, EventArgs e)
        {
            try
            {
                if (bindDtls.Count <= 1) return; // one or zero elements

                int position = bindDtls.Position;
                if (position <= 0) return;  // already at top

                bindDtls.RaiseListChangedEvents = false;

                SequenceConfigurationDTL current = (SequenceConfigurationDTL)bindDtls.Current;
                bindDtls.Remove(current);

                position--;

                bindDtls.Insert(position, current);
                bindDtls.Position = position;

                bindDtls.RaiseListChangedEvents = true;
                bindDtls.ResetBindings(false);
            }
            catch (Exception)
            {

            }

        }
        private void btnDown_Click(object sender, EventArgs e)
        {
            try
            {
                if (bindDtls.Count <= 1) return; // one or zero elements

                int position = bindDtls.Position;
                if (position == bindDtls.Count - 1) return;  // already at bottom

                bindDtls.RaiseListChangedEvents = false;

                SequenceConfigurationDTL current = (SequenceConfigurationDTL)bindDtls.Current;
                bindDtls.Remove(current);

                position++;

                bindDtls.Insert(position, current);
                bindDtls.Position = position;

                bindDtls.RaiseListChangedEvents = true;
                bindDtls.ResetBindings(false);
            }
            catch (Exception) { }

        }
        #endregion
    }

}
