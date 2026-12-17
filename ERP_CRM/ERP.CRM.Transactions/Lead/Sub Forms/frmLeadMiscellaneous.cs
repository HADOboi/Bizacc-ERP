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
    public partial class frmLeadMiscellaneous : FormBase2
    {
        #region Private Variables
        LeadAdditionalHDR entLeadAdditionalHDR;
        #endregion

        #region Constructor
        public frmLeadMiscellaneous(ref LeadAdditionalHDR _entLeadAdditionalHDR)
        {
            InitializeComponent();
            entLeadAdditionalHDR = _entLeadAdditionalHDR;
            LoadData();
        }
        #endregion

        #region Populate Events
        private void LoadData()
        {
            try
            {
                txtNote1.Text = entLeadAdditionalHDR.Note1;
                txtNote2.Text = entLeadAdditionalHDR.Note2;
                txtNote3.Text = entLeadAdditionalHDR.Note3;
                txtNote4.Text = entLeadAdditionalHDR.Note4;
                txtNote5.Text = entLeadAdditionalHDR.Note5;
                atDocument1.ImageData = entLeadAdditionalHDR.Attachment1;
                atDocument2.ImageData = entLeadAdditionalHDR.Attachment2;
                atDocument3.ImageData = entLeadAdditionalHDR.Attachment3;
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
                entLeadAdditionalHDR.Note1 = txtNote1.Text;
                entLeadAdditionalHDR.Note2 = txtNote2.Text;
                entLeadAdditionalHDR.Note3 = txtNote3.Text;
                entLeadAdditionalHDR.Note4 = txtNote4.Text;
                entLeadAdditionalHDR.Note5 = txtNote5.Text;
                entLeadAdditionalHDR.Attachment1 = atDocument1.ImageData;
                entLeadAdditionalHDR.Attachment2 = atDocument2.ImageData;
                entLeadAdditionalHDR.Attachment3 = atDocument3.ImageData;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                txtNote1.Text = txtNote2.Text = txtNote3.Text = txtNote4.Text = txtNote5.Text = "";
                atDocument1.ImageData = atDocument2.ImageData = atDocument3.ImageData = null;
            }
        }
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
        #endregion
    }
}
