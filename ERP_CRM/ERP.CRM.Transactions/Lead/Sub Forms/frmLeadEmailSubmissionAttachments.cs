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
    public partial class frmLeadEmailSubmissionAttachments : FormBase2
    {
        #region Private Variables
        LeadEmailSubmission entLeadEmailSubmission;
        #endregion

        #region Constructor
        public frmLeadEmailSubmissionAttachments(ref LeadEmailSubmission _entLeadEmailSubmission)
        {
            InitializeComponent();
            entLeadEmailSubmission = _entLeadEmailSubmission;
            LoadData();
        }
        #endregion

        #region Populate Events
        private void LoadData()
        {
            try
            {
                atDocument1.ImageData = entLeadEmailSubmission.Attachment1;
                atDocument2.ImageData = entLeadEmailSubmission.Attachment2;
                atDocument3.ImageData = entLeadEmailSubmission.Attachment3;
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
                entLeadEmailSubmission.Attachment1 = atDocument1.ImageData;
                entLeadEmailSubmission.Attachment2 = atDocument2.ImageData;
                entLeadEmailSubmission.Attachment3 = atDocument3.ImageData;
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
                atDocument1.ImageData = atDocument2.ImageData = atDocument3.ImageData = null;
            }
        }
        #endregion
    }
}
