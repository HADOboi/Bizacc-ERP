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
namespace atACC.ADM.Tools
{
    public partial class ProductSupplierMappingView : FormBase
    {
        #region Private Variables
        List<Product> entProducts;
        List<Supplier> entSuppliers;
        atACCContextEntities db;
        SqlHelper _sqlhelper;
        DataTable dtProductSupplierMapps;
        DataTable dtSupplierProductMapps;
        CommonLibClasses objLib;
        #endregion
        #region Constructor
        public ProductSupplierMappingView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            _sqlhelper = new SqlHelper();
            objLib = new CommonLibClasses();
        }
        #endregion
        #region Private Methods
        private void PopulateCombos()
        {
            entProducts = db.Products.OrderBy(x => x.Name).ToList();
            entSuppliers = db.Suppliers.OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref cmbProduct, entProducts, "Name", "id");
            objLib.fnFillCombo(ref cmbsupplier, entSuppliers, "Name", "id");
        }
        private void ShowProductSupplier()
        {
            if (cmbProduct.SelectedValue == null) { return; }
            string sql = @"select supp.id,supp.Code,supp.Name,case when mapp.id is null then 0 else 1 end as sel  from TB_ADM_Supplier supp 
            LEFT JOIN TB_ADM_ProductSupplierMapping mapp on mapp.FK_SupplierID = supp.id and mapp.FK_ProductID=" + cmbProduct.SelectedValue.ToString().ToInt32() ;
            sql += " order by supp.Name asc ";
            dtProductSupplierMapps = _sqlhelper.FillData(sql);
            fnBindProductSupplier();
        }
        private void ShowSupplierProduct()
        {
            if (cmbsupplier.SelectedValue == null) { return; }
            string sql = @"select p.id,p.Code,p.Name,case when mapp.id is null then 0 else 1 end as sel  from TB_ADM_Product p 
            LEFT JOIN TB_ADM_ProductSupplierMapping mapp on mapp.FK_ProductID = p.id and mapp.FK_SupplierID=" + cmbsupplier.SelectedValue.ToString().ToInt32();
            sql += " order by p.Name asc ";
            dtSupplierProductMapps = _sqlhelper.FillData(sql);
            fnBindSupplierProduct();
        }
        private void fnBindProductSupplier()
        {
            dgProductSupplier.AutoGenerateColumns = false;
            dgProductSupplier.DataSource = dtProductSupplierMapps.DefaultView;
        }
        private void fnBindSupplierProduct()
        {
            dgSupplierProduct.AutoGenerateColumns = false;
            dgSupplierProduct.DataSource = dtSupplierProductMapps.DefaultView;
        }
        private void SelectAllSup(bool blnSelect)
        {
            foreach(DataRow drow in dtProductSupplierMapps.DefaultView.Table.Rows)
            {
                drow["sel"] = blnSelect ? "1" : "0";
            }
            dgProductSupplier.Refresh();
            
        }
        private void SelectAllProduct(bool blnSelect)
        {
            foreach (DataRow drow in dtSupplierProductMapps.DefaultView.Table.Rows)
            {
                drow["sel"] = blnSelect ? "1" : "0";
            }
            dgSupplierProduct.Refresh();

        }
        #endregion



        private void cmbProduct_Validating(object sender, CancelEventArgs e)
        {
          
        }

        private void ProductSupplierMappingView_Load(object sender, EventArgs e)
        {
            PopulateCombos();
            ShowProductSupplier();
            ShowSupplierProduct();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (atTab.SelectedTab == tabPage1)
            {
                if (cmbProduct.SelectedValue == null)
                {
                    errPrvdr.SetError(cmbProduct, "Product Must be selected!");
                    cmbProduct.Focus();
                    return;
                }
                int iproductid = cmbProduct.SelectedValue.ToString().ToInt32();
                List<DataRow> selectedRows = dtProductSupplierMapps.AsEnumerable().Where(x => x["sel"].ToString() == "1").ToList();
                string sql = "delete from TB_ADM_ProductSupplierMapping where FK_ProductID=" + iproductid;
                _sqlhelper.ExecuteNonQuery(sql);
                foreach(DataRow drow in selectedRows)
                {
                    sql = @"insert into TB_ADM_ProductSupplierMapping(iVersion, cAction, CreatedDate, ModifiedDate, ContextID, LoginUserID, LocationID, FK_ProductID, FK_SupplierID)
                        values(1,'A',GETDATE(),GETDATE()," + (int)EnContextID.ADM_ProductSupplierMappingView + "," + GlobalFunctions.LoginUserID + "," + GlobalFunctions.LoginLocationID;
                    sql += "," + iproductid + "," + drow["id"].ToString().ToInt32() + ")";

                    _sqlhelper.ExecuteNonQuery(sql);
                }

                MessageBox.Show("Product Supplier Mapping Saved!");
            }
            else
            {
                if (cmbsupplier.SelectedValue == null)
                {
                    errPrvdr.SetError(cmbProduct, "Supplier Must be selected!");
                    cmbsupplier.Focus();
                    return;
                }
                int isupplerid = cmbsupplier.SelectedValue.ToString().ToInt32();
                List<DataRow> selectedRows = dtSupplierProductMapps.AsEnumerable().Where(x => x["sel"].ToString() == "1").ToList();
                string sql = "delete from TB_ADM_ProductSupplierMapping where FK_SupplierID=" + isupplerid;
                _sqlhelper.ExecuteNonQuery(sql);
                foreach (DataRow drow in selectedRows)
                {
                    sql = @"insert into TB_ADM_ProductSupplierMapping(iVersion, cAction, CreatedDate, ModifiedDate, ContextID, LoginUserID, LocationID, FK_ProductID, FK_SupplierID)
                        values(1,'A',GETDATE(),GETDATE()," + (int)EnContextID.ADM_ProductSupplierMappingView + "," + GlobalFunctions.LoginUserID + "," + GlobalFunctions.LoginLocationID;
                    sql += "," + drow["id"].ToString().ToInt32() + "," + isupplerid  + ")";

                    _sqlhelper.ExecuteNonQuery(sql);
                }
                MessageBox.Show("Supplier Product Mapping Saved!");
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProductSupplier();
        }

        private void cmbsupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSupplierProduct();
        }

        private void txtsuppliersearch_TextChanged(object sender, EventArgs e)
        {
            dtProductSupplierMapps.DefaultView.RowFilter = "Code like '%" + txtsuppliersearch.Text + "%' or Name like '%" + txtsuppliersearch.Text + "%'";
        }

        private void txtproductsearch_TextChanged(object sender, EventArgs e)
        {
            dtSupplierProductMapps.DefaultView.RowFilter = "Code like '%" + txtproductsearch.Text + "%' or Name like '%" + txtproductsearch.Text + "%'";
        }

        private void chkallsup_CheckedChanged(object sender, EventArgs e)
        {
            SelectAllSup(chkallsup.Checked);
        }
        private void chkallproducts_CheckedChanged(object sender, EventArgs e)
        {
            SelectAllProduct(chkallproducts.Checked);
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
