using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using AtCryptoGraphy2;
using LocalORM;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using atACC.UI.RegistrationFiles;

namespace atACC.UI
{

    public partial class RegistrationDetailsView : FormBase
    {

        public RegistrationDetailsView()
        {
            InitializeComponent();
            PopulateRegistrations();
            btnLink.Visible = GlobalFunctions.iCurrentRegistrationMode != (int)ENRegistrationModes.Demo &&
                !GlobalFunctions.boolSubScriptionExpired &&
                !GlobalFunctions.boolIsClientSystem;
        }
        private void PopulateRegistrations()
        {
            SettingsDbEntities sdb = new SettingsDbEntities();
            RegistrationHelper reghelp = new RegistrationHelper();
            var entRegistrations = sdb.Registrations.OrderBy(x => x.id)
                .Select(x => new RegtistrationClass
                {
                    Id= x.id,
                    CDKey= x.CDKey,
                    ProductID= x.ProductID,
                    RegistrationMode= x.FK_RegistrationMode==(int)ENRegistrationModes.OneTime?"One Time":"Subscription",
                    RegistrationNo= x.RegistrationNo,
                    RegistrationDate= x.RegistrationDate,
                    SubscriptionDays= x.SubscriptionDays,
                    SubscriptionEndDate= x.SubscriptionEndDate,
                    EditionID= x.FK_Edition,
                    //IsClient = (x.isClient ?? false) ? "Yes" : "No" Original Line updated to below line
                    IsClient = (false) ? "Yes" : "No"
                }).ToList();
            entRegistrations.ForEach(x =>
            {
                x.Edition = reghelp.GetEditionName((ENEditions)x.EditionID);
            });
            dgRegistrations.AutoGenerateColumns = false;
            dgRegistrations.DataSource = entRegistrations;
        }
        private void ShowCertificate()
        {
            if(dgRegistrations.CurrentRow == null) { return; }
            RegtistrationClass regtistration = (RegtistrationClass)dgRegistrations.CurrentRow.DataBoundItem;
            if (regtistration == null) { return; }
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
                {
                    conn.Open();
                    try
                    {
                        DataTable dtProduct = new DataTable();
                        RegistrationHelper regHelper = new RegistrationHelper();

                        string sqlSelect = "";
                        if (regtistration.RegistrationMode == "One Time")
                        {
                            sqlSelect = "select reg.RegNumber,reg.CustName,reg.CustAddress,reg.CDKey,reg.ProductMID,reg.CustID,prd.ProductName,reg.RDate from regnoregister reg ";
                            sqlSelect = sqlSelect + " inner join regproductmaster prd on prd.ProductMID=reg.ProductMID ";
                            sqlSelect = sqlSelect + " where reg.CDKey='" + regtistration.CDKey + "'";
                            sqlSelect += " and reg.CustID='" + regtistration.ProductID + "'";
                            dtProduct = regHelper.GetData(sqlSelect, conn);
                            if (dtProduct.Rows.Count > 0)
                            {
                                dtProduct.TableName = "dtCertificate";
                                ShowCertificateView cert = new ShowCertificateView();
                                cert.ShowCertificate(dtProduct, 0);
                                cert.ShowDialog();
                            }
                            else
                            {
                                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                            }
                        }
                        else
                        {
                            sqlSelect = "select reg.RegNumber,reg.CustName,reg.CustAddress,reg.CDKey,reg.ProductMID,reg.CustID,prd.ProductName,reg.RDate,reg.SubscriptionEndDate,cdk.NoofDays from regnoregister reg ";
                            sqlSelect = sqlSelect + " inner join regproductmaster prd on prd.ProductMID=reg.ProductMID ";
                            sqlSelect = sqlSelect + " inner join regcdkeytoproduct cdk on cdk.ProductMID=reg.ProductMID and cdk.CDKey=reg.CDKey ";
                            sqlSelect = sqlSelect + " where reg.CDKey='" + regtistration.CDKey + "'";
                            sqlSelect += " and reg.CustID='" + regtistration.ProductID + "'";
                            sqlSelect += " and reg.isSubscription=1 ";
                            dtProduct = regHelper.GetData(sqlSelect, conn);
                            if (dtProduct.Rows.Count > 0)
                            {
                                dtProduct.TableName = "dtCertificateSub";
                                ShowCertificateView cert = new ShowCertificateView();
                                cert.ShowCertificate(dtProduct, 1);
                                cert.ShowDialog();
                            }
                            else
                            {
                                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionManager.Process(ex);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show(ex.Message);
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

        private void dgRegistrations_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ShowCertificate();
        }

        private void btnLink_Click(object sender, EventArgs e)
        {
            ClientLinkView view = new ClientLinkView();
            view.ShowDialog();
        }
    }
}
