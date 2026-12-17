using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Transactions.User_Controls;
using atACC.CRM.Masters;
using atACC.Common.SubForms;

namespace atACC.CRM.Transactions
{
    public partial class frmCheckHistory : FormBase2
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        SqlHelper3 sqlHelper;
        #endregion

        #region Constructor
        public frmCheckHistory(int PartyID,String PartyName)
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            if (PartyName != "")
            {
                txtSupportParty.Text = txtWarrantyParty.Text = PartyName;
                txtSupportParty.Tag = txtWarrantyParty.Tag = PartyID;
            }
            lblSerialNo1.Visible = txtSerialNo1.Visible = Col_WarrantySerialNo1.Visible = GlobalFunctions.blnSerialNumberTracking;
            lblSerialNo2.Visible = txtSerialNo2.Visible = Col_WarrantySerialNo2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            SearchSupportListView();
            SearchWarrantyListView();
            TabCheckHistory.SelectedTab = tabSupport;
        }
        #endregion

        #region Populate Events
        private void SearchSupportListView()
        {
            try
            {
                if (txtSupportParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSupportParty, MessageKeys.MsgPartyMustBeSelected);
                    txtSupportParty.Focus();
                    return;
                }
                DataTable dtSupportSearchResult = new DataTable();
                sqlHelper = new SqlHelper3();
                sqlHelper.SqlParameters = new List<SqlParameter>();
                sqlHelper.SqlParameters.Add(new SqlParameter("PartyID", txtSupportParty.Text.Trim() != "" ? txtSupportParty.Tag.ToInt32() : 0));
                sqlHelper.SqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                sqlHelper.SqlParameters.Add(new SqlParameter("ProductID", txtSupportProduct.Text.Trim() != "" ? txtSupportProduct.Tag.ToInt32() : 0));
                sqlHelper.SqlParameters.Add(new SqlParameter("Remarks", txtSupportRemarks.Text));
                sqlHelper.SPName = "SPCRM_GetSupportList";
                dtSupportSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
                dgSupportDetails.AutoGenerateColumns = false;
                dgSupportDetails.DataSource = null;
                dgSupportDetails.DataSource = dtSupportSearchResult;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SearchWarrantyListView()
        {
            try
            {
                if (txtWarrantyParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtWarrantyParty, MessageKeys.MsgPartyMustBeSelected);
                    txtWarrantyParty.Focus();
                    return;
                }
                DataTable dtWarrantySearchResult = new DataTable();
                sqlHelper = new SqlHelper3();
                sqlHelper.SqlParameters = new List<SqlParameter>();
                sqlHelper.SqlParameters.Add(new SqlParameter("PartyID", txtWarrantyParty.Text.Trim() != "" ? txtWarrantyParty.Tag.ToInt32() : 0));
                sqlHelper.SqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                sqlHelper.SqlParameters.Add(new SqlParameter("ProductID", txtWarrantyProduct.Text.Trim() != "" ? txtWarrantyProduct.Tag.ToInt32() : 0));
                sqlHelper.SqlParameters.Add(new SqlParameter("ServiceID", txtWarrantyService.Text.Trim() != "" ? txtWarrantyService.Tag.ToInt32() : 0));
                sqlHelper.SqlParameters.Add(new SqlParameter("SerialNo1", txtSerialNo1.Text));
                sqlHelper.SqlParameters.Add(new SqlParameter("SerialNo2", txtSerialNo2.Text));
                sqlHelper.SqlParameters.Add(new SqlParameter("ItemNote", txtWarrantyItemNote.Text));
                sqlHelper.SPName = "SPCRM_GetWarrantyList";
                dtWarrantySearchResult = sqlHelper.ExecuteProcedure().Tables[0];
                dgWarrantyDetails.AutoGenerateColumns = false;
                dgWarrantyDetails.DataSource = null;
                dgWarrantyDetails.DataSource = dtWarrantySearchResult;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtSupportParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(txtSupportParty.Text + e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupportParty.Text = frm.SelectedPartyName;
                    txtSupportParty.Tag = frm.SelectedPartyID;
                    txtSupportParty.SelectAll();
                    e.Handled = true;
                    SearchSupportListView();
                }
                else
                {
                    txtSupportParty.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtWarrantyParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(txtWarrantyParty.Text + e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtWarrantyParty.Text = frm.SelectedPartyName;
                    txtWarrantyParty.Tag = frm.SelectedPartyID;
                    txtWarrantyParty.SelectAll();
                    e.Handled = true;
                    SearchWarrantyListView();
                }
                else
                {
                    txtWarrantyParty.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSupportProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ProductSearchView frm = new ProductSearchView(txtSupportProduct.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupportProduct.Text = frm.selectedProductName;
                    txtSupportProduct.Tag = frm.selectedProductID;
                    txtSupportProduct.SelectAll();
                    e.Handled = true;
                    SearchSupportListView();
                }
                else
                {
                    txtSupportProduct.Text = ""; txtSupportProduct.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtWarrantyProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ProductSearchView frm = new ProductSearchView(txtSupportProduct.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupportProduct.Text = frm.selectedProductName;
                    txtSupportProduct.Tag = frm.selectedProductID;
                    txtSupportProduct.SelectAll();
                    e.Handled = true;
                    SearchWarrantyListView();
                }
                else
                {
                    txtSupportProduct.Text = ""; txtSupportProduct.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtWarrantyService_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ServiceSearchView frm = new ServiceSearchView(txtWarrantyService.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtWarrantyService.Text = frm.selectedServiceName;
                    txtWarrantyService.Tag = frm.selectedServiceID;
                    txtWarrantyService.SelectAll();
                    e.Handled = true;
                    SearchWarrantyListView();
                }
                else
                {
                    txtWarrantyService.Text = ""; txtWarrantyService.Tag = null;
                }
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        private void btnSupportShow_Click(object sender, EventArgs e)
        {
            SearchSupportListView();
        }
        private void btnWarrantyShow_Click(object sender, EventArgs e)
        {
            SearchWarrantyListView();
        }
        private void rbtSupport_CheckedChanged(object sender, EventArgs e)
        {
            TabCheckHistory.SelectedTab = tabSupport;
            btnSelected.Location = new Point(rbtSupport.Location.X, btnSelected.Location.Y);
        }
        private void rbtWarranty_CheckedChanged(object sender, EventArgs e)
        {
            TabCheckHistory.SelectedTab = tabWarranty;
            btnSelected.Location = new Point(rbtWarranty.Location.X, btnSelected.Location.Y);
        }
        #endregion
    }
}
