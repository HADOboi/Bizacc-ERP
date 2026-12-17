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
    public partial class ApplyHSNCode : DialogBase
    {
        #region Constructor
        public ApplyHSNCode()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        ProductVRL entProductVRL;
        #endregion

        #region Populate Events
        private void PopualteProductGroup()
        {
            try
            {
                CmbProductGroup.DataSource = db.ProductGroups.ToList();
                CmbProductGroup.DisplayMember = "Name";
                CmbProductGroup.ValueMember = "id";
                CmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void ApplyHSNCode_Load(object sender, EventArgs e)
        {
            try
            {
                db = atContext.CreateContext();
                rbtApplySelectedGrp.Checked = true;
                PopualteProductGroup();
                rbtAll.Checked = true;
                btnSelected.Left = rbtAll.Left;
                rbtApplytoAll.Checked = true;
                MinimizeButton.Visible = MaximizeButton.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = false;
                txtProductName.Text = "";
                CmbProductGroup.SelectedIndex = -1;
                btnSelected.Left = rbtAll.Left;
                btnSelected.Width = rbtAll.Width;
                rbtApplyToBlank.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = true;
                grpGroupwise.Enabled = false;
                CmbProductGroup.SelectedIndex = -1;
                btnSelected.Left = rbtProductwise.Left;
                btnSelected.Width = rbtProductwise.Width;
                txtProductName.Focus();
                rbtApplyToBlank.Enabled = false;
                rbtApplytoAll.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = true;
                txtProductName.Text = "";
                btnSelected.Left = rbtGroupwise.Left;
                btnSelected.Width = rbtGroupwise.Width;
                CmbProductGroup.Focus();
                rbtApplyToBlank.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ApplyHSNCodeToProduct(int ProductID)
        {
            try
            {
                db = atContext.CreateContext();
                if (txtHSNCode.Text != string.Empty)
                {
                    entProductVRL = db.ProductVRLs.Where(x => x.FK_ProductID == ProductID).SingleOrDefault();
                    entProductVRL.HSNCode = txtHSNCode.Text;
                    db.ObjectStateManager.ChangeObjectState(entProductVRL, EntityState.Modified);
                }
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool ApplyHSNCode_atValidate(object source)
        {
            if (rbtProductwise.Checked && txtProductName.Text.Trim() == string.Empty)
            {
                errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
                txtProductName.Focus();
                return false;
            }
            else if (rbtGroupwise.Checked && CmbProductGroup.Text.Trim() == string.Empty)
            {
                errProvider.SetError(CmbProductGroup, MessageKeys.MsgGroupMustBeSelected);
                CmbProductGroup.Focus();
                return false;
            }
            if (txtHSNCode.Text.Trim() == string.Empty)
            {
                errProvider.SetError(txtHSNCode, MessageKeys.MsgMustBeEntered);
                txtHSNCode.Focus();
                return false;
            }
            return true;
        }
        private bool ApplyHSNCode_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                if (txtProductName.Text != "")
                {
                    ApplyHSNCodeToProduct(txtProductName.Tag.ToString2().ToInt32());
                }
                else if (CmbProductGroup.SelectedValue != null)
                {
                    ANIHelper anihelper = new ANIHelper();
                    List<Product> products = new List<Product>();
                    if (rbtApplySelectedGrp.Checked)
                    {
                        int iGroupID = CmbProductGroup.SelectedValue.ToString2().ToInt32();
                        if (rbtApplytoAll.Checked)
                        {
                            products = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).ToList();
                        }
                        if (rbtApplyToBlank.Checked)
                        {
                            products  = (from pr in db.Products
                                         join vrl in db.ProductVRLs on pr.id equals vrl.FK_ProductID
                                         where (vrl.HSNCode == "" && pr.FK_ProductGroupID == iGroupID)
                                         select pr).ToList();
                        }
                    }
                    else
                    {
                        if (rbtApplytoAll.Checked)
                        {
                            products = anihelper.GetProducts(CmbProductGroup.SelectedValue.ToString2().ToInt32());
                        }
                        if (rbtApplyToBlank.Checked)
                        {
                            List<Product> entProduct = anihelper.GetProducts(CmbProductGroup.SelectedValue.ToString2().ToInt32());

                            products = (from pr in entProduct.ToList()
                                        join vrl in db.ProductVRLs on pr.id equals vrl.FK_ProductID
                                        where (vrl.HSNCode == "")
                                        select pr).ToList();
                        }
                    }
                    foreach (Product product in products)
                    {
                        ApplyHSNCodeToProduct(product.id);
                    }
                }
                else if (rbtAll.Checked == true)
                {
                    List<Product> p = new List<Product>();
                    if (rbtApplytoAll.Checked)
                    {
                        p = db.Products.ToList();
                    }
                    if (rbtApplyToBlank.Checked)
                    {
                        p = (from pr in db.Products
                             join vrl in db.ProductVRLs on pr.id equals vrl.FK_ProductID
                             where (vrl.HSNCode == "")
                             select pr).ToList();
                    }
                    foreach (Product product in p)
                    {
                        ApplyHSNCodeToProduct(product.id);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion
    }
}
