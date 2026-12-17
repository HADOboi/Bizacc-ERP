using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using atACC.CommonExtensions;
using System.Data.SqlClient;
namespace RMS.Forms
{
    public partial class ItemSearchPOSView : System.Windows.Forms.Form
    {
        #region Private Variables
        List<ProductSearchClass> entCurrent;
        DataTable dtSearchResult;
        int _iDepoID;
        string NumberFormat;
        string QtyFormat;
        #endregion
        #region public Properties
        public int selectedProductID;
        public int SelectedProductRateID;
		public string selectedProductName;
		public string selectedProductCode;
        public int SelectedBatchID;
        public int SelectedUnitID;
        public int SelectedMultiRateID;
        string sFormatString = "";
        #endregion
        #region Constructor
        public ItemSearchPOSView(string CurrentProduct,string sNumberFormat, string sQtyFormat,  int iDepoID = 0)
        {
            InitializeComponent();
            NumberFormat = sNumberFormat;
            QtyFormat = sQtyFormat;
            _iDepoID = iDepoID;
            if (CurrentProduct != "\b")
            {
                txtItem.Text = CurrentProduct;
            }
            SelectEnd();
           
            hdrPrate.Width = 0;
            hdrDescription.Width = 0;
            hdrPriceCode.Width = 0;
            if (Properties.Settings.Default.ShowProductImageInItemSearch)
            {
                this.Height = 451;
                lstItemSearch.Height = 246;
                lblProductName.Visible = true;
                picProduct.Visible = true;
            }
            else
            {
                this.Height = 443;
                lstItemSearch.Height = 359;
                lblProductName.Visible = false;
                picProduct.Visible = false;
            }
            if (CurrentProduct == "")
            {
                SearchListView();
            }
        }
        #endregion
        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length ;
            
        }
        private void SearchListView()
        {
            dtSearchResult = new DataTable();
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Sp_SearchProductRMS";
                    cmd.CommandTimeout = 0;
                    SqlParameter paramSearchString = new SqlParameter("SearchString", SqlDbType.NVarChar);
                    SqlParameter paramDescr = new SqlParameter("DescriptionSearch", SqlDbType.Bit);
                    SqlParameter paramPriceCode = new SqlParameter("PriceCodeInItemSearch", SqlDbType.Bit);
                    SqlParameter paramDepoID = new SqlParameter("DepoID", SqlDbType.Int);
                    SqlParameter paramLoginBranchID = new SqlParameter("LocationID", SqlDbType.Int);
                    paramSearchString.Value = txtItem.Text.Replace("'", "");
                    paramDescr.Value = 0;
                    paramPriceCode.Value = 0;
                    paramDepoID.Value = _iDepoID;
                    paramLoginBranchID.Value = 0;
                    cmd.Parameters.Add(paramSearchString);
                    cmd.Parameters.Add(paramDescr); ;
                    cmd.Parameters.Add(paramPriceCode);
                    cmd.Parameters.Add(paramDepoID);
                    cmd.Parameters.Add(paramLoginBranchID);
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(dtSearchResult);
                }
                catch(Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
            
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new ProductSearchClass 
                {
                    Id=x["id"].ToString().ToInt32(),
                    Code = x["code"].ToString(),
                    Name = x["name"].ToString(),
                    Stock = x["Stock"].ToString().ToDecimal().ToString(QtyFormat),
                    PurchaseRate = x["PurchaseRate"].ToString().ToDecimal().ToString(NumberFormat),
                    SalesRate = x["SalesRate"].ToString().ToDecimal().ToString(NumberFormat),
                    Description = x["Description"].ToString(),
                    PriceCode=x["PriceCode"].ToString(),
                    InterBarcode = x["InterBarcode"].ToString(),
                    UserField1 = x["UserField1"].ToString(),
                    UserField2 = x["UserField2"].ToString(),
                    UserField3 = x["UserField3"].ToString(),
                    UserField4 = x["UserField4"].ToString(),
                    UserField5 = x["UserField5"].ToString(),
                    UserField6 = x["UserField6"].ToString(),
                    UserField7 = x["UserField7"].ToString(),
                    UserField8 = x["UserField8"].ToString(),
                    UserField9 = x["UserField9"].ToString(),
                    UserField10 = x["UserField10"].ToString(),

                }).ToList();
            BindListView();
        }      
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (ProductSearchClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if(lstItemSearch.Items.Count>0)
            lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(ProductSearchClass prd)
        {
            string[] sColumns = new string[] { "Id", "Code", "Name", "Stock", "PurchaseRate", "SalesRate", "Description", "PriceCode", "InterBarcode", "UserField1", "UserField2", "UserField3", "UserField4", "UserField5", "UserField6", "UserField7", "UserField8", "UserField9", "UserField10" };
            return prd.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(prd, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
       
       
       
        private void ShowProductImage()
        {
            try
            {
                if (lstItemSearch.SelectedItems.Count <= 0) { return; }
                int iSelectedItem = lstItemSearch.SelectedItems[0].Text.ToInt32();
                string sql = @"select p.Name, vrl.ProductImage from TB_ADM_Product p
 inner join TB_ADM_ProductVRL vrl on p.id = vrl.FK_ProductID where p.id=" + iSelectedItem;
                DataTable dtProd = DbHelper.FillData(sql);
                if (dtProd != null)
                {
                    lblProductName.Text = dtProd.Rows[0]["Name"].ToString();
                    if(dtProd.Rows[0][""]==DBNull.Value)
                    {
                        picProduct.Image = null;
                        
                    }
                    else
                    {
                        picProduct.Image = Common.byteArrayToImage((byte[])dtProd.Rows[0]["ProductImage"]);
                    }
                }
               
            }
            catch { }
        }
      
        #endregion
        #region private events
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
            if (Properties.Settings.Default.ShowProductImageInItemSearch)
            {
                ShowProductImage();

            }
           


        }
        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0) 
            {
                if (e.KeyCode == Keys.Return)
                {
                        selectedProductID = 0;
                        selectedProductCode = "";
                        selectedProductName = txtItem.Text;
                        this.DialogResult = DialogResult.OK;
                        e.Handled = true;
                }
                return; 
            }
            if (lstItemSearch.SelectedItems.Count <= 0) { return; }
            switch (e.KeyCode)
            {
                case Keys.Down:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index < lstItemSearch.Items.Count - 1)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index + 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    if (Properties.Settings.Default.ShowProductImageInItemSearch)
                    {
                        ShowProductImage();
                    }
                    break;
                case Keys.Up:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index > 0)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index - 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    if (Properties.Settings.Default.ShowProductImageInItemSearch)
                    {
                        ShowProductImage();
                    }
                    break;
                case Keys.Return:
                   selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
				   selectedProductCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
				   selectedProductName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                   SelectedBatchID = 0;
                   SelectedUnitID = 0;
                   SelectedMultiRateID =0;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;            
                    break;
            }
        }
        
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
			selectedProductCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
			selectedProductName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            this.DialogResult = DialogResult.OK;
        }
        private void ItemSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        #endregion

        private void txtItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
            }
        }

        private void lstItemSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                txtItem_KeyDown(sender, e);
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

        private void lstItemSearch_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item.Selected)
            {
                //lstItemSearch.BackColor = Color.DarkGray;
                //lstItemSearch.ForeColor = Color.White;
                int ListViewPosition = lstItemSearch.Location.Y;
                int itemposition = e.Item.Position.Y;
                btnSelectedItem.Location = new Point(btnSelectedItem.Location.X, itemposition + ListViewPosition);
            }
            else if (!e.Item.Selected)
            {
                //lstItemSearch.BackColor = Color.White;
                //lstItemSearch.ForeColor = Color.Black;
            }
        }
    }
}
