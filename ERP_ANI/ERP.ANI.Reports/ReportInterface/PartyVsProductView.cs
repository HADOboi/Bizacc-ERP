using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;

namespace atACC.ANI.Reports
{
    public partial class PartyVsProductView : atReportFormBase
    {
        #region Constructor
        public PartyVsProductView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        #endregion


        #region Populate Events
        private void PopulateProductGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void PopulatePartyGroup()
        {
            try
            {
                cmbPartyGroup.DataSource = db.Parties.ToList();
                cmbPartyGroup.DisplayMember = "Name";
                cmbPartyGroup.ValueMember = "id";
                cmbPartyGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion 
    }
}
