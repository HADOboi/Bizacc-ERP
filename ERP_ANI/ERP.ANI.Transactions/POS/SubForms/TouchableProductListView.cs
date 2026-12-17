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
    public partial class TouchableProductListView : FormBase
    {
        #region Private variable
        int iCurrentGroupID;
        int iProductsPerPage;
        int iProductWidth;
        int iProductHeight;
        int iGroupWidth;
        int iNoofPages;
        atACCContextEntities db;
        List<ProductGroup> entProductGroups;
        List<Product> entproducts;
        public POSView _posView;
        public Point downPoint = Point.Empty;
        int SelectedBatchID;
        #endregion

        #region Constructor
        public TouchableProductListView(POSView objPosView)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            
            dgItems.AutoGenerateColumns = false;
            _posView = objPosView;
            
        }
        #endregion

        #region private methods
        private void BindGrid()
        {
            dgItems.DataSource = null;
            bindDTL.DataSource = null;
            bindDTL.DataSource = GlobalFunctions.entPOSDtls;
            dgItems.DataSource = bindDTL;
            colFreeQty.Visible = btnFree.Visible = GlobalFunctions.blnFreeIssues;
            SelectLastRow();
            SelectColumn();
        }
        private void SelectLastRow()
        {
            try
            {
                if (dgItems.Rows.Count <= 0) { return; }
                dgItems.ClearSelection();
                int nRowIndex = dgItems.Rows.Count - 1;
                int nColumnIndex = colQty.Index;
                dgItems.Rows[nRowIndex].Cells[nColumnIndex].Selected = true;
                dgItems.CurrentCell = dgItems.Rows[nRowIndex].Cells[nColumnIndex];
                //In case if you want to scroll down as well.
                dgItems.FirstDisplayedScrollingRowIndex = nRowIndex;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private POSDTL getCurrent()
        {
            try
            {

                if (dgItems.CurrentRow != null)
                {
                    POSDTL posDTL = (POSDTL)dgItems.CurrentRow.DataBoundItem;
                    return posDTL;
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
        private void LoadGroups()
        {
            entProductGroups = db.ProductGroups.OrderBy(x=>x.Name).ToList();
            foreach (ProductGroup prdGroup in entProductGroups)
            {
                POSButtonTouch btnGroup = new POSButtonTouch();
                btnGroup.Text = prdGroup.Name;
                btnGroup.Tag = prdGroup.id;
                //btnGroup.FlatStyle = FlatStyle.Flat; 
                //btnGroup.FlatAppearance.BorderSize = 0;
                btnGroup.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnGroup.ForeColor = Color.FromArgb(254, 245, 188);
                btnGroup.BackColor = Color.DimGray;
                btnGroup.Size = new Size(iGroupWidth, 65);
                btnGroup.Clicked += (snd, e) =>
                {
                    int iGroupID = btnGroup.Tag.ToString().ToInt32();
                    iCurrentGroupID = iGroupID;
                    int itemCount = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).Count();
                    LoadPages(itemCount);
                    entproducts = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).OrderBy(x => x.Name).Take(iProductsPerPage).ToList();
                    LoadProducts();
                    lblProduct.Text = "Product list under " + btnGroup.Text;
                    txtItem.Focus();
                };
                flowGroup.Controls.Add(btnGroup);
            }

            fillInitialGroup(entProductGroups.FirstOrDefault().id);
        }
        private void fillInitialGroup(int iGroupID)
        {
            iCurrentGroupID = iGroupID;
            string sGroupName= db.ProductGroups.Where(x => x.id == iGroupID).Select(x => x.Name).SingleOrDefault();
            int itemCount = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).Count();
            LoadPages(itemCount);
            entproducts = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).OrderBy(x => x.Name).Take(iProductsPerPage).ToList();
            LoadProducts();
            lblProduct.Text = "Product list under " + sGroupName;
            txtItem.Focus();
        }
        private void LoadPages(int itemCount)
        {
            decimal dcmNoofPages = (decimal)itemCount / (decimal)iProductsPerPage;
            decimal dcrounded = dcmNoofPages - Math2.Round(dcmNoofPages, 0);
            if (dcrounded != 0)
            {
                dcmNoofPages = dcmNoofPages + 1;
            }
            iNoofPages = (int)dcmNoofPages;
            flowpages.Controls.Clear();
            for (int i = 1; i <= iNoofPages; i++)
            {
                atPOSButton btnPage = new atPOSButton();
                btnPage.Text = i.ToString();
                btnPage.Size = new Size(65, 60);
                //btnPage.FlatStyle = FlatStyle.Flat;
                //btnPage.FlatAppearance.BorderSize = 0;
                btnPage.BackColor = Color.FromArgb(61, 77, 125);
                btnPage.ForeColor = Color.White;
                btnPage.Click += (sdd, ee) =>
                {
                    int iPageNumber = btnPage.Text.ToInt32();
                    if (txtItem.Text.Trim() != "")
                    {
                        entproducts = db.Products.Where(x => x.FK_ProductGroupID == iCurrentGroupID
                        && (x.Code.Contains(txtItem.Text) || x.Name.Contains(txtItem.Text) )
                        )
                          .OrderBy(x => x.Name)
                          .Skip((iPageNumber - 1) * iProductsPerPage)
                          .Take(iProductsPerPage).ToList();
                    }
                    else
                    {
                        entproducts = db.Products.Where(x => x.FK_ProductGroupID == iCurrentGroupID)
                            .OrderBy(x => x.Name)
                            .Skip((iPageNumber - 1) * iProductsPerPage)
                            .Take(iProductsPerPage).ToList();
                    }
                    LoadProducts();
                    txtItem.Focus();
                };
                flowpages.Controls.Add(btnPage);
            }
        }
        private void LoadProducts()
        {

            flowProducts.Controls.Clear();
           
            foreach (Product product in entproducts)
            {
                POSButtonTouch btnProduct = new POSButtonTouch();
                btnProduct.Text = product.Name;
                
             //   btnProduct.FlatStyle = FlatStyle.Flat;
              //  btnProduct.FlatAppearance.BorderSize = 0;
                btnProduct.ForeColor = Color.FromArgb(61, 77, 125);
                btnProduct.BackColor = Color.WhiteSmoke;
                btnProduct.Margin = new Padding(7, 5, 0, 3);
                btnProduct.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnProduct.Size = new Size(iProductWidth, iProductHeight);
                btnProduct.Tag = product;
                
                if (GlobalFunctions.blnProductImageInPOSButton)
                {
                    ProductVRL pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == product.id).SingleOrDefault();
                    if (pvrl != null && pvrl.ProductImage != null)
                    {
                        
                        btnProduct.ProductImage = ANIHelper.byteArrayToImage(pvrl.ProductImage);
                        //btnProduct.BackgroundImageLayout = ImageLayout.Stretch;
                        //btnProduct.TextAlign = ContentAlignment.BottomCenter;
                        //btnProduct.FlatAppearance.BorderSize = 1;

                    }
                    else
                    {
                        btnProduct.ProductImage = null;
                    }
                }
                btnProduct.Clicked += (sndd, ee) =>
                {
                    Product _selectedProduct = (Product)btnProduct.Tag;
                    if (_posView != null)
                    {
                        if (GlobalFunctions.blnBatchSelectionInPOS)
                        {
                            //List<ProductBatch> _entProductBatch = db.ProductBatches.Where(x => x.FK_ProductID == _selectedProduct.id).ToList();
                            List<BatchClass> _entProductBatch = POSCommon.GetBatchClass(_selectedProduct.id, _posView.btnDepo.Tag.ToInt32());
                            if (_entProductBatch.Count > 0)
                            {
                                BatchSelectionPOSView frmBatch = new BatchSelectionPOSView(_entProductBatch, product.id, product.Name, ENMVMTTransactionType.POS);
                                if (frmBatch.ShowDialog() == DialogResult.OK)
                                {
                                    SelectedBatchID = frmBatch.SelectedBatchID;
                                    _posView.AddProductsWithBatchFromTouch(_selectedProduct.id, SelectedBatchID);
                                }
                            }
                            else
                            {
                                _posView.AddProductsFromTouch(_selectedProduct.id);
                            }
                        }
                        else
                        {
                            _posView.AddProductsFromTouch(_selectedProduct.id);
                        }
                        BindGrid();
                        
                    }
                    txtItem.Focus();
                };
                flowProducts.Controls.Add(btnProduct);
            }
        }
        #endregion

        #region Form Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lblProduct_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void lblProduct_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void lblProduct_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
          
            int itemCount = db.Products.Where(x => x.FK_ProductGroupID == iCurrentGroupID
             && (x.Code.Contains(txtItem.Text) || x.Name.Contains(txtItem.Text))
            ).Count();
            LoadPages(itemCount);
            entproducts = db.Products.Where(x => x.FK_ProductGroupID == iCurrentGroupID
                      && (x.Code.Contains(txtItem.Text) || x.Name.Contains(txtItem.Text))
                      )
                        .OrderBy(x => x.Name).Take(iProductsPerPage).ToList();
            LoadProducts();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnFinish_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentCell != null)
            {
                bool isFree = dgItems.CurrentCell.OwningColumn.Name == colFreeQty.Name;
                _posView.PlusQtyFromTouch(dgItems.CurrentCell.RowIndex, isFree);
                BindGrid();
                dgItems.CurrentCell = dgItems.Rows[dgItems.CurrentCell.RowIndex].Cells[isFree ? colFreeQty.Index : colQty.Index];
            }
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentCell != null)
            {
                bool isFree = dgItems.CurrentCell.OwningColumn.Name == colFreeQty.Name;
                _posView.MinusQtyFromTouch(dgItems.CurrentCell.RowIndex, isFree);
                BindGrid();
                dgItems.CurrentCell = dgItems.Rows[dgItems.CurrentCell.RowIndex].Cells[isFree ? colFreeQty.Index : colQty.Index];
            }
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentCell != null)
            {
                _posView.RemoveRowFromTouch(dgItems.CurrentCell.RowIndex);
                BindGrid();
            }
        }

        private void btnFree_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentCell != null)
            {
                _posView.FreeQtyFromTouch(dgItems.CurrentCell.RowIndex);
                BindGrid();
                SelectColumn();
            }
        }

        private void SelectColumn()
        {
            POSDTL posDTL = getCurrent();
            if (posDTL != null)
            {
                if (posDTL.Qty != 0)
                    dgItems.CurrentCell = dgItems.Rows[dgItems.CurrentCell.RowIndex].Cells[colQty.Index];
                else
                    dgItems.CurrentCell = dgItems.Rows[dgItems.CurrentCell.RowIndex].Cells[colFreeQty.Index];
            }
        }
        #endregion

        private void TouchableProductListView_Load(object sender, EventArgs e)
        {
            iProductWidth = 140;
            iProductHeight = 115;
            iProductsPerPage = (flowProducts.Width / (iProductWidth + 5)) * (flowProducts.Height / (iProductHeight + 5));
            iGroupWidth = flowGroup.Width - 25;
            LoadGroups();
            BindGrid();
        }

        private void dgItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgItems.CurrentCell != null)
            {
                _posView.ChangeQtyFromTouch(getCurrent());
                BindGrid();
            }
        }

        
    }
}
