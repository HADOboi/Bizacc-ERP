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
namespace atACC.ANI.Transactions
{
    public partial class PaymentDenominations : FormBase
    {
        #region Private Variable
        atACCContextEntities db;
        CurrencyHDR entCurrencyHdr;
        string sCurrencySymbol;
        string NumberFormat;
        #endregion
        #region Public Properties
        public decimal dcmTendered { get; set; }
        public decimal dcmChange { get; set; }
        public decimal dcmActualTendered { get; set; }
        public bool blnDisablePrint { get; set; }
        #endregion
        #region Constructor
        public PaymentDenominations(decimal _dcmNetAmount,string _NumberFormat,decimal _dcmPaid)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            NumberFormat = _NumberFormat;
            LoadSettings();
            lblNetAmount.Value = _dcmNetAmount;
            txtTendered.Value = _dcmPaid;
            lblChangeAmount.Value = _dcmNetAmount-_dcmPaid;
            dcmActualTendered = _dcmPaid;
            PopulateCurrencies();
            numkeypad.QtyButton.Enabled = false;
            numkeypad.RateButton.Enabled = false;
        }
        #endregion
        #region Private Methods
        private void LoadSettings()
        {
            //btnOK.Text = "OK \n [F12]";
            lblNetAmount.Format = NumberFormat;
            lblChangeAmount.Format = NumberFormat;
            txtTendered.Format = NumberFormat;
        }
        private void PopulateCurrencies()
        {
            entCurrencyHdr = db.CurrencyHDRs.Where(x => x.id == GlobalFunctions.CompanyCurrencyID).SingleOrDefault();
            sCurrencySymbol = entCurrencyHdr.Symbol;
            flowCurrency.Controls.Clear();
            List<Denomination> entDenominations = db.Denominations.OrderBy(x=>x.Value).ToList();
            if (entDenominations.Count > 0)
            {
                foreach (Denomination dnm in entDenominations)
                {
                    AddNumber((decimal)dnm.Value);
                }
                
            }
            if (GlobalFunctions.LoginUserID == (int)ENLoginUser.Admin)
            {
                LinkLabel lblMsg = new LinkLabel();
                lblMsg.AutoSize = true;
                lblMsg.Text = "Click here to add or remove denominations";
                lblMsg.Click += new EventHandler(lblMsg_Click);
                flowCurrency.Controls.Add(lblMsg);
            }
        }

        void lblMsg_Click(object sender, EventArgs e)
        {
            UIHelper _uihelper = new UIHelper();
          _uihelper.ActivateDialog((int)EnContextID.ADM_DenominationView);
          PopulateCurrencies();

        }
        private void AddNumber(decimal dcmNumber)
        {
            atExButton btnNumber = new atExButton();
            btnNumber.Text =dcmNumber.ToString(NumberFormat);
            btnNumber.TextAlign = ContentAlignment.MiddleCenter;
            btnNumber.Size = new Size(100, 40);
            btnNumber.FlatStyle = FlatStyle.Flat;
            btnNumber.FlatAppearance.BorderSize = 0;
            btnNumber.ForeColor = Color.White;
            btnNumber.BackColor =Color.FromArgb(0, 115, 198);
            btnNumber.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnNumber.Tag = dcmNumber;
            btnNumber.Click += (sndd, ee) =>
            {
                txtTendered.Value += btnNumber.Tag.ToString().ToDecimal();
            };
            flowCurrency.Controls.Add(btnNumber);
        }
        #endregion
        #region Control Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            dcmChange = lblChangeAmount.Value;
            if (dcmChange <0)
            {
                dcmTendered = lblNetAmount.Value;
            }
            else
            {
                dcmTendered = txtTendered.Value;
            }
            dcmActualTendered = txtTendered.Value;
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTendered.Value = 0;
            lblChangeAmount.Value = 0;
            txtTendered.Focus();
        }
        private void txtTendered_TextChanged(object sender, EventArgs e)
        {
            decimal _dcmChange =lblNetAmount.Value- txtTendered.Value ;
            lblChangeAmount.Value = _dcmChange;
            
        }

        private void PaymentDenominations_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F12:
                    btnOK_Click(sender, e);
                    break;
                case Keys.Escape:
                    btnCancel_Click(sender, e);
                    break;
                case Keys.PageDown:
                    blnDisablePrint = true;
                    btnOK_Click(sender, e);
                    break;
            }
        }
    }
}
