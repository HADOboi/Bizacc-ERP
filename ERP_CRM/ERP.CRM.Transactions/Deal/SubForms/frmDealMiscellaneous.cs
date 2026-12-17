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

namespace atACC.CRM.Transactions
{
    public partial class frmDealMiscellaneous : FormBase2
    {
        #region Private Variables
        DealAdditionalHDR entDealAdditionalHDR;
        #endregion

        #region Constructor
        public frmDealMiscellaneous(ref DealAdditionalHDR _entDealAdditionalHDR)
        {
            InitializeComponent();
            entDealAdditionalHDR = _entDealAdditionalHDR;
            LoadData();
        }
        #endregion

        #region Populate Events
        private void LoadData()
        {
            try
            {
                txtRemarks.Text = entDealAdditionalHDR.Remarks;
                txtNote1.Text = entDealAdditionalHDR.Note1;
                txtNote2.Text = entDealAdditionalHDR.Note2;
                txtNote3.Text = entDealAdditionalHDR.Note3;
                txtNote4.Text = entDealAdditionalHDR.Note4;
                txtNote5.Text = entDealAdditionalHDR.Note5;
                atDocument1.ImageData = entDealAdditionalHDR.Attachment1;
                atDocument2.ImageData = entDealAdditionalHDR.Attachment2;
                atDocument3.ImageData = entDealAdditionalHDR.Attachment3;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SaveData()
        {
            try
            {
                entDealAdditionalHDR.Remarks = txtRemarks.Text;
                entDealAdditionalHDR.Note1 = txtNote1.Text;
                entDealAdditionalHDR.Note2 = txtNote2.Text;
                entDealAdditionalHDR.Note3 = txtNote3.Text;
                entDealAdditionalHDR.Note4 = txtNote4.Text;
                entDealAdditionalHDR.Note5 = txtNote5.Text;
                entDealAdditionalHDR.Attachment1 = atDocument1.ImageData;
                entDealAdditionalHDR.Attachment2 = atDocument2.ImageData;
                entDealAdditionalHDR.Attachment3 = atDocument3.ImageData;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                SaveData();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                txtRemarks.Text = txtNote1.Text = txtNote2.Text = txtNote3.Text = txtNote4.Text = txtNote5.Text = "";
                atDocument1.ImageData = atDocument2.ImageData = atDocument3.ImageData = null;
            }
        }
        #endregion 
    }
}
