using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
//using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using atACC.Common.Classes;
using System.Data.SqlClient;
namespace atACC.Common.SubForms
{
    public partial class ItemSearchView : FormBase
    {
        #region Private Variables
        List<ProductSearchClass> entCurrent;
        atACCContextEntities db;

		List<Product> _products;
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        #endregion

        #region public Properties
        public int selectedProductID;
        public int SelectedProductRateID;
		public string selectedProductName;
		public string selectedProductCode;
        string sFormatString = "";
        #endregion

        #region Constructor
		public ItemSearchView(string CurrentProduct,  List<Product> products = null)
        {
            InitializeComponent();
            db = atContext.CreateContext();

		    _products = products;
           txtItem.Text = CurrentProduct;
           sFormatString=  GlobalFunctions.getFormatString(GlobalFunctions.CompanyNoofDecimals);
           SelectEnd();
            if (lstItemSearch.Items.Count > 0)
            {
                lstItemSearch.Items[0].Selected = true;
            }
            if (GlobalFunctions.blnEnableWac && GlobalFunctions.blnWacInItemSearch)
            {
                hdrwaccost.Width = 120;
            }
            else
            {
                hdrwaccost.Width = 0;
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
            sqlHelper = new SqlHelper();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text.Replace("'","")));
			SqlParameter paramDescr = new SqlParameter("DescriptionSearch", SqlDbType.Bit);
            SqlParameter paramPriceCode = new SqlParameter("PriceCodeInItemSearch", SqlDbType.Bit);
			SqlParameter paramDepoID = new SqlParameter("DepoID", SqlDbType.Int);
            SqlParameter paramLoginBranchID = new SqlParameter("LocationID", SqlDbType.Int);
            SqlParameter paramStatus = new SqlParameter("Status", SqlDbType.Int);
			if(GlobalFunctions.blnDescriptionBasedSearching)
			{
				paramDescr.Value = 1;
			}
			else
			{
				paramDescr.Value = 0;
			}
            paramDepoID.Value = 0;
            if (GlobalFunctions.blnFilterBranchInMasters)
            {
                paramLoginBranchID.Value = GlobalFunctions.LoginLocationID;
            }
            else
            {
                paramLoginBranchID.Value = 0;
            }
                paramPriceCode.Value = 0;
            if(radActive.Checked)
            {
                paramStatus.Value = 1;
            }
            else
            {
                paramStatus.Value = 0;
            }
			sqlHelper.SqlParameters.Add(paramDescr);
            sqlHelper.SqlParameters.Add(paramPriceCode);
            sqlHelper.SqlParameters.Add(paramDepoID);
            sqlHelper.SqlParameters.Add(paramLoginBranchID);
            sqlHelper.SqlParameters.Add(paramStatus);
            sqlHelper.SPName = "Sp_SearchProduct2";
            dtSearchResult= sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new ProductSearchClass 
                {
                    Id=x["id"].ToString().ToInt32(),
                    Code = x["code"].ToString(),
                    Name = x["name"].ToString(),
					Description = x["Description"].ToString(),
                    InterBarcode = x["InterBarcode"].ToString(),
                    WacCost= x["WacCost"].ToString().ToDecimal().ToString(sFormatString)

                }).ToList();
            if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
            {
                List<int> userProducts = (from mapp in db.LoginUserProductGroupMapps
                                          join prd in db.Products on mapp.FK_ProductGroupID equals prd.FK_ProductGroupID
                                          where mapp.FK_UserID == GlobalFunctions.LoginUserID
                                          select prd.id
                                           ).ToList();
                entCurrent = entCurrent.Where(x => userProducts.Contains(x.Id)).ToList();
            }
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
			string[] sColumns = new string[] { "Id", "Code", "Name", "Description","InterBarcode", "WacCost" };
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
        #endregion

        #region private events
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0) { return; }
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
                    break;
                case Keys.Return:
                   selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
				   selectedProductCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
				   selectedProductName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                   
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
        private void radActive_CheckedChanged(object sender, EventArgs e)
        {
            SearchListView();
        }

        private void radInactive_CheckedChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
    }
}
