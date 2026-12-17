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
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
namespace atACC.ADM.Reports
{
    public partial class LoadingListView : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities db;
        ANIHelper anihelper;
        List<AccountLedger> entdebtors;
        List<AccountGroup> accountGroups;
        CommonLibClasses objLib;
        List<MasterValue> entSalesType;
        List<Employee> entSalesMans;
        DataTable dtVouchers;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public LoadingListView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            anihelper = new ANIHelper();
        }
        #endregion

        #region Populate Events
        private void initEntities()
        {
            entdebtors = anihelper.GetAccountLedgers((int)ENAccountGroups.Debtors);
            accountGroups = anihelper.GetAccountGroups((int)ENAccountGroups.Debtors);
            entSalesType = anihelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            entSalesMans = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbparty, entdebtors, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbgroup, accountGroups, "GroupName", "id");
            objLib.fnFillCombo(ref cmbsalestype, entSalesType, "Description", "id");
            objLib.fnFillCombo(ref cmbsalesman, entSalesMans, "Name", "id");
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (reportCriteria.isTime)
            {
                sFilterCriteria = MessageKeys.MsgPeriod + " = " + reportCriteria.FromDate + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDate;
            }
            else 
            {
                sFilterCriteria = MessageKeys.MsgPeriod + " = " + reportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDate.ToShortDateString();
            }
            sFilterCriteria = radSalesInvoice.Checked ? (sFilterCriteria + "\n"  + MessageKeys.MsgReport + " " + MessageKeys.MsgOf + " = " + MessageKeys.MsgSalesInvoice) : sFilterCriteria;
            sFilterCriteria = radDeliveryNote.Checked ? (sFilterCriteria + "\n"  + MessageKeys.MsgReport + " " + MessageKeys.MsgOf + " = " + MessageKeys.MsgDeliveryNote) : sFilterCriteria;
            sFilterCriteria = !chkallSalesMan.Checked ? (sFilterCriteria + "\n"  + MessageKeys.MsgSalesman + " = " + cmbsalesman.Text) : sFilterCriteria;
            sFilterCriteria = !chkallsalesType.Checked ? (sFilterCriteria + "\n"  + MessageKeys.MsgSalesType + " = " + cmbsalestype.Text) : sFilterCriteria;
            sFilterCriteria = radParty.Checked ? (sFilterCriteria + "\n"  + MessageKeys.MsgPartyName + " = " + cmbparty.Text) : sFilterCriteria;
            sFilterCriteria = radGroup.Checked ? (sFilterCriteria + "\n"  + MessageKeys.MsgGroupName + " = " + cmbgroup.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void LoadingListView_Load(object sender, EventArgs e)
        {
            initEntities();
            PopulateCombos();
            reportCriteria.Initialise();
        }
        private void btnShowInvoices_Click(object sender, EventArgs e)
        {
            string sql = "";
            if (radSalesInvoice.Checked)
            {
                sql = @"select VoucherNo from TB_ANI_SalesHDR ";
            }
            else
            {
                sql = @"select VoucherNo from TB_ANI_DeliveryNoteHDR ";
            }
                sql+=" where convert(date,VoucherDate) between @FromDate and @ToDate ";
                if (radParty.Checked)
                {
                    if(cmbparty.SelectedValue==null)
                    {
                        errProvider.SetError(cmbparty, MessageKeys.MsgPartyMustBeSelected);
                        return;
                    }
                    sql += " and FK_CashAccountID=" + cmbparty.SelectedValue.ToString();
                }
                else if(radGroup.Checked)
                {
                    if(cmbgroup.SelectedValue==null)
                    {
                        errProvider.SetError(cmbgroup, MessageKeys.MsgGroupMustBeSelected);
                        return;
                    }
                   List<string> ledcodes= anihelper.GetAccountLedgers(cmbgroup.SelectedValue.ToString().ToInt32())
                        .Select(x => x.id.ToString())
                        .ToList();
                    string sLedCodes= string.Join(",", ledcodes);
                    sql += " and FK_CashAccountID in(" + sLedCodes + ")";
                }
                if(cmbsalestype.SelectedValue!=null && !chkallsalesType.Checked)
                {
                    if (cmbsalestype.SelectedValue == null)
                    {
                        errProvider.SetError(cmbsalestype, MessageKeys.MsgSalesTypeMustbBeSelected);
                        return;
                    }
                    sql += " AND FK_SalesType=" + cmbsalestype.SelectedValue.ToString();
                }
                if(cmbsalesman.SelectedValue != null && !chkallSalesMan.Checked)
                {
                    if (cmbsalesman.SelectedValue == null)
                    {
                        errProvider.SetError(cmbsalesman, MessageKeys.MsgSalesManMustBeSelected);
                        return;
                    }
                    sql += " AND FK_SalesmanID=" + cmbsalesman.SelectedValue.ToString();
                }
                sql += " order by id asc ";
                dtVouchers = new DataTable();
                SqlHelper _sqlhelper = new SqlHelper();
                using (SqlConnection conn = new SqlConnection(_sqlhelper.getConnectionString()))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.CommandTimeout = 0;
                    SqlParameter parFromDate = new SqlParameter("FromDate", SqlDbType.DateTime);
                    SqlParameter parToDate = new SqlParameter("ToDate", SqlDbType.DateTime);
                    parFromDate.Value = reportCriteria.FromDate;
                    parToDate.Value = reportCriteria.ToDate;
                    cmd.Parameters.Add(parFromDate);
                    cmd.Parameters.Add(parToDate);
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtVouchers);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {

                    }
                }
                lstinvoices.Items.Clear();
                foreach (DataRow drow in dtVouchers.Rows)
                {
                    lstinvoices.Items.Add(drow["VoucherNo"].ToString());
                }
            }
        private void SelectVouchers(bool select)
        {
            for (int i = 0; i < lstinvoices.Items.Count; i++)
            {
                lstinvoices.SetItemChecked(i, select);
            }
        }
        private void chkallSalesMan_CheckedChanged(object sender, EventArgs e)
        {
            cmbsalesman.Enabled = !chkallSalesMan.Checked;
        }

        private void chkallsalesType_CheckedChanged(object sender, EventArgs e)
        {
            cmbsalestype.Enabled = !chkallsalesType.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            SelectVouchers(chkallvouchers.Checked);
        }
        #endregion

        #region Framework Events
        private void LoadingListView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptLoadingList.rdlc";
                string sReportCaption = MessageKeys.MsgLoadingListReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                SqlHelper _sqlhelper = new SqlHelper();
                string selectedVouchers = "";
                for (int i = 0; i < lstinvoices.CheckedItems.Count; i++)
                {
                    selectedVouchers += "'" + lstinvoices.CheckedItems[i].ToString() + "',";
                }
                if (selectedVouchers.Length == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneVoucherMustBeSelected);
                    return;
                }
                if (selectedVouchers == "")
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneVoucherMustBeSelected);
                    return;
                }
                selectedVouchers = selectedVouchers.Substring(0, selectedVouchers.Length - 1);
                string sql = "";
                if (radSalesInvoice.Checked)
                {
                    sql = @"select p.code,p.name,sum(dtl.Qty+isnull(dtl.FreeQty,0)) as Qty,sum(dtl.NetAmount) as NetAmount,ROW_NUMBER() OVER (
	            ORDER BY p.id
               ) as slno from TB_ANI_SalesHDR hdr
                        inner join TB_ANI_SalesDTL dtl on hdr.id=dtl.FK_SalesHDRID
                        inner join TB_ADM_Product p on dtl.FK_ProductID =p.id ";
                    sql += @" where hdr.VoucherNo in(" + selectedVouchers + ")";
                    sql += @" group by p.id,p.code,p.name
                        order by p.id asc";
                }
                else
                {
                    sql = @"select p.code,p.name,sum(dtl.Qty+isnull(dtl.FreeQty,0)) as Qty,sum(dtl.NetAmount) as NetAmount,ROW_NUMBER() OVER (
	            ORDER BY p.id
               ) as slno from tb_ani_deliverynotehdr hdr
                        inner join tb_ani_deliverynotedtl dtl on hdr.id=dtl.FK_DeliveryNoteHDRID
                        inner join TB_ADM_Product p on dtl.FK_ProductID =p.id ";
                    sql += @" where hdr.VoucherNo in(" + selectedVouchers + ")";
                    sql += @" group by p.id,p.code,p.name
                        order by p.id asc";
                }
                DataTable dt = new DataTable();
                dt = _sqlhelper.FillData(sql);
                DataSet ds = new DataSet();
                ds.Tables.Add(dt);
                ds.Tables[0].TableName = "dsLoadingList";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void LoadingListView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptLoadingList.rdlc";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        #endregion
    }
}
