using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;

namespace atACC.ANI.Reports
{
    public partial class frmCheckListSalesOrderView : atReportFormBase
    {
        ToolTip tooltip;
        atACCContextEntities db;
        Branch mvBranch;
        List<Branch> mvBranchs;
        CommonLibClasses objLib = new CommonLibClasses();
        public frmCheckListSalesOrderView()
        {
            InitializeComponent();
        }

        private void frmCheckListSalesOrder_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            if (radSummarised.Checked)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListSalesOrder.rdlc";
            }
            else
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListSalesOrderDtl.rdlc";
            }
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text));
            sqlParameters.Add(new SqlParameter("Product", txtProduct.Text));
            sqlParameters.Add(new SqlParameter("Party", txtParty.Text));
            sqlParameters.Add(new SqlParameter("Depot", cmbDepo.Text == "All" ? "" : cmbDepo.Text));
            sqlParameters.Add(new SqlParameter("TransactionFrom", dtTransFrm.Value));
            sqlParameters.Add(new SqlParameter("TransactionTo", dtTransTo.Value));
            sqlParameters.Add(new SqlParameter("All", radAll.Checked ? 1 : 0));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("SPCheckListSalesOrder", sqlParameters);
            ds.Tables[0].TableName = "dsSalesOrder";
            e.DataSource = ds;
        }

        private void frmCheckListSalesOrder_Load(object sender, EventArgs e)
        {
            radSummarised.Checked = true;
            db = atContext.CreateContext();
            List<Branch> mvBranchs = db.Branches.ToList();
            mvBranch = new Branch();
            mvBranch.id = 0;
            mvBranch.Code = "0";
            mvBranch.Name = "All";
            mvBranchs.Insert(0, mvBranch);
            objLib = new CommonLibClasses();
            objLib.fnFillCombo(ref cmbDepo, mvBranchs, "Name", "id");
            List<Product> mvProduct = db.Products.ToList();
            txtCode.LoadSuggest(mvProduct, "Code");
            txtProduct.LoadSuggest(mvProduct, "Name");
            List<SalesOrderHDR> mvSalesOrder = db.SalesOrderHDRs.ToList();
            txtVoucherNo.LoadSuggest(mvSalesOrder, "VoucherNo");
            List<Party> mvParty = db.Parties.ToList();
            txtParty.LoadSuggest(mvParty, "Name");
            txtCode.Focus();
            radSummarised.Checked = true;
        }

        private void radProductWise_CheckedChanged(object sender, EventArgs e)
        {
            grpProductWise.Enabled = true;
            txtCode.Focus();
        }

        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            grpProductWise.Enabled = false;
            txtCode.Clear();
            txtParty.Clear();
            txtProduct.Clear();
            txtVoucherNo.Clear();
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            List<Product> prd = db.Products.ToList();
            List<Product> prt = prd.Where(x => x.Code == txtCode.Text).ToList();
            if (prt.Count > 0)
            {
                txtProduct.Text = prt.Select(x => x.Name).SingleOrDefault();
            }
        }

        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            List<Product> prd = db.Products.ToList();
            List<Product> prt = prd.Where(x => x.Name == txtProduct.Text).ToList();
            if (prt.Count > 0)
            {
                txtCode.Text = prt.Select(x => x.Code).SingleOrDefault();
            }
        }






    }
}
