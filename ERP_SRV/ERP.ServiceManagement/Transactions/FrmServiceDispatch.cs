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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Reflection;
using System.Data.SqlClient;

namespace atACC.ServiceManagement
{
    public partial class FrmServiceDispatch : SearchFormBase2
    {
        #region Private Variables
        bool blnOnMerging = false;
        atACCContextEntities db;
        ToolTip tooltip;
        CommonLibClasses objLib;
        string NumberFormat, sQtyFormat;
        int iCurrencyID, iDefaultCash, iDefaultDepo;
        int iDefaultServiceSalesAccount;
        List<Employee> entServiceMans;
        ServiceDispatch entServiceDispatch;
        List<ServiceDispatch> entServiceDispatchs;
        List<ItemwiseInsurance> entItemInsuranceDTLs;
        List<ItemwiseInsurance> entOldItemInsuranceDTLs;
        List<ServiceInsurance> entServiceInsurances;
        List<ServiceDispatchPayment> entServiceDispatchPayments;
        List<ServiceDispatchPayment> entOldServiceDispatchPayments;
        string sKeyChar = "";
        ServiceEntry entServiceEntry;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        private bool blnPartyUnderCashInHand = false;
        int iDefaultBankAccount;
        VoucherHDR entVoucherHdrPayment;
        ANIHelper aniHelper;
        #endregion

        #region Constructor
        public FrmServiceDispatch()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
        }
        #endregion
       
        #region Public Methods
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbJobCardNo, MessageKeys.MsgSelectJobCardNumber);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultServiceSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.ServiceSalesAccount).Single().Value.toInt32();
            int iBankID = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            Bank entDefaultBank = db.Banks.Where(x => x.id == iBankID).SingleOrDefault();
            if (entDefaultBank !=null)
            {
                iDefaultBankAccount = entDefaultBank.FK_AccountID.ToInt32();
            }
            
        }
        private void initEntities()
        {
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entServiceMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).ToList();
            entServiceDispatch = new ServiceDispatch();
            entItemInsuranceDTLs = new List<ItemwiseInsurance>();
            entOldItemInsuranceDTLs = new List<ItemwiseInsurance>(entItemInsuranceDTLs);
            entServiceDispatchPayments = new List<ServiceDispatchPayment>();
            entOldServiceDispatchPayments = new List<ServiceDispatchPayment>();

        }
        private void DeleteInvoice()
        {
            int hdrid = entServiceDispatch.id;
            foreach (ItemwiseInsurance InsuranceDTL in entItemInsuranceDTLs)
            {
                if (InsuranceDTL.FK_ProductID != null)
                {
                    db.ItemwiseInsurances.DeleteObject(InsuranceDTL);
                
                }
            }
            foreach (ServiceDispatchPayment dispatchPayment in entServiceDispatchPayments)
            {
                db.ServiceDispatchPayments.DeleteObject(dispatchPayment);
            }
            aniHelper.DeleteVoucher(entServiceDispatch.FK_PaymentHDRID, ref db);
            db.ServiceDispatches.DeleteObject(entServiceDispatch);
            db.SaveChanges();
        }
        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                ItemwiseInsurance invDTL = (ItemwiseInsurance)dvRow.DataBoundItem;
                if (invDTL != null && invDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, invDTL.FK_ProductID.toInt32());
                }
            }

        }
        public override void ReLoadData(int DispatchHDRID)
        {
            
            db = atContext.CreateContext();
            #region Reload Service Dispatch Data
            entServiceDispatch = db.ServiceDispatches.Where(x => x.id == DispatchHDRID).SingleOrDefault();
            if (entServiceDispatch != null)
            {
                NewRecord = false;
                PopulateJobCards();
              
                txtVoucherNo.Text = entServiceDispatch.VoucherNo;
                dtVoucherDate.Value = entServiceDispatch.VoucherDate.Value;
                cmbJobCardNo.Text = entServiceDispatch.JobCardNo;
                ReLoadJobCard(cmbJobCardNo.Text);
                PopulateDepartment();
                cmbServiceMan.SelectedValue =   entServiceDispatch.FK_DespatchBy;
                dtpWarrentyDate.Value = entServiceDispatch.ServiceWarantyEndDate.Value;
                txtTotalSalesAmount.Value = entServiceDispatch.TotalSalesAmount.ToDecimal();
                txtTotalServiceAmount.Value = entServiceDispatch.TotalServiceAmount.ToDecimal();
                txtTotal.Value = entServiceDispatch.TotalPayments.ToDecimal();
              //  txtAdvance.Value = entServiceDispatch.Advance.ToDecimal();
                txtCurrentPayment.Value = entServiceDispatch.CurrentPayment.ToDecimal();

            #endregion

                #region Reload Service Insurance Details
                var CurrentDtl = (from pdtl in db.ItemwiseInsurances
                                  join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                  where pdtl.FK_DispatchID == DispatchHDRID
                                  select new { pdtl, prd }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.pdtl.ProductCode = x.prd.Code;
                    x.pdtl.ProductName = x.prd.Name;
                });
                entItemInsuranceDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.id).ToList();
                entOldItemInsuranceDTLs = new List<ItemwiseInsurance>(entItemInsuranceDTLs);
                #endregion
                #region Reload Payment Details
                entServiceDispatchPayments = db.ServiceDispatchPayments.Where(x => x.FK_ServiceDispatchID == entServiceDispatch.id).ToList();
                entOldServiceDispatchPayments = new List<ServiceDispatchPayment>(entServiceDispatchPayments);
                #endregion
                BindItemInsuranceGrid();
                ReloadGridCombos();
                CalcRowAmount();
                CalcFullRow();
                dgDetails.Refresh();
                CalculateInsuranceAmount();
                LoadFullSerialNo();
               
                CalcGrand();
            }
        }
        #endregion

        #region Public Function
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServiceDispatches.OrderByDescending(x => x.id)
                //.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                ////.Where(x => x. == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        #endregion

        #region Private Methods
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServiceDispatch, 0, 0, txtVoucherNo.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateServiceDispatch()
        {
            entServiceDispatchs = db.ServiceDispatches.OrderBy(x=>x.id).ToList();
        }
        public void PopulateJobCards()
        {
            int iDispatchID = (int)ENMVServiceStatus.Dispatched;
            List<string> dispatchingJobarcards = db.ServiceDepartmentHDRs.Where(X => X.FK_MVServiceStatus == iDispatchID)
                .Select(x => x.JobCardNo
                ).Distinct().ToList();
            if (NewRecord)
            {
                List<string> despatchedIds = db.ServiceDispatches.OrderBy(x => x.id).Select(x => x.JobCardNo).ToList();
                cmbJobCardNo.DataSource = db.ServiceEntries.Where(x => x.FK_ApprovedBy != null
                && (!despatchedIds.Contains(x.JobCardNo))
                && dispatchingJobarcards.Contains(x.JobCardNo)
                ).ToList();
            }
            else
            {
                cmbJobCardNo.DataSource = db.ServiceEntries.Where(x => x.FK_ApprovedBy != null
                && dispatchingJobarcards.Contains(x.JobCardNo)
                ).ToList();
            }
            cmbJobCardNo.DisplayMember = "JobCardNo";
            cmbJobCardNo.ValueMember = "id";
            cmbJobCardNo.SelectedIndex = -1;
        }
        public void PopulateCombos()
        {
            try
            {
                objLib.fnFillCombo(ref cmbServiceMan, entServiceMans, "Name", "id");
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void BindItemInsuranceGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                bindDispatchDTL.DataSource = null;
                bindDispatchDTL.DataSource = entItemInsuranceDTLs;
                dgDetails.DataSource = bindDispatchDTL;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void ReLoadJobCard(string id)
        {
            try
            {
               if (cmbJobCardNo.SelectedValue == null) { return; }
               int iSelected = Convert.ToInt32(cmbJobCardNo.SelectedValue);
               txtAdvance.Value = db.ServiceEntryPayments.Where(x => x.FK_ServiceEntryID == iSelected).Sum(x => x.Payment).ToDecimal();
                entServiceEntry = db.ServiceEntries.Where(x => x.id == iSelected).SingleOrDefault();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void Clear()
        {
            try
            {
                NewRecord = true;
                entServiceEntry = new ServiceEntry();
                entServiceDispatch = new ServiceDispatch();
                bindDispatchDTL.AllowNew = true;
                txtTotalSalesAmount.Value = 0;
                txtTotalServiceAmount.Value = 0;
                lblTotalQty.Value = 0;
                lblTotalInsuranceAmount.Value = 0;
                blnOnMerging = false;
                txtAdvance.Value = 0;
                txtTotal.Value = 0;
                txtBalance.Value = 0;
                lblGrandTotal.Value = 0;
                txtCurrentPayment.Value = 0;
                txtBalance.Value = 0;
                dtVoucherDate.Value = DateTime.Now;
                dtpWarrentyDate.Value = DateTime.Now;
                dtpNextServiceDate.Value = DateTime.Now;
                if (dgJobCardDetails.Rows.Count > 1)
                {
                    ((DataTable)dgJobCardDetails.DataSource).Clear();
                }
                if (dgSalesInvoice.Rows.Count > 1)
                {
                    ((DataTable)dgSalesInvoice.DataSource).Clear();
                }
                if (dgServiceInvoice.Rows.Count > 1)
                {
                    ((DataTable)dgServiceInvoice.DataSource).Clear();
                }
                entServiceDispatchPayments = new List<ServiceDispatchPayment>();
                entOldServiceDispatchPayments = new List<ServiceDispatchPayment>();
                entItemInsuranceDTLs = new List<ItemwiseInsurance>();
                entOldItemInsuranceDTLs = new List<ItemwiseInsurance>();
                getMaxVoucherNumber();
                PopulateJobCards();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void SelectProductDetails()
        {
            ItemwiseInsurance InsuranceDTL = (ItemwiseInsurance)dgDetails.CurrentRow.DataBoundItem;
            if (InsuranceDTL != null)
            {
                //InsuranceDTL.Rate = aniHelper.SelectRateFromProduct(InsuranceDTL, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
              //  InsuranceDTL.Rate = InsuranceDTL.Rate / txtExRate.Value;
                //InsuranceDTL.InclusiveRate = InsuranceDTL.Rate;
                if (InsuranceDTL.Qty == null)
                {
                    InsuranceDTL.Qty = 1;
                }
            }
        }
        private void RefreshProductInfo()
        {
            //prdToolTip.initFields();
            //ItemwiseInsurance InsuranceDTL = getCurrent();
            //if (ItemwiseInsurance != null)
            //{
            //    int iDepoID = cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToInt32();
            //    prdToolTip.RefreshDetails(InsuranceDTL.FK_ProductID.toInt32(), InsuranceDTL.FK_BatchID, InsuranceDTL.FK_UnitID, InsuranceDTL.FK_RateID,
            //        InsuranceDTL.UserType1, InsuranceDTL.UserType2, InsuranceDTL.UserType3, InsuranceDTL.UserType4, NumberFormat, ENMVMTTransactionType.Service, iDepoID);
            //}
        }
        private void fillProductByCodeInCurrentRow()
        {
            int _productID = 0;
            string sCode = dgDetails.CurrentCell.Value.ToString();
            if (db.Products.Any(x => x.Code == sCode))
            {
                _productID = db.Products.Where(x => x.Code == textbox.Text).First().id;
                FillProductDetailsFromID(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ProductID.Name].Value == null) { return; }
                _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProductDetailsFromID(_productID);
            }
        }
        private void LoadGridCombosRowWise(DataGridViewRow _CurrentRow, int _ProductID)
        {
            LoadServiceInsurance(_CurrentRow, _ProductID);
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            sQtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
           
            txtTotalSalesAmount.Format = NumberFormat;
            txtTotalServiceAmount.Format = NumberFormat;

            lblTotalInsuranceAmount.Format = NumberFormat;
            
            txtAdvance.Format = NumberFormat;
            txtCurrentPayment.Format = NumberFormat;
            txtAdvance.Format = NumberFormat;
            txtTotal.Format = NumberFormat;
            txtBalance.Format = NumberFormat;
           
            txtBalance.Format = NumberFormat;
        }
        private void DeleteDispatch()
        {
            int hdrid = entServiceDispatch.id;
        }
        private void SetFocus()
        {
            if (GlobalFunctions.blnSetFocusToGridSales)
            {
                dgDetails.Focus();
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Code.Name];
            }
            else
            {
                cmbJobCardNo.Focus();
                //CmbDepo.Focus();
            }
        }
        private void CalculateInsurancePercentage()
        {
            ItemwiseInsurance InsuranceDTL = new ItemwiseInsurance();
            InsuranceDTL = getCurrent();
            if (InsuranceDTL == null) { return; }

            decimal InsuranceAmount = InsuranceDTL.InsuranceAmount.ToDecimal();
            decimal Gross = Convert.ToDecimal(InsuranceDTL.Rate * InsuranceDTL.Qty);
            decimal InsurancePerc = InsuranceAmount / Gross * 100;
            if (InsurancePerc != 0)
            {
                InsuranceDTL.InsurancePercentage = InsurancePerc;
                InsuranceDTL.NetAmount = Gross + InsuranceAmount;
            }
            else
            {
                InsuranceDTL.InsurancePercentage = 0;
                InsuranceDTL.NetAmount = Gross;
            }
        }
        private void CalculateInsuranceValue()
        {
            ItemwiseInsurance InsuranceDTL = new ItemwiseInsurance();
            InsuranceDTL = getCurrent();
            if (InsuranceDTL == null) { return; }

            decimal InsurancePerc = InsuranceDTL.InsurancePercentage.ToDecimal();
            decimal Gross = Convert.ToDecimal(InsuranceDTL.Rate * InsuranceDTL.Qty);
            decimal InsuranceAmount = Gross * InsurancePerc / 100;
            if (InsuranceAmount != 0)
            {
                InsuranceDTL.InsuranceAmount = InsuranceAmount;
                InsuranceDTL.NetAmount = Gross + InsuranceAmount;
            }
            else 
            {
                InsuranceDTL.InsuranceAmount = 0;
                InsuranceDTL.NetAmount = Gross;
            }
        }
        private void CalculateInsuranceAmount()
        {
            ItemwiseInsurance InsuranceDTL = new ItemwiseInsurance();
            InsuranceDTL = getCurrent();
            if (InsuranceDTL == null) { return; }

            decimal iPercentage = InsuranceDTL.InsurancePercentage.ToDecimal();
            decimal NetAmt = 0;
            decimal iInsuranceAmount = InsuranceDTL.InsuranceAmount.ToDecimal();
            decimal Total = Convert.ToDecimal(InsuranceDTL.Rate * InsuranceDTL.Qty);
            if (iPercentage > 0 && iInsuranceAmount == 0)
            {
                NetAmt = Convert.ToDecimal((Total * iPercentage) / 100);
                InsuranceDTL.InsuranceAmount = NetAmt;
                InsuranceDTL.NetAmount = Total + NetAmt;
            }
            else if (iPercentage == 0 && iInsuranceAmount > 0)
            {
                NetAmt = Convert.ToDecimal((iInsuranceAmount * 100) / Total);

                InsuranceDTL.InsurancePercentage = NetAmt;
                InsuranceDTL.NetAmount = Total + iInsuranceAmount;
            }
            else
            {
                InsuranceDTL.NetAmount = Total + iInsuranceAmount;
            }
            dgDetails.Refresh();
        }
        private void CalcRowAmount()
        {
            ItemwiseInsurance InsuranceDTL = new ItemwiseInsurance();
            InsuranceDTL = getCurrent();
            if (InsuranceDTL == null) { return; }
            dgDetails.CurrentRow.Cells["col_Amount"].Value = InsuranceDTL.Rate * InsuranceDTL.Qty;
        }
        private void CalcFullRow()
        {
            foreach(ItemwiseInsurance item in entItemInsuranceDTLs)
            {
                item.Amount = item.Qty.ToDecimal() * item.Rate.ToDecimal();
                item.NetAmount = item.Amount + item.InsuranceAmount.ToDecimal();
            }
        }
        private void CalcGrand()
        {
            if (bindDispatchDTL.DataSource != null)
            {
                List<ItemwiseInsurance> data = (List<ItemwiseInsurance>)bindDispatchDTL.DataSource;
                decimal TotalQty = data.Sum(x => x.Qty).ToDecimal();
                decimal TotalRate = data.Sum(x => x.Rate).ToDecimal();
                decimal TotalAmount = (TotalQty * TotalRate);
                lblTotalQty.Value = data.Sum(x => x.Qty).ToDecimal();
                lblTotalInsuranceAmount.Value = data.Sum(x => x.InsuranceAmount).ToDecimal();
                txtTotal.Value = (txtTotalSalesAmount.Value + txtTotalServiceAmount.Value - lblTotalInsuranceAmount.Value);
                txtBalance.Value = txtTotal.Value - txtAdvance.Value;
                lblGrandTotal.Value = txtBalance.Value - txtCurrentPayment.Value;
            }
            else
            {
                lblTotalQty.Value = 0;
                lblTotalInsuranceAmount.Value = 0;
                txtTotal.Value = 0;
                txtBalance.Value = 0;
                lblGrandTotal.Value = 0;
            }
        }
        #endregion

        #region Grid Events
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {

                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = IsNewComboItemAllowed(dgDetails.CurrentCell.OwningColumn)
                            ? ComboBoxStyle.DropDown
                            : ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cb_Validated);
                        cb.Validated += new EventHandler(cb_Validated);
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
                        cb.KeyDown -= new KeyEventHandler(cb_KeyDown);
                        cb.KeyDown += new KeyEventHandler(cb_KeyDown);
                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                        textbox.KeyUp -= new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyUp += new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyDown -= new KeyEventHandler(textbox_KeyDown);
                        textbox.KeyDown += new KeyEventHandler(textbox_KeyDown);

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }

        }
        void textbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() != "")
                    {
                        if (FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodeSales)
                        {
                            if (!blnOnMerging)
                            {
                                dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                            }

                            e.Handled = true;
                            blnOnMerging = false;
                            return;
                        }
                        else
                        {
                            //  textbox.Text = "";
                        }
                    }
                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
                }
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() == "")
                    {
                        e.Handled = true;
                    }
                    else
                    {
                        // if (col_Batch.Visible)
                        //{
                        //    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Batch.Index];
                        //}
                        //else if (col_Unit.Visible)
                        //{
                        //    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Unit.Index];
                        //}
                        //else if (col_MultiRate.Visible)
                        //{
                        //    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_MultiRate.Index];
                        //}
                        //else
                        //{
                          dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Qty.Index];
                        //}
                    }
                }
            }



        }
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {

                ItemwiseInsurance pdtl = getCurrent();
                if (pdtl == null) { return; }

            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        void cb_Validating(object sender, CancelEventArgs e)
        {
            // Create New Product If Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (dgDetails.LastKey == Keys.Enter)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        //NewProductView frm = new NewProductView(0, iContextID);
                        //if (frm.ShowDialog() == DialogResult.OK)
                        //{

                        //}
                    }
                }
            }



        }
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            //if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
            //{

            //    if (e.KeyCode == Keys.F5)
            //    {
            //        if (cb.SelectedIndex == -1 && cb.Text != "")
            //        {
            //            if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnSalesInvoice))
            //            {
            //                ShowNewBatch(cb.Text);
            //            }
            //        }
            //        else
            //        {
            //            if (cb.SelectedValue != null)
            //                EditBatch(cb.SelectedValue.ToString().ToInt32());
            //        }

            //    }
            //}

        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                if ((e.KeyChar == '-') && ((sender as TextBox).Text.Contains('-') == false)) return;
                if ((e.KeyChar == '-') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.NotifyCurrentCellDirty(true);
            }
        }
       
        
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (e.KeyCode == Keys.Right) { return; }
                if (e.KeyCode == Keys.Left) { return; }
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
                e.Handled = true;
                int _SelectedProduct;
                int iDepoID = 0;
                ItemSearchView frm = new ItemSearchView(sKeyChar, ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null, iDepoID);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.selectedProductID == 0)
                    {
                        _SelectedProduct = 0;
                    }
                    else
                    {
                        _SelectedProduct = frm.selectedProductID;
                    }
                    if (_SelectedProduct == 0) { textbox.Text = ""; return; }
                    int SelectedProductRateID;
                    SelectedProductRateID = frm.SelectedProductRateID;
                    if (SelectedProductRateID != 0)
                    {
                        FillBarcodeDetails(SelectedProductRateID.ToString());
                        if (!blnOnMerging)
                        {
                            int index = dgDetails.SelectedCells[0].OwningRow.Index;
                            dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                        }
                        blnOnMerging = false;
                    }
                    else
                    {
                        FillProductDetailsFromID(_SelectedProduct);
                        LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Product.Name];
                        Product p = db.Products.Where(x => x.id == _SelectedProduct).SingleOrDefault();
                        ItemwiseInsurance _insurancedtl = getCurrent();
                        if(_insurancedtl!=null)
                        {
                            _insurancedtl.Qty = 1;
                            _insurancedtl.ProductCode = p.Code;
                            _insurancedtl.ProductName = p.Name;
                            dgDetails.Refresh();
                        }
                        LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Qty.Index];
                        
                    }
                }
                else
                {
                    textbox.Text = "";
                }
            }

        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            ItemwiseInsurance InsuranceDTL = getCurrent();


           if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                dgDetails.BeginEdit(true);
                // dgDetails.EndEdit();
            }
           if (dgDetails.CurrentRow != null)
               RefreshProductInfo();  
        }
        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
          
           


        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (e.FormattedValue.ToString().ToDecimal() < 0)
                {
                    e.Cancel = true;
                }

            }

        }

        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                ItemwiseInsurance pdtl = getCurrent();
                if (pdtl != null)
                {
                    if (dgDetails.CurrentCell.Value.ToInt32() == 0) { }
                    if (pdtl.Qty == 0 && pdtl.Rate == 0)
                    {
                        dgDetails.CurrentCell.Value = "0";
                    }
                    else if (pdtl.Qty == 0)
                    {
                        pdtl.Qty = dgDetails.CurrentCell.Value.ToInt32() / pdtl.Rate;
                    }
                    else if (pdtl.Rate == 0)
                    {
                        pdtl.Rate = dgDetails.CurrentCell.Value.ToInt32() / pdtl.Qty;
                    }
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_InsurancePercentage.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                CalculateInsuranceValue();
            }
            if (dgDetails.CurrentCell.OwningColumn.Name ==  col_InsuranceAmount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                CalculateInsurancePercentage();
            }
            if (dgDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                if (cb.Value != null)
                {
                    SelectProductDetails();

                    //  dgDetails.Invalidate();
                }
            }
            CalcRowAmount();
            //CalculateInsuranceAmount();
            CalcGrand();
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            ItemwiseInsurance pdtl = (ItemwiseInsurance)dgDetails.Rows[e.RowIndex].DataBoundItem;
            if (pdtl != null)
            {
                try
                {
                    int _CurrentProductID = pdtl.FK_DispatchID.toInt32();

                }
                catch (Exception) { }
            }

            if (e.RowIndex == -1) { return; }
        
            LoadCurrentSerialNo();
           
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
            CalcGrand();
        }
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                //if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
                //{
                //    if (dgDetails.CurrentCell.Value != null)
                //    {
                //        if (GlobalFunctions.GetANISettings((int)ENANISettings.EditBarchOnSalesInvoice))
                //        {
                //            int batchid = dgDetails.CurrentCell.Value.ToString().ToInt32();
                //            //EditBatch(batchid);
                //            e.Handled = true;
                //        }
                //    }
                //}
            }

        }
        private void dgJobCardDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
          int _DepId=   Convert.ToInt32(dgJobCardDetails.CurrentRow.Cells["col_id"].Value);
          PopulateSalesInvoice(_DepId);
          PopulateServiceInvoice(_DepId);
        }
        #endregion

        #region Grid Method
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            dgDetails.CurrentRow.Cells[col_slno.Name].Value = dgDetails.CurrentRow.Cells[col_slno.Name].RowIndex + 1;

        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                row.Cells[col_slno.Name].Value = i;
                i = i + 1;
            }

        }
        private ItemwiseInsurance getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    ItemwiseInsurance InsuranceDTL = (ItemwiseInsurance)dgDetails.CurrentRow.DataBoundItem;
                    return InsuranceDTL;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private bool IsNewComboItemAllowed(DataGridViewColumn col)
        {
            return col.Name != col_InsuranceName.Name;
        }
        private void PopulateDepartment()
        {
            if (cmbJobCardNo.SelectedValue == null)
            {
                MessageBox.Show(MessageKeys.MsgJobCardNumberMustBeChosen);
                return;
            }

            int iFlagId = 1;
            int iDepId = 0;
            int _SelectedDepId = 0;
            string iDepoID = cmbJobCardNo.Text;
            DataTable dt = new DataTable();
            SqlHelper _sql = new SqlHelper();
            _sql.SPName = "SPGetServiceDepartment";
            SqlParameter paramBranch = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            SqlParameter paramJobCard = new SqlParameter("JobCardNo", iDepoID);
            SqlParameter paramFlag = new SqlParameter("Flag", iFlagId);
            SqlParameter paramDep= new SqlParameter("DepId", iDepId);
            _sql.SqlParameters = new List<SqlParameter>();
            _sql.SqlParameters.Add(paramBranch);
            _sql.SqlParameters.Add(paramJobCard);
            _sql.SqlParameters.Add(paramFlag);
            _sql.SqlParameters.Add(paramDep);
            dt = _sql.ExecuteProcedure().Tables[0];
            dgJobCardDetails.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                _SelectedDepId = dt.Rows[0]["FK_DepartmentID"].ToInt32();
                PopulateSalesInvoice(_SelectedDepId);
                PopulateServiceInvoice(_SelectedDepId);
            }
        }
        private void PopulateSalesInvoice(Int32 DepartmentId)
        {
            

            int iFlagId = 2;
            int iDepId = DepartmentId;
                
            string iDepoID = cmbJobCardNo.Text;
            DataTable dt = new DataTable();
            SqlHelper _sql = new SqlHelper();
            _sql.SPName = "SPGetServiceDepartment";
            SqlParameter paramBranch = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            SqlParameter paramDepo = new SqlParameter("JobCardNo", iDepoID);
            SqlParameter paramFlag = new SqlParameter("Flag", iFlagId);
            SqlParameter paramDep = new SqlParameter("DepId", iDepId);
            _sql.SqlParameters = new List<SqlParameter>();
            _sql.SqlParameters.Add(paramBranch);
            _sql.SqlParameters.Add(paramDepo);
            _sql.SqlParameters.Add(paramFlag);
            _sql.SqlParameters.Add(paramDep);
            dt = _sql.ExecuteProcedure().Tables[0];
            dgSalesInvoice.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                txtTotalSalesAmount.Value = Convert.ToDecimal(dt.Compute("SUM(GrandTotal)", ""));
            }
        }
        private void PopulateServiceInvoice(Int32 DepartmentId)
        {
            int iFlagId = 3;
            int iDepId = DepartmentId;

            string iDepoID = cmbJobCardNo.Text;
            DataTable dt = new DataTable();
            SqlHelper _sql = new SqlHelper();
            _sql.SPName = "SPGetServiceDepartment";
            SqlParameter paramBranch = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            SqlParameter paramDepo = new SqlParameter("JobCardNo", iDepoID);
            SqlParameter paramFlag = new SqlParameter("Flag", iFlagId);
            SqlParameter paramDep = new SqlParameter("DepId", iDepId);
            _sql.SqlParameters = new List<SqlParameter>();
            _sql.SqlParameters.Add(paramBranch);
            _sql.SqlParameters.Add(paramDepo);
            _sql.SqlParameters.Add(paramFlag);
            _sql.SqlParameters.Add(paramDep);
            dt = _sql.ExecuteProcedure().Tables[0];
            dgServiceInvoice.DataSource = dt;
            if (dt.Rows.Count > 0)
            {

                txtTotalServiceAmount.Value = Convert.ToDecimal(dt.Compute("SUM(GrandTotal)", ""));
            }
        }
        private void initGridColumns()
        {
            try
            {
               col_Amount.ReadOnly = !GlobalFunctions.blnAmountEditingInSales;
               col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;
           
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void ApplyGridStyles()
        {
            try
            {
                col_BCode.DefaultCellStyle.Format = GlobalFunctions.getANIVariable("BarcodeFormat");
                col_Amount.DefaultCellStyle.Format = NumberFormat;
                col_Qty.DefaultCellStyle.Format = sQtyFormat;
                col_Rate.DefaultCellStyle.Format = NumberFormat;
                col_InsuranceAmount.DefaultCellStyle.Format = NumberFormat;
                col_InsurancePercentage.DefaultCellStyle.Format = NumberFormat;
                Col_NetAmount.DefaultCellStyle.Format = NumberFormat;
                ColGrandTotal.DefaultCellStyle.Format = NumberFormat;
                Col_GrandTotal.DefaultCellStyle.Format = NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FillProductDetailsFromID(int iProductID)
        {
            ItemwiseInsurance salesDtl = getCurrent();
            if (salesDtl == null) { return; }
            Product p = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
            if (p != null)
            {
                ProductRates prate = db.ProductRates.Where(x => x.FK_ProductID == iProductID
                && x.FK_UnitID == null && x.FK_BatchID == null && x.FK_RateID == null && x.isDefault == true
                ).SingleOrDefault();
                salesDtl.FK_ProductID = iProductID.ToInt32();
                salesDtl.Qty = 1;
                salesDtl.Rate = prate.PurchaseRate;
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
            }
        }
        private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgDetails.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;
            }
            else
            {
                return MoveForward(cell);
            }
        }
        private DataGridViewRow GetProductAlreadyExistRow(int _ProductID, DataGridViewRow currentRow)
        {
            DataGridViewRow drowProductExist = null;
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    ProductUnit punit = null;
                    if (_invDtl != null)
                    {
                        punit = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID
                            && x.isBaseUnit == 1
                            ).SingleOrDefault();
                    }
                    if (_invDtl.FK_ProductID == _ProductID && (_invDtl.FK_UnitID == null
                        || (punit != null && _invDtl.FK_UnitID == punit.id)
                        )
                        )
                    {
                        drowProductExist = drow;
                        break;
                    }
                }
            }
            return drowProductExist;
        }
        private void LoadServiceInsurance(DataGridViewRow _CurrentRow, int _ProductID)
        {

            entServiceInsurances = db.ServiceInsurances.ToList();
            DataGridViewComboBoxCell _InsuranceCell = (_CurrentRow.Cells[col_InsuranceName.Index] as DataGridViewComboBoxCell);
            _InsuranceCell.DataSource = entServiceInsurances;
            _InsuranceCell.DisplayMember = "InsuranceName"; 
            _InsuranceCell.ValueMember = "id";
        }
        private void fillProduct(int _ProductID)
        {
            ItemwiseInsurance pdtl = getCurrent();
            Product service = db.Products.Where(x => x.id == _ProductID).Single();
            pdtl.FK_ProductID = _ProductID;
            dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
            if (pdtl != null)
            {
                //    aniHelper.FillProductDetailsFromID(_ProductID, pdtl, db, ENMVMTTransactionType.Damage);
                dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
            }
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            int? iSerialProductID;
            string serialString;
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodePurchase && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                ItemwiseInsurance salesDtl = getCurrent();
                int _SelectedProduct;
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                //  purchaseDtl.FK_ProductRateID = prate.id;
                salesDtl.FK_ProductID = prate.FK_ProductID;
                salesDtl.Qty = 1;
                salesDtl.Rate = prate.PurchaseRate;
               LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                  fillProduct(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                 fillProduct(prateUnit.FK_ProductID.toInt32());
                dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodePurchase) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                fillProduct(prateBatch.FK_ProductID.toInt32());
                //   dgDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateBatch.PurchaseRate;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db, sBarcodeID, out iWeProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iWeProductID;
                fillProduct(iWeProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iWeProductID);
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.Damage, out serialString, out iSerialProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iSerialProductID.ToInt32();
                fillProduct(iSerialProductID.ToInt32());
               LoadGridCombosRowWise(dgDetails.CurrentRow, iSerialProductID.ToInt32());
                IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
                if (_invDtl != null)
                {
                    _invDtl.SerialNumbers = serialString;
                }
                CalcRowAmount();
                CalcGrand();
                return true;
            }
            else
            {
                return false;
            }
        }
        private void getMaxVoucherNumber()
        {
            
        }
        #endregion

        #region Form Event
        private void cmbJobCardNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void CalcPaymentTotal()
        {
            txtCurrentPayment.Value = entServiceDispatchPayments.Sum(x => x.Payment).ToDecimal();
            CalcGrand();
        }
        private void btnPayments_Click(object sender, EventArgs e)
        {
            if (entServiceEntry != null && entServiceEntry.id != 0)
            {
                int iPartyAccountID = entServiceEntry.FK_CashorParty.ToInt32();
                blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
                FrmServiceDispatchPayment payment = new FrmServiceDispatchPayment(entServiceDispatchPayments, lblGrandTotal.Value, NumberFormat, blnPartyUnderCashInHand);
                if (payment.ShowDialog() == DialogResult.OK)
                {
                    CalcPaymentTotal();
                }
            }
            else
            {
                atMessageBox.Show(MessageKeys.MsgJobCardNumberMustBeChosen);
            }
        }
        private void cmbJobCardNo_Validated(object sender, EventArgs e)
        {
            try
            {
                if (cmbJobCardNo.Text != "")
                {
                    ReLoadJobCard(cmbJobCardNo.Text);
                    PopulateDepartment();
                    CalcGrand();
                }
                ServiceDispatch SD = db.ServiceDispatches.Where(x => x.JobCardNo == cmbJobCardNo.Text.Trim())
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false))
                    .SingleOrDefault();
                if (SD != null)
                {
                    ReLoadData(SD.id);
                    onPopulate();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework events
        private bool ServiceDispatch_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingSales)
            {
                PrintClick();
              
            }
            NewClick();
            initEntities();
            PopulateServiceDispatch();
            return true;
        }
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            return true;
        }
        private void FrmServiceDispatch_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                entServiceDispatch=new ServiceDispatch();
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                ShareButton.Visible = false;
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                LoadSettings();
                LoadDefaultSettings();
                ShowToolTip();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
                dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtpWarrentyDate.MaxDate = DateTime.Now.ToEnd();
                dtpWarrentyDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void FrmServiceDispatch_atAfterInitialise()
        {
            try
            {
                cmbJobCardNo.Focus();
                ShowToolTip();
                PopulateCombos();
                PopulateServiceDispatch();
                NewClick();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }

        }
        private void ServiceDispatch_atNewClick(object source)
        {
            try
            {
                entServiceDispatch = new ServiceDispatch();
                db = atContext.CreateContext();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                BindItemInsuranceGrid();
                Clear();
                SetFocus();
                cmbJobCardNo.Focus();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.New);

            }
        }
        private bool ServiceDispatchView_atValidate(object source)
        {

            try
            {
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }
                //if (entItemInsuranceDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbJobCardNo.SelectedValue == null) { errProvider.SetError(cmbJobCardNo, MessageKeys.MsgDepoMustbeSelected); return false; }
              
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    ItemwiseInsurance InsuranceDTL = (ItemwiseInsurance)drow.DataBoundItem;
                    if (InsuranceDTL != null && InsuranceDTL.FK_ProductID != null)
                    {
                        if (InsuranceDTL.Rate <= 0)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeGreaterThanZero;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (InsuranceDTL.Rate == null)
                        {
                            drow.ErrorText = MessageKeys.MsgRateMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Rate.Name];
                            return false;
                        }
                        if (InsuranceDTL.Qty == null)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        if ((InsuranceDTL.Qty.ToDecimal() ) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }

                       
                        try
                        {
                            //aniHelper.ValidateNegetiveStock(InsuranceDTL, NewRecord, cmbJobCardNo.SelectedValue.ToInt32());
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message != "")
                            {
                                drow.ErrorText = ex.Message;
                                dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                                return false;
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
                ExceptionManager.Process(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ServiceDispatchView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entServiceDispatch = new ServiceDispatch();
                    //GetSeqNo(txtVoucherNo.Text);
                }
                PostVoucher();
                if (entVoucherHdrPayment.id != 0)
                {
                    entServiceDispatch.FK_PaymentHDRID = entVoucherHdrPayment.id;
                }
                #region Saving Service Dispatch  Hdr Entity
                entServiceDispatch.LoginUserID = GlobalFunctions.LoginUserID;
                entServiceDispatch.LocationID = GlobalFunctions.LoginLocationID;
                entServiceDispatch.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entServiceDispatch.VoucherNo = txtVoucherNo.Text;
                entServiceDispatch.VoucherDate = dtVoucherDate.Value;
                entServiceDispatch.JobCardNo = cmbJobCardNo.Text;
                entServiceDispatch.TotalSalesAmount = txtTotalSalesAmount.Value;
                entServiceDispatch.TotalServiceAmount = txtTotalServiceAmount.Value;
                entServiceDispatch.Advance = txtAdvance.Value;
                entServiceDispatch.TotalPayments = txtTotal.Value;
                entServiceDispatch.InsuranceAmount = lblTotalInsuranceAmount.Value;
                entServiceDispatch.CurrentPayment = txtCurrentPayment.Value;
                entServiceDispatch.FK_DespatchBy = Convert.ToInt32( cmbServiceMan.SelectedValue);
                entServiceDispatch.NextServiceDate = dtpNextServiceDate.Value;
                entServiceDispatch.ServiceWarantyEndDate = dtpWarrentyDate.Value;
                entServiceDispatch.ServiceWarantyInterval =(byte) 1;
                if (NewRecord)
                {
                    db.ServiceDispatches.AddObject(entServiceDispatch);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServiceDispatch, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldItemInsuranceDTLs.Select(x => new { id = x.id });
                var a2 = entItemInsuranceDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    ItemwiseInsurance delItem = entOldItemInsuranceDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ItemwiseInsurances.DeleteObject(delItem);
                    entItemInsuranceDTLs.Remove(delItem);
                }
                #endregion
                #region Adding or Updating DispatchItemInsurance
                foreach (ItemwiseInsurance ItemWiseDTL in bindDispatchDTL.List)
                {
                    ItemWiseDTL.FK_DispatchID = entServiceDispatch.id;
                    if (db.ItemwiseInsurances.Where(x => x.id == ItemWiseDTL.id).ToList().Count == 0)
                    {
                            db.ItemwiseInsurances.AddObject(ItemWiseDTL);
                    }
                    else
                    {
                            db.ObjectStateManager.ChangeObjectState(ItemWiseDTL, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region Removing Deleted Payments
                var p1 = entOldServiceDispatchPayments.Select(x => new { id = x.id });
                var p2 = entServiceDispatchPayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    ServiceDispatchPayment delItPay = entOldServiceDispatchPayments.Where(x => x.id == deletedItem.id).First();
                    db.ServiceDispatchPayments.DeleteObject(delItPay);
                }
                #endregion
                #region Adding or Updating Payments
                foreach (ServiceDispatchPayment DispatchPayment in entServiceDispatchPayments)
                {
                    if (DispatchPayment.Payment != 0)
                    {
                        DispatchPayment.FK_ServiceDispatchID = entServiceDispatch.id;
                        DispatchPayment.LocationID = GlobalFunctions.LoginLocationID;
                        DispatchPayment.LoginUserID = GlobalFunctions.LoginUserID;
                        if (DispatchPayment.FK_MVInstrumentTypeID == 0)
                        {
                            DispatchPayment.FK_MVInstrumentTypeID = null;
                        }
                        if (db.ServiceDispatchPayments.Where(x => x.id == DispatchPayment.id).ToList().Count == 0)
                        {
                            db.ServiceDispatchPayments.AddObject(DispatchPayment);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(DispatchPayment, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private void ServiceDispatchView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = entServiceDispatchs.Select(x => new { x.id, VoucherNo = x.VoucherNo, JobCardNo = x.JobCardNo }).OrderByDescending(x => x.id);

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }


        }
        private bool ServiceDispatchView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    PopulateCombos();
                    var vLoan = new { id = 0, VoucherNo = string.Empty, JobCardNo = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vLoan).id);


                }
                return true;


            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private bool ServiceDispatchView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                DeleteInvoice();
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private bool FrmServiceDispatch_atPrint(object source)
        {
            if (entServiceDispatch.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Dispatch", entServiceDispatch.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private void ServiceDispatchView_atAfterDelete(object source)
        {
            NewClick();
        }

        private void txtVoucherNo_Load(object sender, EventArgs e)
        {

        }

        private void cmbJobCardNo_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void ServiceDispatchView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            //cmbCurrency_SelectedIndexChanged(source, e);
           // ApplyLoginUserSettings();
        }

        private void FrmServiceDispatch_Shown(object sender, EventArgs e)
        {
            if (iDefaultCash == 0)
            {
                MessageBox.Show(MessageKeys.MsgDefaultCashAccountNotSet);
                this.Close();

            }
            if (iDefaultBankAccount == 0)
            {
                MessageBox.Show(MessageKeys.MsgDefaultBankAccountNotSet);
                this.Close();
            }
        }
        private bool ServiceDispatchView_atEditClick(object source, EditClickEventArgs e)
        {
            return true;
        }
        #endregion
        
        #region PostVoucher
        private void PostVoucher()
        {
            if (entServiceEntry == null) { return; }
            if (entServiceDispatch.FK_PaymentHDRID != null && entServiceDispatch.FK_PaymentHDRID != 0)
            {
                aniHelper.DeleteVoucher(entServiceDispatch.FK_PaymentHDRID, ref db);
            }
            entVoucherHdrPayment = new VoucherHDR();
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entServiceDispatchPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                decimal dcmPaymentTotal = entServiceDispatchPayments.Sum(x => x.Payment).ToDecimal();
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value
                    , iCurrencyID, dcmPaymentTotal, txtVoucherNo.Text, "SVDESP-PAY");

            }
            int CashorPartyAccountID = entServiceEntry.FK_CashorParty.ToInt32();
            string spartyName = aniHelper.getLedNameFromAccountID(CashorPartyAccountID);
            decimal dcExRate = 1;
            foreach (ServiceDispatchPayment payment in entServiceDispatchPayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        int iCashAccountID = iDefaultCash;
                        string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                        
                        // Debit to Cash Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, spartyName, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        // Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                }
                #endregion
                #region Non Cash
                else
                {
                    int iSelectedBankAccount = iDefaultBankAccount;
                    string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        // Debit to Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }

                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        //Debit to Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Cheque Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                        || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Other Payment", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                }
                #endregion
            }
            if (entVoucherDtlsPayment.Count > 0)
            {
                aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false, null);
            }
        }
        #endregion
    }
}
