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
using atACCFramework;
using atACC.Common.SubForms;
namespace atACC.ADM.Tools
{
    public partial class PriceCodeView : FormBase
    {
        #region Constructor
        public PriceCodeView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtDot.Text.Trim() == "") { errPrvdr.SetError(txtDot, MessageKeys.MsgCodeCannotBeBlank); txtDot.Focus(); return; }
            if (txtZero.Text.Trim() == "") { errPrvdr.SetError(txtZero, MessageKeys.MsgCodeCannotBeBlank); txtZero.Focus(); return; }
            if (txtOne.Text.Trim() == "") { errPrvdr.SetError(txtOne, MessageKeys.MsgCodeCannotBeBlank); txtOne.Focus(); return; }
            if (txtTwo.Text.Trim() == "") { errPrvdr.SetError(txtTwo, MessageKeys.MsgCodeCannotBeBlank); txtTwo.Focus(); return; }
            if (txtThree.Text.Trim() == "") { errPrvdr.SetError(txtThree, MessageKeys.MsgCodeCannotBeBlank); txtThree.Focus(); return; }
            if (txtFour.Text.Trim() == "") { errPrvdr.SetError(txtFour, MessageKeys.MsgCodeCannotBeBlank); txtFour.Focus(); return; }
            if (txtFive.Text.Trim() == "") { errPrvdr.SetError(txtFive, MessageKeys.MsgCodeCannotBeBlank); txtFive.Focus(); return; }
            if (txtSix.Text.Trim() == "") { errPrvdr.SetError(txtSix, MessageKeys.MsgCodeCannotBeBlank); txtSix.Focus(); return; }
            if (txtSeven.Text.Trim() == "") { errPrvdr.SetError(txtSeven, MessageKeys.MsgCodeCannotBeBlank); txtSeven.Focus(); return; }
            if (txtEight.Text.Trim() == "") { errPrvdr.SetError(txtEight, MessageKeys.MsgCodeCannotBeBlank); txtEight.Focus(); return; }
            if (txtNine.Text.Trim() == "") { errPrvdr.SetError(txtNine, MessageKeys.MsgCodeCannotBeBlank); txtNine.Focus(); return; }
            List<string> codes = new List<string>();
            codes.Add(txtDot.Text);
            codes.Add(txtZero.Text);
            codes.Add(txtOne.Text); 
            codes.Add(txtTwo.Text);
            codes.Add(txtThree.Text);
            codes.Add(txtFour.Text);
            codes.Add(txtFive.Text);
            codes.Add(txtSix.Text);
            codes.Add(txtSeven.Text);
            codes.Add(txtEight.Text);
            codes.Add(txtNine.Text);
            var duplicateKeys = codes.GroupBy(x => x.ToUpper())
                        .Where(group => group.Count() > 1)
                        .Select(group => group.Key.ToUpper());
            if (duplicateKeys.Any())
            {
                atMessageBox.Show(MessageKeys.MsgDuplicateValuesNotAllowed);
                return;
            }

            using (atACCContextEntities db = atContext.CreateContext())
            {
                try
                {
                    List<PriceCode> entPriceCodes = db.PriceCodes.ToList();
                    foreach (PriceCode priceCode in entPriceCodes)
                    {
                        switch (priceCode.Digit)
                        {
                            case ".":
                                priceCode.Code = txtDot.Text.Trim();
                                break;
                            case "0":
                                priceCode.Code = txtZero.Text.Trim();
                                break;
                            case "1":
                                priceCode.Code = txtOne.Text.Trim();
                                break;
                            case "2":
                                priceCode.Code = txtTwo.Text.Trim();
                                break;
                            case "3":
                                priceCode.Code = txtThree.Text.Trim();
                                break;
                            case "4":
                                priceCode.Code = txtFour.Text.Trim();
                                break;
                            case "5":
                                priceCode.Code = txtFive.Text.Trim();
                                break;
                            case "6":
                                priceCode.Code = txtSix.Text.Trim();
                                break;
                            case "7":
                                priceCode.Code = txtSeven.Text.Trim();
                                break;
                            case "8":
                                priceCode.Code = txtEight.Text.Trim();
                                break;
                            case "9":
                                priceCode.Code = txtNine.Text.Trim();
                                break;
                        }
                        db.ObjectStateManager.ChangeObjectState(priceCode, EntityState.Modified);
                    }
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.Message);
                    ExceptionManager.Publish(ex);
                    return;
                }
            }
            atMessageBox.Show(MessageKeys.MsgPriceCodeUpdated);
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void PriceCodeView_Load(object sender, EventArgs e)
        {
            atACCContextEntities db = atContext.CreateContext();
            List<PriceCode> entPriceCodes = db.PriceCodes.ToList();
            foreach (PriceCode priceCode in entPriceCodes)
            {
                switch (priceCode.Digit)
                {
                    case ".":
                        txtDot.Text = priceCode.Code;
                        break;
                    case "0":
                        txtZero.Text = priceCode.Code;
                        break;
                    case "1":
                        txtOne.Text = priceCode.Code;
                        break;
                    case "2":
                        txtTwo.Text = priceCode.Code;
                        break;
                    case "3":
                        txtThree.Text = priceCode.Code;
                        break;
                    case "4":
                        txtFour.Text = priceCode.Code;
                        break;
                    case "5":
                        txtFive.Text = priceCode.Code;
                        break;
                    case "6":
                        txtSix.Text = priceCode.Code;
                        break;
                    case "7":
                        txtSeven.Text = priceCode.Code;
                        break;
                    case "8":
                        txtEight.Text = priceCode.Code;
                        break;
                    case "9":
                        txtNine.Text = priceCode.Code;
                        break;
                }
            }
        }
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
        #endregion
    }
}
