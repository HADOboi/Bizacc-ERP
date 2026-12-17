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
    public partial class CurrencyView : DialogBase
    {
        #region Constructor
        public CurrencyView()
        {
            InitializeComponent();
            _db = atContext.CreateContext();
			_Lib = new CommonLibClasses();
            iContextID = (int)EnContextID.ADM_CurrencyView;
        }

        #endregion

        #region private variables
        ComboBox _cb;
        List<CurrencyHDR> _SourceCurrencyHDRs;
        List<CurrencyHDR> _DestinationCurrencyHDRs;
        List<CurrencyDTL> _CurrencyDTLs;
        List<CurrencyDTL> _OldCurrencyDTLs;
        atACCContextEntities _db;
        CommonLibClasses _Lib;
        #endregion

        #region Private Methods
        private void Clear()
        {
            try
            {
                foreach (Control item in pnlSourceCurrency.Controls)
                {
                    if (item.GetType() == typeof(ComboBoxExt))
                    {
                        ((ComboBoxExt)item).SelectedIndex = -1;
                    }
                    else if (item.GetType() == typeof(TextBoxExt))
                    {
                        ((TextBoxExt)item).Clear();
                    }
                }
                initEntities();
                BindGrid();
                SetCompanyCurrencyAsSourceCurrency();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                bindCurrency.DataSource = null;
                dgDetails.DataSource = null;
                bindCurrency.DataSource = _CurrencyDTLs;
                dgDetails.DataSource = bindCurrency;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void initEntities()
        {
            try
            {
                _SourceCurrencyHDRs = _db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                _DestinationCurrencyHDRs = new List<CurrencyHDR>(_SourceCurrencyHDRs);
                _CurrencyDTLs = new List<CurrencyDTL>();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                _Lib.fnFillCombo(ref cmbSourceCountry, _SourceCurrencyHDRs, "Description", "id");
                _Lib.fnFillCombo(ref Col_DestinationCountry, _SourceCurrencyHDRs, "Description", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FillDestinationCurrencyDetails(int iDestinationCountryID)
        {
            try
            {
                var eHdr = _db.CurrencyHDRs.Where(x => x.id == iDestinationCountryID).FirstOrDefault();
                if (eHdr != null)
                {
                    CurrencyDTL eDtl = (CurrencyDTL)dgDetails.CurrentRow.DataBoundItem;
                    if (eDtl != null)
                    {
                        eDtl.Code = eHdr.Code;
                        eDtl.Name = eHdr.Name;
                        eDtl.Change = eHdr.Change;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private void FillSourceCurrencyDetails()
        {
            try
            {
                int iSelectedCountryid = Convert.ToString(cmbSourceCountry.SelectedValue).ToInt32();
                CurrencyHDR eCurrencyHdr = _db.CurrencyHDRs.Where(x => x.id == iSelectedCountryid).SingleOrDefault();
                if (eCurrencyHdr != null)
                {
                    txtSourceCurrency.Text = eCurrencyHdr.Name;
                    txtSorceFU.Text = eCurrencyHdr.Change;
                    txtISOCode.Text = eCurrencyHdr.Code;
                    txtSourceSymbol.Text = eCurrencyHdr.Symbol;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void cmbSourceCountry_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSourceCountry.ValueMember != "")
                {
                    int iSourceCountry = cmbSourceCountry.SelectedValue == null ? 0 : cmbSourceCountry.SelectedValue.ToString2().ToInt32();
                    ReloadData(iSourceCountry);
					FillSourceCurrencyDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void SetCompanyCurrencyAsSourceCurrency()
        {
            try
            {
                Company company = _db.Companies.First();
                if (company != null)
                {
                    cmbSourceCountry.SelectedValue = company.FK_Currency;
                    FillSourceCurrencyDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void CurrencyView_atInitialise()
        {
            try
            {
                initEntities();
                PopulateCombos();
                BindGrid();
                Clear();
                MinimizeButton.Visible = false;
                MaximizeButton.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool CurrencyView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                #region Removing Deleted Grid Items
                var aOld = _OldCurrencyDTLs.Select(x => new { id = x.id });
                var aNew = _CurrencyDTLs.Select(y => new { id = y.id });
                var deletedItems = aOld.Except(aNew);
                foreach (var deletedItem in deletedItems)
                {
                    CurrencyDTL delItem = _OldCurrencyDTLs.Where(x => x.id == deletedItem.id).First();
                    _db.CurrencyDTLs.DeleteObject(delItem);
                    _CurrencyDTLs.Remove(delItem);
                }
                #endregion

                #region saving Currency DTL Entity
                foreach (CurrencyDTL eDtl in _CurrencyDTLs)
                {
                    if (eDtl.FK_DestinationCountryID != null && eDtl.ExRate != null)
                    {
                        eDtl.ContextID = (int)EnContextID.ADM_CurrencyView;
                        eDtl.LocationID = GlobalFunctions.LoginLocationID;
                        eDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        eDtl.FK_CurrencyHdrID = cmbSourceCountry.SelectedValue.ToString2().ToInt32();

                        if (IsNewCurrencyDTL(eDtl.id))
                        {
                            _db.CurrencyDTLs.AddObject(eDtl);
                        }
                        else
                        {
                            _db.ObjectStateManager.ChangeObjectState(eDtl, System.Data.EntityState.Modified);
                        }
                    }
                }
                _db.SaveChanges();
                Clear();

                return true;

                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
		private bool IsNewCurrencyDTL(int iCurrencyDtlID)
		{
            try
            {
                return _db.CurrencyDTLs.Where(x => x.id == iCurrencyDtlID).ToList().Count() == 0;
            }
            catch (Exception)
            {
                throw;
            }
		}
        private bool CurrencyView_atValidate(object source)
        {
            try
            {
                if (cmbSourceCountry.SelectedValue == null) 
				{ 
					errProvider.SetError(txtSourceCurrency, MessageKeys.MsgSourceCurrencyMustBeSelected); 
					return false; 
				}

                if (_CurrencyDTLs.ToList().Count <= 0)
                {
                    errProvider.SetError(dgDetails, MessageKeys.MsgAtleastOneRowMustBeEntered);
                    return false;
                }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    if (!ValidateRow(drow.Index))
                    {
                        return false;
                    }
                    else
                    {
                        drow.ErrorText = "";
                    }
                }
				foreach(DataGridViewRow drow1 in dgDetails.Rows)
				{
					foreach(DataGridViewRow drow2 in dgDetails.Rows)
					{
						drow2.ErrorText = "";
						CurrencyDTL dtl1 = (CurrencyDTL) drow1.DataBoundItem;
						CurrencyDTL dtl2 = (CurrencyDTL) drow2.DataBoundItem;

						if(dtl1 != null && dtl2 != null)
						{
							if(dtl1.id != dtl2.id && dtl1.FK_DestinationCountryID == dtl2.FK_DestinationCountryID)
							{
								drow2.ErrorText = MessageKeys.MsgSameDestinationCountrySelectedMoreThanOne;
								return false;
							}
						}
					}
				}
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CurrencyView_atCancelClick(object source, CancelClickEventArgs e)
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
        #endregion

        #region Grid Events
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    _cb = (DataGridViewComboBoxEditingControl)e.Control;
					_cb.SelectedValueChanged -= new EventHandler(_cb_SelectedValueChanged);
					_cb.SelectedValueChanged += new EventHandler(_cb_SelectedValueChanged);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

		void _cb_SelectedValueChanged(object sender, EventArgs e)
		{
			if(_cb.ValueMember == "") { return; }
			if(dgDetails.CurrentCell.OwningColumn.Name == Col_DestinationCountry.Name)
			{
				FillDestinationCurrencyDetails(_cb.SelectedValue.ToString2().ToInt32());
			}
		}
        private void dgDetails_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                ValidateRow(e.RowIndex);
            }
            catch (Exception)
            {
                throw;
            }
        }
		private bool ValidateRow(int iRowIndex)
		{
            try
            {
                dgDetails.Rows[iRowIndex].ErrorText = string.Empty;
                dgDetails.EndEdit();
                CurrencyDTL currencyDTL = (CurrencyDTL)dgDetails.Rows[iRowIndex].DataBoundItem;

                if (currencyDTL != null)
                {
                    if (currencyDTL.FK_DestinationCountryID == null)
                    {
                        dgDetails.Rows[iRowIndex].ErrorText = MessageKeys.MsgAccountMustBeSelected;
                        return false;
                    }
                    if (currencyDTL.ExRate == 0 || currencyDTL.ExRate == null)
                    {
                        dgDetails.Rows[iRowIndex].ErrorText = MessageKeys.MsgEnterExchangeRate;
                        return false;
                    }
                    return true;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void ReloadData(int iSourceCurrencyID)
		{
            try
            {
                _db = atContext.CreateContext();
                var CurrentDtl = (from dtls in _db.CurrencyDTLs
                                  join hdr in _db.CurrencyHDRs on dtls.FK_DestinationCountryID equals hdr.id
                                  where dtls.FK_CurrencyHdrID == iSourceCurrencyID
                                  select new { dtls, hdr }).ToList();
                CurrentDtl.ForEach(x =>
                {
                    x.dtls.Code = x.hdr.Code;
                    x.dtls.Name = x.hdr.Name;
                    x.dtls.Change = x.hdr.Change;
                });
                _CurrencyDTLs = CurrentDtl.Select(x => x.dtls).ToList();
                _OldCurrencyDTLs = new List<CurrencyDTL>(_CurrencyDTLs);
                BindGrid();
            }
            catch (Exception)
            {
                throw;
            }
		}
        #endregion
    }
}
