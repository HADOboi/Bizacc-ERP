using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
using atACCFramework.BaseClasses;
using atACCORM;
namespace atACC.ANI.Transactions
{
    public partial class SelectSlabView : FormBase
    {
        #region Private Variable
        List<Slab> entSlabs;
        List<MasterValue> entSlabTypes;
        atACCContextEntities db;
        
        #endregion

        #region Constructor
        public SelectSlabView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Public Properties
        public int SelectedSlabTypeID { get; set; }
        public int? SelectedSlabID { get; set; }
        #endregion

        #region Private Methods
        private void PopulateSlabTypes()
        {
            MasterValue mv;
            entSlabTypes = new List<MasterValue>();
            if (GlobalFunctions.blnAddnlTax)
            {
                mv = db.MasterValues.Where(x => x.id ==(int)ENMVMTSlabType.AdditionalTax).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnSlabDiscount)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnExiseDuty)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.ExciseDuty).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnGST)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.GST).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnTax1)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnTax2)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnTax3)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            if (GlobalFunctions.blnVAT)
            {
                mv = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.VAT).SingleOrDefault();
                entSlabTypes.Add(mv);
            }
            cmbSlabType.DisplayMember = "Name";
            cmbSlabType.ValueMember = "id";
            cmbSlabType.DataSource = entSlabTypes;
        }
        #endregion

        #region Form Events
        private void SelectSlabView_Load(object sender, EventArgs e)
        {
            PopulateSlabTypes();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cmbSlabType.SelectedValue == null || cmbSlabType.SelectedIndex == -1)
            {
                errPvdr.SetError(cmbSlabType, MessageKeys.MsgSlabTypeMustBeSelected);
                return;
            }
            if (cmbSlab.SelectedValue == null || cmbSlab.SelectedIndex == -1)
            {
                errPvdr.SetError(cmbSlabType, MessageKeys.MsgSlabMustBeSelected);
                return;
            }
            SelectedSlabTypeID = cmbSlabType.SelectedValue.ToInt32();
            if (cmbSlab.SelectedValue.ToInt32() == 0)
            {
                SelectedSlabID = null;
            }
            else
            {
                SelectedSlabID = cmbSlab.SelectedValue.ToInt32();
            }
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void cmbSlabType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSlabType.SelectedValue == null || cmbSlabType.SelectedIndex == -1) { return; }
            int iSlabTypeID = cmbSlabType.SelectedValue.ToInt32();
            entSlabs = db.Slabs.Where(x=>x.FK_MasterValueSlabType==iSlabTypeID).OrderBy(x => x.Name).ToList();
            Slab slab = new Slab();
            slab.Name = "NONE";
            slab.id = 0;
            entSlabs.Add(slab);
            cmbSlab.DisplayMember = "Name";
            cmbSlab.ValueMember = "id";
            cmbSlab.DataSource = entSlabs; 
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
        #endregion
    }
}
