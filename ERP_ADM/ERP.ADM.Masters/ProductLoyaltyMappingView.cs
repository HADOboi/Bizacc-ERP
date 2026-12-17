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
using System.Data.Objects;
namespace atACC.ADM.Masters
{
    public partial class ProductLoyaltyMappingView : FormBase
    {
        #region Constructor
        public ProductLoyaltyMappingView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        List<ProductGroup> entProductGroup;
        List<LoyaltyProgramHDR> entLoyaltyProgramHDRs;
        List<LoyaltyProductMapping> entLoyaltyProductMappings;
        List<LoyaltyProductMapping> entLoyaltyProductMappingsOld;
        atACCContextEntities db;
        #endregion

        #region Populate Event
        private void fnPopulateEntities()
        {
            try
            {
                entProductGroup = db.ProductGroups.OrderBy(x => x.Name).ToList();
                entLoyaltyProgramHDRs = db.LoyaltyProgramHDRs.OrderBy(x => x.Name).ToList();
                entLoyaltyProductMappings = new List<LoyaltyProductMapping>();
                entLoyaltyProductMappingsOld = new List<LoyaltyProductMapping>();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnPopulateCombos()
        {
            try
            {
                cmbGroup.DisplayMember = "Name";
                cmbGroup.ValueMember = "id";
                cmbGroup.DataSource = entProductGroup;

                colLoyaltyProgram.DisplayMember = "Name";
                colLoyaltyProgram.ValueMember = "id";
                colLoyaltyProgram.DataSource = entLoyaltyProgramHDRs;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrid()
        {
            try
            {
                dgDetail.AutoGenerateColumns = false;
                dgDetail.DataSource = null;
                bindLoyaltyMapp.DataSource = null;
                bindLoyaltyMapp.DataSource = entLoyaltyProductMappings;
                dgDetail.DataSource = bindLoyaltyMapp;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnShowRecord()
        {
            try
            {
                if (cmbGroup.SelectedIndex == -1) { return; }
                if (cmbGroup.SelectedValue == null) { return; }
                int iGroupID = cmbGroup.SelectedValue.ToInt32();
                db = atContext.CreateContext();
                entLoyaltyProductMappings = db.LoyaltyProductMappings.Where(x => x.FK_GroupID == iGroupID).ToList();
                entLoyaltyProductMappingsOld = new List<LoyaltyProductMapping>(entLoyaltyProductMappings);
                fnBindGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void ProductLoyaltyMappingView_Load(object sender, EventArgs e)
        {
            try
            {
                fnPopulateEntities();
                fnPopulateCombos();
                fnBindGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fnShowRecord();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateNewLoyaltyProgram_Click(object sender, EventArgs e)
        {
            LoyaltyProgramView frm = new LoyaltyProgramView(true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.SelectedLoyaltyProgramHDR != null)
                {
                    entLoyaltyProgramHDRs.Add(frm.SelectedLoyaltyProgramHDR);
                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbGroup.SelectedIndex == -1) { errPrvdr.SetError(cmbGroup, MessageKeys.MsgGroupNameMustBeChoosen); return; }
                if (cmbGroup.SelectedValue == null) { errPrvdr.SetError(cmbGroup, MessageKeys.MsgGroupNameMustBeChoosen); return; }
                int iGroupID = cmbGroup.SelectedValue.ToInt32();
                foreach (DataGridViewRow drow in dgDetail.Rows)
                {
                    drow.ErrorText = "";
                    LoyaltyProductMapping mappValid = (LoyaltyProductMapping)drow.DataBoundItem;
                    if (mappValid != null && entLoyaltyProductMappings.Where(x => x.FK_LoyaltyProgramHDRID == mappValid.id).ToList().Count > 1)
                    {
                        drow.ErrorText = MessageKeys.MsgDuplicateLoyaltyProgramNotBeAllowed;
                        return;
                    }
                }
                #region Removing Deleted Grid Items
                var a1 = entLoyaltyProductMappingsOld.Select(x => new { id = x.id });
                var a2 = entLoyaltyProductMappings.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    LoyaltyProductMapping delItem = entLoyaltyProductMappingsOld.Where(x => x.id == deletedItem.id).First();
                    db.LoyaltyProductMappings.DeleteObject(delItem);
                    entLoyaltyProductMappings.Remove(delItem);
                }
                #endregion
                foreach (LoyaltyProductMapping mapp in bindLoyaltyMapp.List)
                {
                    mapp.FK_GroupID = iGroupID;
                    if (db.LoyaltyProductMappings.Where(x => x.id == mapp.id).ToList().Count == 0)
                    {
                        db.LoyaltyProductMappings.AddObject(mapp);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(mapp, System.Data.EntityState.Modified);
                    }
                }
                db.SaveChanges();
                atMessageBox.Show(MessageKeys.MsgSettingsApplied);
                fnShowRecord();
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbGroup.SelectedIndex == -1) { errPrvdr.SetError(cmbGroup, MessageKeys.MsgGroupNameMustBeChoosen); return; }
                if (cmbGroup.SelectedValue == null) { errPrvdr.SetError(cmbGroup, MessageKeys.MsgGroupNameMustBeChoosen); return; }


                if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteMappings, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                int iGroupID = cmbGroup.SelectedValue.ToInt32();
                db = atContext.CreateContext();
                foreach (LoyaltyProductMapping mapp in db.LoyaltyProductMappings.Where(x => x.FK_GroupID == iGroupID).ToList())
                {
                    db.DeleteObject(mapp);
                }
                db.SaveChanges();
                entLoyaltyProductMappings = db.LoyaltyProductMappings.Where(x => x.FK_GroupID == iGroupID).ToList();
                fnBindGrid();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void lblProductGroup_Click(object sender, EventArgs e)
        {

        }
        private void lblMandatory1_Click(object sender, EventArgs e)
        {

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
