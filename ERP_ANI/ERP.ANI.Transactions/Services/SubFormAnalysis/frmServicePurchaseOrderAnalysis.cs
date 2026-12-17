using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACCFramework.UserControls;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class frmServicePurchaseOrderAnalysis : FormBase
    {
        #region Private Variable
        List<ServicePurchaseOrderAnalysisDTL> entServicePurchaseOrderAnalysisDTLs;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        string NumberFormat;
        decimal dcBillAmount;  
        #endregion
        #region Constructor
        public frmServicePurchaseOrderAnalysis(List<ServicePurchaseOrderAnalysisDTL> _entPurchaseAnalysis, List<MasterType> _entAnalysisTypes, List<MasterValue> _entAnalysisValues, string _NumberFormat, decimal _dcBillAmount)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            entServicePurchaseOrderAnalysisDTLs = _entPurchaseAnalysis;
            entAnalysisTypes = _entAnalysisTypes;
            entAnalysisValues = _entAnalysisValues;
            dcBillAmount = _dcBillAmount;
            PopulateCombos();
            BindGrid();
            SelectLastRowOfGrid();
        }
        #endregion
        #region Private Methods
        private void SelectLastRowOfGrid()
        {
            if (dgAnalysis.Rows.Count > 1)
            {
                int rowindex = dgAnalysis.Rows.Count - 1;
                dgAnalysis.ClearSelection();
                dgAnalysis.Rows[rowindex].Cells[0].Selected = true;
                dgAnalysis.CurrentCell = dgAnalysis.Rows[rowindex].Cells[0];
                SendKeys.Send("{Tab}");
                SendKeys.Send("{Tab}");
                SendKeys.Send("{Tab}");
            }

        }
        private bool ValidateAnalysis()
        {
            try
            {
                foreach (DataGridViewRow drow in dgAnalysis.Rows)
                {
                    drow.ErrorText = string.Empty;
                    ServicePurchaseOrderAnalysisDTL purchaseAnalysis = (ServicePurchaseOrderAnalysisDTL)drow.DataBoundItem;
                    if (purchaseAnalysis != null)
                    {
                        if (purchaseAnalysis.FK_MTAnalysisType == null) { drow.ErrorText = MessageKeys.MsgDepoMustbeSelected; dgAnalysis.CurrentCell = drow.Cells[0]; return false; }
                        if (purchaseAnalysis.FK_MVAnalysisValue == null) { drow.ErrorText = MessageKeys.MsgAnalysisTypeMustBeSelected; dgAnalysis.CurrentCell = drow.Cells[1]; return false; }
                        if (purchaseAnalysis.Percentage.ToDouble() == 0) { drow.ErrorText = MessageKeys.MsgPercentageMustBeEntered; dgAnalysis.CurrentCell = drow.Cells[2]; return false; }

                        foreach (ServicePurchaseOrderAnalysisDTL dtl in entServicePurchaseOrderAnalysisDTLs)
                        {
                            if (dtl.FK_MTAnalysisType != null)
                            {
                                if (entServicePurchaseOrderAnalysisDTLs.Count(x => x.FK_MVAnalysisValue == dtl.FK_MVAnalysisValue) > 1)
                                {
                                    string sAnalysisValue = entAnalysisValues.Where(x => x.id == dtl.FK_MVAnalysisValue).SingleOrDefault().Name;
                                    atMessageBox.Show(MessageKeys.MsgAnalysisValueCannotBeDuplicated + sAnalysisValue);
                                    return false;
                                }
                                decimal totPerc = entServicePurchaseOrderAnalysisDTLs.Where(x => x.FK_MTAnalysisType == dtl.FK_MTAnalysisType).Sum(y => y.Percentage).ToDecimal();
                                if (totPerc != 100)
                                {
                                    string sAnalysisTypeName = entAnalysisTypes.Where(x => x.id == dtl.FK_MTAnalysisType).SingleOrDefault().Name;
                                    atMessageBox.Show(MessageKeys.Msg100PercOfBillAmountMustBeAllocatedTo + sAnalysisTypeName);
                                    return false;
                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void OkClick()
        {
            
            if (ValidateAnalysis())
            {
                
                this.DialogResult = DialogResult.OK;
            }
        }
        private void CancelClick()
        {

            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                entServicePurchaseOrderAnalysisDTLs.Clear();
                BindGrid();
            }
            
        }
       
        private void PopulateCombos()
        {
            col_AnalysisType.DataSource = null;
            col_AnalysisType.DataSource = entAnalysisTypes;
            col_AnalysisType.DisplayMember = "Name";
            col_AnalysisType.ValueMember = "id";

            col_AnalysisValue.DataSource = null;
            col_AnalysisValue.DataSource = entAnalysisValues;
            col_AnalysisValue.DisplayMember = "Name";
            col_AnalysisValue.ValueMember = "id";
        }
        private void BindGrid()
        {
            col_Value.DefaultCellStyle.Format = NumberFormat;
            col_Percentage.DefaultCellStyle.Format = NumberFormat;
            dgAnalysis.AutoGenerateColumns = false;
            bindAnalysis.DataSource = null;
            bindAnalysis.DataSource = entServicePurchaseOrderAnalysisDTLs;
            dgAnalysis.DataSource = bindAnalysis;
        }
        private void InitPercentage()
        {
            if (dgAnalysis.CurrentRow != null)
            {
                ServicePurchaseOrderAnalysisDTL ServicePurchaseOrderAnalysisDTL = (ServicePurchaseOrderAnalysisDTL)dgAnalysis.CurrentRow.DataBoundItem;
                if (ServicePurchaseOrderAnalysisDTL == null) { return; }
                if (ServicePurchaseOrderAnalysisDTL.Percentage == null || ServicePurchaseOrderAnalysisDTL.Percentage == 0)
                {
                    ServicePurchaseOrderAnalysisDTL.Percentage = 100;
                }
            }
        }
        private void CalcValue()
        {
            if (dgAnalysis.CurrentRow != null)
            {
                ServicePurchaseOrderAnalysisDTL ServicePurchaseOrderAnalysisDTL = (ServicePurchaseOrderAnalysisDTL)dgAnalysis.CurrentRow.DataBoundItem;
                if (ServicePurchaseOrderAnalysisDTL == null) { return; }
                if (ServicePurchaseOrderAnalysisDTL.Percentage != null && ServicePurchaseOrderAnalysisDTL.Percentage != 0)
                {
                    ServicePurchaseOrderAnalysisDTL.Value = dcBillAmount * ServicePurchaseOrderAnalysisDTL.Percentage / 100;
                }
            }
        }
        #endregion
        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            OkClick();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelClick();
        }
        private void frmPurchaseAnalysis_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                OkClick();
            }
        }
        private void dgAnalysis_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgAnalysis.CurrentRow.DataBoundItem != null)
            {
                dgAnalysis.CurrentRow.ErrorText = string.Empty;
                ServicePurchaseOrderAnalysisDTL purchaseAnalysis = (ServicePurchaseOrderAnalysisDTL)dgAnalysis.CurrentRow.DataBoundItem;
                if (dgAnalysis.CurrentCell.OwningColumn.Name == col_Percentage.Name)
                {
                    if (e.FormattedValue.ToString().ToDouble() == 0)
                    {
                        dgAnalysis.CurrentRow.ErrorText = MessageKeys.MsgPercentageMustBeEntered;
                        e.Cancel = true;
                    }
                }
            }
        }
        private void dgAnalysis_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            InitPercentage();
        }
        private void dgAnalysis_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalcValue();
        }
        private void frmPurchaseAnalysis_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ValidateAnalysis())
            {
                e.Cancel = true;
            }
            entServicePurchaseOrderAnalysisDTLs.RemoveAll(x => x.FK_MTAnalysisType == null);


        }
        #endregion
        #region GridEvents
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgAnalysis.CurrentCell.OwningColumn.Name == col_Percentage.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
            else if (dgAnalysis.CurrentCell.OwningColumn.Name == col_Percentage.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
        private void dgAnalysis_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox)
            {
                if (dgAnalysis.CurrentCell.OwningColumn.Name == col_AnalysisValue.Name)
                {
                    ComboBox cbValue;
                    if (dgAnalysis.CurrentRow.DataBoundItem == null) { return; }
                    ServicePurchaseOrderAnalysisDTL analysisDtl=(ServicePurchaseOrderAnalysisDTL)dgAnalysis.CurrentRow.DataBoundItem;
                    cbValue = (ComboBox)e.Control;
                    int _AnalysisTypeID = analysisDtl.FK_MTAnalysisType.toInt32();
                    cbValue.DataSource= entAnalysisValues.Where(x => x.FK_MasterTypeID == _AnalysisTypeID).ToList();
                    cbValue.DisplayMember = "Name";
                    cbValue.ValueMember = "id";
                }
            }
            else if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                }
            }
        }
        private void bindAnalysis_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgAnalysis.Rows.Count == bindAnalysis.Count)
            {
                bindAnalysis.RemoveAt(bindAnalysis.Count - 1);
            }
        }
        private void dgAnalysis_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        #endregion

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
        
        

       




    }
}
