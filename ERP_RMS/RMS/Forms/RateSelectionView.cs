using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class RateSelectionView : Form
    {
        public DataRow drowItem { get; set; }
        bool blnFromInclusive = false;
        bool blnFromRate = false;
        public string SelectedModifiers { get; set; }
        string NumberFormat;
        DataTable dtModifiers;
        RateHelper _rateHelper;
        int iKottypeID;
        ENRateSelectionFocus rateSelectionFocus;
        public RateSelectionView(DataRow _drow,string _numberFormat,int _iKotTypeID,ENRateSelectionFocus _rateSelectionFocus)
        {
            InitializeComponent();
            NumberFormat = _numberFormat;

            drowItem = _drow;
            iKottypeID = _iKotTypeID;
            _rateHelper = new RateHelper();
            SelectedModifiers = drowItem["Modifiers"].ToString();
            FillDetails();
            CheckorUncheckModifiers();
            rateSelectionFocus = _rateSelectionFocus;
            

        }
        private void CheckorUncheckModifiers()
        {
            List<string> modifierList = SelectedModifiers.Split(',').ToList();
            foreach (Control ctrl in pnlModifiers.Controls)
            {
                if (ctrl is FocusButton)
                {
                    if (modifierList.Where(x => x.Trim().ToUpper() == ctrl.Text.Trim().ToUpper()).Any())
                    {
                        ((FocusButton)ctrl).Selected = true;
                    }
                }
            }
        }
        private void FillDetails()
        {
            lblfreeqtycap.Visible = Common.blnFreeQty;
            txtfreeqty.Visible = Common.blnFreeQty;
            txtspldiscount.Visible = Common.blnEnableSpecialDiscount;
            lblspldiscountcap.Visible = Common.blnEnableSpecialDiscount;
            lblvatcap.Visible = Common.blnEnableVAT;
            lblvatamount.Visible = Common.blnEnableVAT;

            picAddFree.Visible = Common.blnFreeQty;
            picSubFree.Visible = Common.blnFreeQty;

            lbltax1.Visible = Common.blnEnableTax1;
            lbltax1cap.Visible = Common.blnEnableTax1;
            lbltax2.Visible = Common.blnEnableTax2;
            lbltax2cap.Visible = Common.blnEnableTax2;
            lbltax3.Visible = Common.blnEnableTax3;
            lbltax3cap.Visible = Common.blnEnableTax3;

            lblgstcap.Visible = Common.blnEnableGST;
            lbltotalgst.Visible = Common.blnEnableGST;
            lblamount.Format = NumberFormat;
            lblvatamount.Format = NumberFormat;
            lbltotalgst.Format = NumberFormat;
            lblnetamount.Format = NumberFormat;
            txtspldiscount.Format = NumberFormat;
            txtrate.Format = NumberFormat;
            txtinclusiveRate.Format = NumberFormat;
            txtinclusiveRate.ReadOnly = !Common.blnUsrRateEdit;
            txtrate.ReadOnly = !Common.blnUsrRateEdit;
            lbltax1.Format = NumberFormat;
            lbltax2.Format = NumberFormat;
            lbltax3.Format = NumberFormat;
            txtqty.Format = NumberFormat;
            txtfreeqty.Format = NumberFormat;

            int iProductID = drowItem["FK_ProductID"].ToString().ToInt32();
            string sql = @"select id,Name,CF from TB_ADM_ProductUnits where FK_ProductID=" + iProductID + " order by Name asc";
            DataTable dtUnits = new DataTable();
            dtUnits = DbHelper.FillData(sql);
            pnlUnits.Controls.Clear();
            foreach(DataRow drow in dtUnits.Rows)
            {
                FocusButton btnUnit = new FocusButton();
                btnUnit.Text = drow["Name"].ToString();
                btnUnit.Size = new Size(150, 90);
                btnUnit.ForeColor = Color.FromArgb(61, 77, 125);
                btnUnit.Cursor = Cursors.Hand;
                btnUnit.BackColor = Color.LightGray;
                btnUnit.Margin = new Padding(7, 3, 0, 3);
                btnUnit.AllowMultiSelect = false;
                btnUnit.Font = new System.Drawing.Font("Open Sans", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnUnit.Tag = drow;
                btnUnit.Click += (sndd, ee) =>
                {
                    DataRow _selectedUnit = (DataRow)btnUnit.Tag;
                    if (_selectedUnit != null)
                    {
                        drowItem["FK_UnitID"] = _selectedUnit["id"].ToString().ToInt32();
                        if (Common.blnKOTTypeWiseRateSelection)
                        {
                            int? iRateID= Common.getRateIDFromKotType(iKottypeID);
                            if (iRateID != null)
                            {
                                drowItem["FK_RateID"] = iRateID;
                            }
                            else
                            {
                                drowItem["FK_RateID"] = DBNull.Value;
                            }
                        }
                        _rateHelper.ApplyRates(drowItem);
                        _rateHelper.TaxCalculations(drowItem);
                        txtrate.Value = drowItem["Rate"].ToString().ToDecimal();
                        txtinclusiveRate.Value= drowItem["InclusiveRate"].ToString().ToDecimal();
                        lblamount.Value = txtrate.Value * txtqty.Value;
                        lblvatamount.Value = drowItem["VATAmount"].ToString().ToDecimal();
                        lbltotalgst.Value = drowItem["CGSTAmount"].ToDecimal() + drowItem["SGSTAmount"].ToDecimal() + drowItem["IGSTAmount"].ToDecimal();
                        lbltax1.Value=drowItem["Tax1Amount"].ToString().ToDecimal();
                        lbltax2.Value = drowItem["Tax2Amount"].ToString().ToDecimal();
                        lbltax3.Value = drowItem["Tax3Amount"].ToString().ToDecimal();
                        lblnetamount.Value = drowItem["NetAmount"].ToString().ToDecimal();

                    }
                };
                pnlUnits.Controls.Add(btnUnit);
            }
            foreach(Control ctrl in pnlUnits.Controls)
            {
                if(ctrl is FocusButton)
                {
                    DataRow drow = (DataRow)ctrl.Tag;
                    if (drowItem["FK_UnitID"].ToString().ToInt32() == drow["id"].ToString().ToInt32())
                    {
                        ((FocusButton)ctrl).Selected = true;
                    }
                }
            }
            PopulateModifiers();
            txtqty.Value = drowItem["Qty"].ToString().ToDecimal();
            txtfreeqty.Value = drowItem["FreeQty"].ToString().ToDecimal();
            txtrate.Value = drowItem["Rate"].ToString().ToDecimal();
            txtinclusiveRate.Value = drowItem["InclusiveRate"].ToString().ToDecimal();
            lblamount.Value = drowItem["Amount"].ToString().ToDecimal();
            txtspldiscount.Value= drowItem["SpcialDiscount"].ToString().ToDecimal();
            lblvatamount.Value= drowItem["VATAmount"].ToString().ToDecimal();
            lbltotalgst.Value = drowItem["CGSTAmount"].ToDecimal() + drowItem["SGSTAmount"].ToDecimal() + drowItem["IGSTAmount"].ToDecimal();
            lbltax1.Value = drowItem["Tax1Amount"].ToString().ToDecimal();
            lbltax2.Value = drowItem["Tax2Amount"].ToString().ToDecimal();
            lbltax3.Value = drowItem["Tax3Amount"].ToString().ToDecimal();
            lblnetamount.Value= drowItem["NetAmount"].ToString().ToDecimal();
        }
        private void PopulateModifiers()
        {
            string sql = @"select ModifierName from TB_RMS_ProductModifiers where
                FK_ProductID=" + drowItem["FK_ProductID"].ToString().ToInt32() + " order by ModifierName";
            dtModifiers = new DataTable();
            dtModifiers = DbHelper.FillData(sql);
            pnlModifiers.Controls.Clear();
            
            foreach (DataRow drow in dtModifiers.Rows)
            {
                FocusButton btnFocus = new FocusButton();
                btnFocus.AllowMultiSelect = true;
                btnFocus.BackColor = System.Drawing.Color.Gainsboro;
                btnFocus.FlatAppearance.BorderSize = 0;
                btnFocus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
                btnFocus.Name = "btnDriveThru";
                btnFocus.Selected = false;
                btnFocus.UseVisualStyleBackColor = false;
                btnFocus.Text= drow["ModifierName"].ToString();
                btnFocus.Tag = drow;
                btnFocus.Name= "chk" + drow["ModifierName"].ToString();
                btnFocus.Size = new Size(150, 120);
                pnlModifiers.Controls.Add(btnFocus);

            }
        }
        private void Calculate()
        {
            lblamount.Value = txtrate.Value * txtqty.Value;
            _rateHelper.TaxCalculations(drowItem,true, blnFromRate);
            if (blnFromInclusive)
            {
                txtrate.Value = drowItem["Rate"].ToString().ToDecimal();
                blnFromInclusive = false;
            }

            lblamount.Value = txtrate.Value * txtqty.Value;
            lblvatamount.Value = drowItem["VATAmount"].ToString().ToDecimal();
            lbltax1.Value = drowItem["Tax1Amount"].ToString().ToDecimal();
            lbltax2.Value = drowItem["Tax2Amount"].ToString().ToDecimal();
            lbltax3.Value = drowItem["Tax3Amount"].ToString().ToDecimal();
            lbltotalgst.Value = drowItem["CGSTAmount"].ToDecimal() + drowItem["SGSTAmount"].ToDecimal() + drowItem["IGSTAmount"].ToDecimal();
            lblnetamount.Value = drowItem["NetAmount"].ToString().ToDecimal();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SelectedModifiers = "";
            foreach (Control ctrl in pnlModifiers.Controls)
            {
                if (ctrl is FocusButton)
                {
                    if (((FocusButton)ctrl).Selected)
                    {
                        SelectedModifiers += ctrl.Text + ",";
                    }
                }
            }
            if (SelectedModifiers != "")
            {
                SelectedModifiers = SelectedModifiers.Substring(0, SelectedModifiers.Length - 1);
            }
            drowItem["Modifiers"] = SelectedModifiers;
            drowItem["ProductName"] = drowItem["ActualPName"].ToString() + Environment.NewLine + SelectedModifiers;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtqty_Validating(object sender, CancelEventArgs e)
        {
            drowItem["Qty"] = txtqty.Value;
            Calculate();
        }

        private void txtrate_Validating(object sender, CancelEventArgs e)
        {
            blnFromInclusive = false;
            blnFromRate = true;
            drowItem["Rate"] = txtrate.Value;
            drowItem["InclusiveRate"] = txtrate.Value;
            Calculate();
            txtinclusiveRate.Value = drowItem["InclusiveRate"].ToString().ToDecimal();
            blnFromRate = false;
        }

        private void txtspldiscount_Validated(object sender, EventArgs e)
        {
            drowItem["SpcialDiscount"] = txtspldiscount.Value;
            Calculate();
        }

        private void txtfreeqty_Validating(object sender, CancelEventArgs e)
        {
            drowItem["FreeQty"] = txtfreeqty.Value;
        }

        private void txtspldiscount_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                drowItem["SpcialDiscount"] = txtspldiscount.Value;
                Calculate();
                btnOK_Click(sender, e);
            }
        }

        private void txtrate_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return && !Common.blnEnableSpecialDiscount)
            {
                drowItem["Rate"] = txtrate.Value;
                Calculate();
                btnOK_Click(sender, e);
            }
        }

        private void txtqty_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtfreeqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseMove(object sender, MouseEventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void RateSelectionView_Load(object sender, EventArgs e)
        {
           
        }

        private void RateSelectionView_Shown(object sender, EventArgs e)
        {
            switch (rateSelectionFocus)
            {
                case ENRateSelectionFocus.Qty:
                    txtqty.Focus();
                    break;
                case ENRateSelectionFocus.FreeQty:
                    txtfreeqty.Focus();
                    break;
                case ENRateSelectionFocus.Rate:
                    txtrate.Focus();
                    break;
                case ENRateSelectionFocus.Discount:
                    txtspldiscount.Focus();
                    break;
            }
        }

        private void txtinclusiveRate_Validating(object sender, CancelEventArgs e)
        {
            blnFromInclusive = true;
            blnFromRate = false;
            drowItem["InclusiveRate"] = txtinclusiveRate.Value;
            txtrate.Value = drowItem["Rate"].ToString().ToDecimal();
            Calculate();
        }

        private void picAddQty_Click(object sender, EventArgs e)
        {
            txtqty.Text = (txtqty.Text.ToInt32() + 1).ToString();
        }

        private void picSubQty_Click(object sender, EventArgs e)
        {
            if (txtqty.Text.ToInt32() <= 1) { return; }
            txtqty.Text= (txtqty.Text.ToInt32() - 1).ToString();
        }

        private void picAddFree_Click(object sender, EventArgs e)
        {
            txtfreeqty.Text = (txtfreeqty.Text.ToInt32() + 1).ToString();
        }

        private void picSubFree_Click(object sender, EventArgs e)
        {
            if (txtfreeqty.Text.ToInt32() <= 1) { return; }
            txtfreeqty.Text = (txtfreeqty.Text.ToInt32() - 1).ToString();
        }
    }
}
