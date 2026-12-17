using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using AtCryptoGraphy2;
using LocalORM;
using System.Diagnostics;
namespace atACC.UI
{
    public partial class SubscriptionView : FormBase
    {
        #region Private Variables
        AtCryptoGraphy2.AtCryptoGraphy2 _cryptography;
        List<Edition> entEditions;
        ENWizardPanels CurrentPanel;
        string sCDKeyProductName;
        string sEditionTag;
        int iProductMID;
        int iNoofDays;
        RegistrationHelper regHelper;
        string sRandomPassword;
        DataTable dtCDKeyToProduct;
        int iLicenseAvailable;
        #endregion
        #region Constructor
        public SubscriptionView()
        {
            InitializeComponent();
            regHelper = new RegistrationHelper();
            _cryptography = new AtCryptoGraphy2.AtCryptoGraphy2();
            lblcap.Text = "Welcome to " + MessageKeys.MsgApplicationName + " 19.0 Subscription Wizard.";
            lbldescript.Text = "This wizard will unlock the demo version of " + MessageKeys.MsgApplicationName + " 19.0 and use the software upto end of subscription.";

        }
        #endregion
        #region Public Properties
        public ENEditions SelectedEdition { get; set; }
        public bool SelectedIsClient { get; set; }
        #endregion
        #region Private Methods
        private void PopulateCountry()
        {
            try
            {

                if (CmbCountry.DataSource != null) { return; }
                using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
                {
                    conn.Open();
                    try
                    {

                        string sql = "SELECT country FROM countrylist ORDER BY country";
                        DataTable dtCountry = new DataTable();
                        RegistrationHelper reg = new RegistrationHelper();
                        dtCountry = reg.GetData(sql, conn);
                        CmbCountry.DisplayMember = "country";
                        CmbCountry.ValueMember = "country";
                        CmbCountry.DataSource = dtCountry;
                        CmbCountry.SelectedIndex = -1;
                    }
                    catch (Exception ex)
                    {
                        ExceptionManager.Process(ex);

                    }
                    finally
                    {
                        conn.Close();
                        this.Cursor = Cursors.Arrow;
                    }

                }
            }
            catch (Exception)
            {

            }
        }
        private void SelectPanel(ENWizardPanels _selectedpanel)
        {
            if (_selectedpanel == ENWizardPanels.Welcome)
            {
                pnlWelcome.Visible = true;
                pnlOnline.Visible = false;
                pnlFinish.Visible = false;
                pnlActivate.Visible = false;

                btnBack.Enabled = false;
                btnNext.Enabled = true;
                btnFinish.Visible = false;
            }
            else if (_selectedpanel == ENWizardPanels.Finish)
            {
                pnlWelcome.Visible = false;
                pnlOnline.Visible = false;
                pnlFinish.Visible = true;
                pnlActivate.Visible = false;

                btnBack.Enabled = false;
                btnNext.Enabled = false;
                btnFinish.Visible = true;

            }
            else if (_selectedpanel == ENWizardPanels.Online)
            {
                pnlWelcome.Visible = false;
                pnlOnline.Visible = true;
                pnlFinish.Visible = false;
                pnlActivate.Visible = false;

                btnBack.Enabled = true;
                btnNext.Enabled = true;
                btnFinish.Visible = false;
            }
            else if (_selectedpanel == ENWizardPanels.ActivateLicense)
            {
                pnlWelcome.Visible = false;
                pnlOnline.Visible = false;
                pnlFinish.Visible = false;
                pnlActivate.Visible = true;

                btnBack.Enabled = true;
                btnNext.Enabled = true;
                btnFinish.Visible = false;
            }
            CurrentPanel = _selectedpanel;
        }
        private void PopulateEditions()
        {
            entEditions = regHelper.GetEditions();
            cmbEditions.DisplayMember = cmbEditionActivate.DisplayMember = "Name";
            cmbEditions.ValueMember = cmbEditionActivate.ValueMember = "id";
            cmbEditions.DataSource = cmbEditionActivate.DataSource = entEditions;
        }
        private bool ValidateRegistrationForm()
        {
            if (txtCustomerName.Text == "") { errPrvdr.SetError(txtCustomerName, "Customer name must be entered!"); txtCustomerName.Focus(); return false; }
            if (txtBusinessType.Text == "") { errPrvdr.SetError(txtBusinessType, "Businees Type must be entered!"); txtBusinessType.Focus(); return false; }
            if (txtAddress.Text == "") { errPrvdr.SetError(txtAddress, "Address must be entered!"); txtAddress.Focus(); return false; }
            if (txtCity.Text == "") { errPrvdr.SetError(txtCity, "City must be entered!"); txtCity.Focus(); return false; }
            if (txtState.Text == "") { errPrvdr.SetError(txtState, "State must be entered!"); txtState.Focus(); return false; }
            if (txtTelephone.Text == "") { errPrvdr.SetError(txtTelephone, "Telephone number must be entered!"); txtTelephone.Focus(); return false; }
            if (txtMobile.Text == "") { errPrvdr.SetError(txtTelephone, "Mobile number must be entered!"); txtMobile.Focus(); return false; }
            if (txtEmail.Text == "") { errPrvdr.SetError(txtEmail, "Email must be entered!"); txtEmail.Focus(); return false; }
            if (txtProductID.Text == "") { errPrvdr.SetError(txtProductID, "Product ID must be entered!"); txtProductID.Focus(); return false; }
            if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
            {
                errPrvdr.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                txtEmail.Focus();
                return false;
            }
            return true;
        }
        private bool IsClient()
        {
            return cmbServerClient.SelectedIndex == 1;
        }
        private bool ValidateCDKey()
        {


            using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = @"SELECT License,ClientLicense,ifnull(PartyName,'') as PartyName,prd.ProductName,prd.Tag,cdk.ProductMID,NoofDays  FROM regcdkeytoproduct cdk
                                INNER JOIN regproductmaster prd ON cdk.ProductMID=prd.ProductMID ";
                    sql += " WHERE CDKey='" + txtCDKey.Text + "' AND `Status`='Y' and isSubScription=1";
                    dtCDKeyToProduct = new DataTable();
                    dtCDKeyToProduct = regHelper.GetData(sql, conn);
                    if (dtCDKeyToProduct.Rows.Count > 0)
                    {
                        iLicenseAvailable = dtCDKeyToProduct.Rows[0][IsClient() ? "ClientLicense" : "License"].ToString().ToInt32();
                        sCDKeyProductName = dtCDKeyToProduct.Rows[0]["ProductName"].ToString();
                        sEditionTag = dtCDKeyToProduct.Rows[0]["Tag"].ToString();
                        iProductMID = dtCDKeyToProduct.Rows[0]["ProductMID"].ToString().ToInt32();
                        iNoofDays = dtCDKeyToProduct.Rows[0]["NoofDays"].ToString().ToInt32();
                        if (!sCDKeyProductName.Contains(MessageKeys.MsgApplicationName) &&
                            !MessageKeys.MsgApplicationName.Contains("LANOVIZ") && !sCDKeyProductName.Contains("LANOVIZ"))
                        {
                            txtCDKey.Focus();
                            throw new Exception("Invalid CD Key!");
                        }
                        if (sEditionTag == CDKeyEditionTags.BasicSUB19)
                        {
                            if (cmbEditions.SelectedValue.ToInt32() != (int)ENEditions.BasicEdition) { cmbEditions.Focus(); throw new Exception("CD Key Not Valid For Selected Edition!"); }
                        }
                        else if (sEditionTag == CDKeyEditionTags.ERPSUB19)
                        {
                            if (cmbEditions.SelectedValue.ToInt32() != (int)ENEditions.StandardEdition) { cmbEditions.Focus(); throw new Exception("CD Key Not Valid For Selected Edition!"); }
                        }
                        else if (sEditionTag == CDKeyEditionTags.PlatinumSUB19)
                        {
                            if (cmbEditions.SelectedValue.ToInt32() != (int)ENEditions.PremiumEdition) { cmbEditions.Focus(); throw new Exception("CD Key Not Valid For Selected Edition!"); }
                        }
                        else if (sEditionTag == CDKeyEditionTags.POSBasicSUB)
                        {
                            if (cmbEditions.SelectedValue.ToInt32() != (int)ENEditions.POSStandardEdition) { cmbEditions.Focus(); throw new Exception("CD Key Not Valid For Selected Edition!"); }
                        }
                        else 
                        {
                            txtCDKey.Focus();
                            throw new Exception("Invalid CD Key!");
                        }
                        if (iLicenseAvailable <= 0)
                        {
                            txtCDKey.Focus();
                            throw new Exception("Licence Limit Exceeded!");
                        }
                    }
                    else
                    {
                        txtCDKey.Focus();
                        throw new Exception("Invalid CD Key!");
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Process(ex);
                    return false;
                }
                finally
                {
                    conn.Close();
                    this.Cursor = Cursors.Arrow;
                }
            }
            return true;
        }
        private int getMaxID()
        {
            int iMaxID;
            SettingsDbEntities sdb = new SettingsDbEntities();
            if(sdb.Registrations.ToList().Count<=0)
            {
                iMaxID = 1;
            }
            else
            {
               iMaxID = sdb.Registrations.Sum(x => x.id) + 1;
            }
            return iMaxID;
        }
        private bool OnlineRegistration()
        {
            errPrvdr.Clear();
            if (txtCDKey.Text.Trim() == "") { errPrvdr.SetError(txtCDKey, "CD Key Must be Entered!"); txtCDKey.Focus(); return false; }
            if (cmbEditions.SelectedValue == null) { errPrvdr.SetError(cmbEditions, "Edition Must be Selected!"); return false; }
            if (cmbEditions.SelectedIndex == -1) { errPrvdr.SetError(cmbEditions, "Edition Must be Selected!"); return false; }
            if (cmbServerClient.SelectedIndex == -1) { errPrvdr.SetError(cmbServerClient, "Server / Client must be selected!"); return false; }
            if (!ValidateCDKey()) { return false; }
            if (!ValidateRegistrationForm()) { return false; }
            cmbEditions.Enabled = false;
            using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
            {
                conn.Open();
               
                try
                {
                    lblStatus.Text = "Registering...";
                    lblStatus.Visible = true;
                    pnlFooter.Refresh();

                    DataTable dtProduct = new DataTable();
                    string sqlSelect = "";
                    sqlSelect = "select reg.RegNumber,reg.CustName,reg.CustAddress,reg.CDKey,reg.ProductMID,reg.CustID,CONCAT(prd.ProductName, if(reg.IsClient = 1,' (Client)',' (Server)')) as ProductName,reg.RDate,reg.SubscriptionEndDate,cdk.NoofDays from regnoregister reg ";
                    sqlSelect = sqlSelect + " inner join regproductmaster prd on prd.ProductMID=reg.ProductMID ";
                    sqlSelect = sqlSelect + " inner join regcdkeytoproduct cdk on cdk.ProductMID=reg.ProductMID and cdk.CDKey=reg.CDKey ";
                    sqlSelect = sqlSelect + " where reg.CDKey='" + txtCDKey.Text + "'";
                    sqlSelect += " and reg.CustID='" + txtProductID.Text + "'";
                    sqlSelect += " and reg.isSubscription=1 ";
                    dtProduct = regHelper.GetData(sqlSelect, conn);
                    if (dtProduct.Rows.Count > 0)
                    {
                        if (MessageBox.Show("Already Registered with this CD Key! Do You want to Show Certificate?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            dtProduct.TableName = "dtCertificateSub";
                            ShowCertificateView cert = new ShowCertificateView();
                            cert.ShowCertificate(dtProduct,1);
                            cert.ShowDialog();
                           

                        }
                        return false;
                    }
                    sRandomPassword = regHelper.CreateRandomPassword(6);
                    if (cmbEditions.SelectedValue.ToInt32() == (int)ENEditions.BasicEdition)
                    {
                        txtRegistrationNo.Text = _cryptography.GenerateRegNo(txtProductID.Text + sRandomPassword, (int)ENEditionKeys.BasicEdition);
                    }
                    else if (cmbEditions.SelectedValue.ToInt32() == (int)ENEditions.StandardEdition)
                    {
                        txtRegistrationNo.Text = _cryptography.GenerateRegNo(txtProductID.Text + sRandomPassword, (int)ENEditionKeys.StandardEdition);
                    }
                    else if (cmbEditions.SelectedValue.ToInt32() == (int)ENEditions.PremiumEdition)
                    {
                        txtRegistrationNo.Text = _cryptography.GenerateRegNo(txtProductID.Text + sRandomPassword, (int)ENEditionKeys.PlatinumEdition);
                    }
                    else if (cmbEditions.SelectedValue.ToInt32() == (int)ENEditions.POSStandardEdition)
                    {
                        txtRegistrationNo.Text = _cryptography.GenerateRegNo(txtProductID.Text + sRandomPassword, (int)ENEditionKeys.POSStandardEdition);
                    }
                    DateTime dtPreviousSubscriptionEndDate = DateTime.Now.Date;
                    using (SettingsDbEntities sdb = new SettingsDbEntities())
                    {
                        if (sdb.Registrations.Where(x => x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription).Any())
                        {
                            Registration OldRegistration = sdb.Registrations.Where(x => x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                                && x.CDKey != txtCDKey.Text).OrderByDescending(x => x.SubscriptionEndDate).FirstOrDefault();
                            if (OldRegistration != null && OldRegistration.SubscriptionEndDate.ToDateTime() > dtPreviousSubscriptionEndDate)
                            {
                                dtPreviousSubscriptionEndDate = OldRegistration.SubscriptionEndDate.ToDateTime().AddDays(1);
                            }
                        }
                        Registration reg = new Registration();
                        reg.id = getMaxID();
                        reg.CDKey = txtCDKey.Text;
                        reg.FK_Edition = cmbEditions.SelectedValue.ToInt32();
                        reg.FK_RegistrationMode = (int)ENRegistrationModes.Subscription;
                        reg.ProductID = txtProductID.Text;
                        reg.RegistrationDate = DateTime.Now;
                        reg.RegistrationNo = txtRegistrationNo.Text;
                        reg.SubscriptionDays = iNoofDays;
                        reg.SubscriptionEndDate = dtPreviousSubscriptionEndDate.AddDays(reg.SubscriptionDays.toInt32()-1);
                        reg.RandomPassword = sRandomPassword;
                        reg.isClient = IsClient();
                        sdb.Registrations.AddObject(reg);

                        MySqlTransaction _trans = conn.BeginTransaction();
                        try
                        {
                            string sqlInsert = @"INSERT INTO regnoregister(RDate,ProductMID,CDKey,ProductID,CustName,CustAddress,Phone,RegNumber,Business,Email,country,City,Mobile,
                    BussinessType,state,CustID,Warranty,ExtWarranty,isSubscription,SubscriptionEndDate,RandomPassword,IsClient)";
                            sqlInsert += " VALUES('" + DateTime.Now.ToString("yyyyMMdd") + "','" + iProductMID.ToString() + "','" + txtCDKey.Text + "','" + txtProductID.Text + "','" + txtCustomerName.Text + "','" + txtAddress.Text + "','" + txtTelephone.Text + "','" + txtRegistrationNo.Text + "'";
                            sqlInsert += ",'Head Office','" + txtEmail.Text + "','" + CmbCountry.Text + "','" + txtCity.Text + "','" + txtMobile.Text + "'";
                            sqlInsert += ",'" + txtBusinessType.Text + "','" + txtState.Text + "','" + txtProductID.Text + "',6,0,1,'" + reg.SubscriptionEndDate.Value.ToString("yyyyMMdd") + "','" + sRandomPassword + "',"+ (IsClient() ? "1" : "0") + ")";
                            regHelper.ExecuteNonQuery(sqlInsert, _trans);

                            string sUpdate = "UPDATE regcdkeytoproduct SET License=License-1 WHERE CDKey='" + txtCDKey.Text + "'";
                            if (IsClient())
                                sUpdate = "UPDATE regcdkeytoproduct SET ClientLicense=ClientLicense-1 WHERE CDKey='" + txtCDKey.Text + "'";
                            regHelper.ExecuteNonQuery(sUpdate, _trans);

                            _trans.Commit();
                            sdb.SaveChanges();

                            SendMail();
                        }
                        catch (Exception ex)
                        {
                            _trans.Rollback();
                            throw ex;
                        }
                        
                        
                    }
                    dtProduct = regHelper.GetData(sqlSelect, conn);
                    if (dtProduct.Rows.Count > 0)
                    {
                        SendMailToCustomer(dtProduct);
                        if (MessageBox.Show("Do You want to Show Certificate?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            dtProduct.TableName = "dtCertificateSub";
                            ShowCertificateView cert = new ShowCertificateView();
                            cert.ShowCertificate(dtProduct,1);
                            cert.ShowDialog();

                        }                        
                    }
                    if (cmbEditions.SelectedValue.ToInt32() == 1)
                    {
                        SelectedEdition = ENEditions.BasicEdition;
                    }
                    else if (cmbEditions.SelectedValue.ToInt32() == 2)
                    {
                        SelectedEdition = ENEditions.StandardEdition;
                    }
                    else if (cmbEditions.SelectedValue.ToInt32() == 3)
                    {
                        SelectedEdition = ENEditions.PremiumEdition;
                    }
                    SelectedIsClient = IsClient();
                    return true;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Process(ex);
                    txtRegistrationNo.Text = "";
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }

        }
        private void SendMail()
        {
            lblStatus.Text = "Sending Mail...";
            pnlFooter.Refresh();
            string subject = sCDKeyProductName + " New Registration : " + txtCDKey.Text;
            string body =
                "Product Name : \t" + sCDKeyProductName +
                "\nSubscription Days : \t" + iNoofDays +
                "\nServer/Client : \t" + (IsClient() ? "Client" : "Server") +
                "\nSystem ID : \t" + txtProductID.Text +
                "\nCustomer Name : \t" + txtCustomerName.Text +
                "\nCustomer Address : \t" + txtAddress.Text +
                "\nCity : \t" + txtCity.Text +
                "\nCountry : \t" + CmbCountry.Text +
                "\nContact No : \t" + txtMobile.Text + "-" + txtTelephone.Text +
                "\nEMail : \t" + txtEmail.Text;
            regHelper.SendMail(subject, body);
            lblStatus.Text = "";
        }
        private void SendMailToCustomer(DataTable dt)
        {
            lblStatus.Text = "Sending Mail...";
            pnlFooter.Refresh();
            string subject = sCDKeyProductName + " Registration Successful";
            string body =
                "Dear Customer" +
                "\n\tYou have successfully registered " + sCDKeyProductName + " with following details\n\n" +
                "\nCD Key : \t" + txtCDKey.Text +
                "\nServer/Client : \t" + (IsClient() ? "Client" : "Server") +
                "\nSystem ID : \t" + txtProductID.Text +
                "\nRegistration No : \t" + txtRegistrationNo.Text +
                "\nMachine Name : \t" + Environment.MachineName +
                "\nCustomer Name : \t" + txtCustomerName.Text +
                "\nCustomer Address : \t" + txtAddress.Text +
                "\nCity : \t" + txtCity.Text +
                "\nCountry : \t" + CmbCountry.Text +
                "\nContact No : \t" + txtMobile.Text + "-" + txtTelephone.Text;
            try
            {
                string sExportPath = Application.StartupPath + @"\Certificate.pdf";
                dt.TableName = "dtCertificateSub";
                ShowCertificateView cert = new ShowCertificateView();
                cert.ExportCertificate(dt, 0, sExportPath);
                regHelper.SendMail(subject, body, txtEmail.Text, sExportPath);
            }
            catch (Exception)
            {
                regHelper.SendMail(subject, body, txtEmail.Text);
            }
            lblStatus.Text = "";
        }
        private bool ActivateLicense()
        {
            errPrvdr.Clear();
            if (txtCDKeyActivate.Text.Trim() == "") { errPrvdr.SetError(txtCDKeyActivate, "CD Key Must be Entered!"); txtCDKeyActivate.Focus(); return false; }
            if (cmbEditionActivate.SelectedValue == null) { errPrvdr.SetError(cmbEditionActivate, "Edition Must be Selected!"); return false; }
            if (cmbEditionActivate.SelectedIndex == -1) { errPrvdr.SetError(cmbEditionActivate, "Edition Must be Selected!"); return false; }
            if (txtRegistrationNoActivate.Text.Trim() == "") { errPrvdr.SetError(txtRegistrationNoActivate, "Registration number must be entered!"); txtRegistrationNoActivate.Focus(); return false; }
            cmbEditionActivate.Enabled = false;
            using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
            {
                conn.Open();

                try
                {
                    DataTable dtProduct = new DataTable();
                    string sqlSelect = "";
                    sqlSelect = "select reg.RegNumber,reg.CustName,reg.CustAddress,reg.CDKey,reg.ProductMID,reg.CustID,prd.ProductName,reg.RDate,reg.SubscriptionEndDate,cdk.NoofDays, reg.RandomPassword from regnoregister reg ";
                    sqlSelect = sqlSelect + " inner join regproductmaster prd on prd.ProductMID=reg.ProductMID ";
                    sqlSelect = sqlSelect + " inner join regcdkeytoproduct cdk on cdk.ProductMID=reg.ProductMID and cdk.CDKey=reg.CDKey ";
                    sqlSelect = sqlSelect + " where reg.CDKey='" + txtCDKeyActivate.Text + "'";
                    sqlSelect += " and reg.CustID='" + txtProductIDActivate.Text + "'";
                    sqlSelect += " and reg.isSubscription=1 order by reg.RDate desc";
                    dtProduct = regHelper.GetData(sqlSelect, conn);
                    if (dtProduct.Rows.Count > 0)
                    {
                        DataRow dr = dtProduct.Rows[0];
                        sRandomPassword = dr["RandomPassword"].ToString();
                        iNoofDays = dr["NoofDays"].ToString().ToInt32();
                        DateTime dtRegDate = Convert.ToDateTime(dr["RDate"]);
                        DateTime dtSubscriptionEndDate = Convert.ToDateTime(dr["SubscriptionEndDate"]);

                        if (cmbEditionActivate.SelectedValue.ToInt32() == (int)ENEditions.BasicEdition)
                        {
                            if (!_cryptography.IsKeyOK(txtRegistrationNoActivate.Text, txtProductIDActivate.Text + sRandomPassword, (int)ENEditionKeys.BasicEdition))
                            {
                                MessageBox.Show("Invalid Registration Number!", MessageKeys.MsgApplicationName);
                                return false;
                            }
                        }
                        else if (cmbEditionActivate.SelectedValue.ToInt32() == (int)ENEditions.StandardEdition)
                        {
                            if (!_cryptography.IsKeyOK(txtRegistrationNoActivate.Text, txtProductIDActivate.Text + sRandomPassword, (int)ENEditionKeys.StandardEdition))
                            {
                                MessageBox.Show("Invalid Registration Number!", MessageKeys.MsgApplicationName);
                                return false;
                            }
                        }
                        else if (cmbEditionActivate.SelectedValue.ToInt32() == (int)ENEditions.PremiumEdition)
                        {
                            if (!_cryptography.IsKeyOK(txtRegistrationNoActivate.Text, txtProductIDActivate.Text + sRandomPassword, (int)ENEditionKeys.PlatinumEdition))
                            {
                                MessageBox.Show("Invalid Registration Number!", MessageKeys.MsgApplicationName);
                                return false;
                            }
                        }
                        else if (cmbEditionActivate.SelectedValue.ToInt32() == (int)ENEditions.POSStandardEdition)
                        {
                            if (!_cryptography.IsKeyOK(txtRegistrationNoActivate.Text, txtProductIDActivate.Text + sRandomPassword, (int)ENEditionKeys.POSStandardEdition))
                            {
                                MessageBox.Show("Invalid Registration Number!", MessageKeys.MsgApplicationName);
                                return false;
                            }
                        }

                        
                        using (SettingsDbEntities sdb = new SettingsDbEntities())
                        {
                            
                            Registration reg = new Registration();
                            reg.id = getMaxID();
                            reg.CDKey = txtCDKeyActivate.Text;
                            reg.FK_Edition = cmbEditionActivate.SelectedValue.ToInt32();
                            reg.FK_RegistrationMode = (int)ENRegistrationModes.Subscription;
                            reg.ProductID = txtProductIDActivate.Text;
                            reg.RegistrationDate = dtRegDate;
                            reg.RegistrationNo = txtRegistrationNoActivate.Text;
                            reg.SubscriptionDays = iNoofDays;
                            reg.SubscriptionEndDate = dtSubscriptionEndDate;
                            reg.RandomPassword = sRandomPassword;
                            sdb.Registrations.AddObject(reg);
                            sdb.SaveChanges();
                        }
                        
                        if (cmbEditionActivate.SelectedValue.ToInt32() == 1)
                        {
                            SelectedEdition = ENEditions.BasicEdition;
                        }
                        else if (cmbEditionActivate.SelectedValue.ToInt32() == 2)
                        {
                            SelectedEdition = ENEditions.StandardEdition;
                        }
                        else if (cmbEditionActivate.SelectedValue.ToInt32() == 3)
                        {
                            SelectedEdition = ENEditions.PremiumEdition;
                        }
                        SelectedIsClient = IsClient();
                        return true;
                    }
                    else
                    {
                        atMessageBox.Show("Registration not found");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Process(ex);
                    txtRegistrationNoActivate.Text = "";
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }

        }
        #endregion
        #region Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void SubscriptionView_Load(object sender, EventArgs e)
        {
            PopulateEditions();
            txtProductID.Text = regHelper.GetUUID();
            txtProductIDActivate.Text = txtProductID.Text;
            pnlWelcome.Location = pnlFinish.Location =  pnlOnline.Location;
            pnlWelcome.Size = pnlFinish.Size = pnlOnline.Size;
            PopulateEditions();
            pnlWelcome.Visible = true;
            btnBack.Enabled = false;
            btnFinish.Visible = false;
            CurrentPanel = ENWizardPanels.Welcome;
        }
        private void btnFinish_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (CurrentPanel == ENWizardPanels.Welcome)
            {
                if (radOnline.Checked)
                {
                    this.Cursor = Cursors.WaitCursor;
                    PopulateCountry();
                    this.Cursor = Cursors.Arrow;
                    SelectPanel(ENWizardPanels.Online);
                }
                else
                {
                    SelectPanel(ENWizardPanels.ActivateLicense);
                    txtCDKeyActivate.Focus();
                }
            }
            else if (CurrentPanel == ENWizardPanels.Online)
            {
                if (OnlineRegistration())
                {
                    SelectPanel(ENWizardPanels.Finish);
                    MessageBox.Show(MessageKeys.MsgApplicationName+" Subscription successful.", MessageKeys.MsgApplicationName);
                }
            }
            else if (CurrentPanel == ENWizardPanels.ActivateLicense)
            {
                if (ActivateLicense())
                {
                    SelectPanel(ENWizardPanels.Finish);
                    MessageBox.Show(MessageKeys.MsgApplicationName + " Subscription successful.", MessageKeys.MsgApplicationName);

                }
            }
            else if (CurrentPanel == ENWizardPanels.Finish)
            {
                this.DialogResult = DialogResult.OK;
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {

            if (CurrentPanel == ENWizardPanels.Online)
            {
                SelectPanel(ENWizardPanels.Welcome);
            }
            else if (CurrentPanel == ENWizardPanels.ActivateLicense)
            {
                SelectPanel(ENWizardPanels.Welcome);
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
        private void txtCDKey_Validated(object sender, EventArgs e)
        {
            lblStatus.Visible = true;
            lblStatus.Refresh();
            using (MySqlConnection conn = new MySqlConnection(RegistrationHelper.sRegistrationConnectionString))
            {
                conn.Open();
                try
                {
                    //Check CD KEy and ProductID
                    DataTable dtProduct = new DataTable();
                    string sqlSelect = "";
                    sqlSelect = "select reg.RegNumber,reg.CustName,reg.CustAddress,reg.CDKey,reg.ProductMID,reg.CustID,prd.ProductName,reg.RDate,reg.SubscriptionEndDate,cdk.NoofDays from regnoregister reg ";
                    sqlSelect = sqlSelect + " inner join regproductmaster prd on prd.ProductMID=reg.ProductMID ";
                    sqlSelect = sqlSelect + " inner join regcdkeytoproduct cdk on cdk.ProductMID=reg.ProductMID and cdk.CDKey=reg.CDKey ";
                    sqlSelect = sqlSelect + " where reg.CDKey='" + txtCDKey.Text + "'";
                    sqlSelect += " and reg.CustID='" + txtProductID.Text + "'";
                    sqlSelect += " and reg.isSubscription=1 ";
                    dtProduct = regHelper.GetData(sqlSelect, conn);
                    if (dtProduct.Rows.Count > 0)
                    {
                        if (MessageBox.Show("Already registered! Do you want to show certificate?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            dtProduct.TableName = "dtCertificate";
                            ShowCertificateView cert = new ShowCertificateView();
                            cert.ShowCertificate(dtProduct, 0);
                            cert.ShowDialog();
                        }
                    }
                    else
                    {
                        //Check CD KEy only
                        sqlSelect = "select reg.RegNumber,reg.CustName,reg.CustAddress,reg.Phone,reg.Email,reg.country,reg.City,reg.Mobile,reg.BussinessType,reg.state,reg.CDKey,reg.ProductMID,reg.CustID,prd.ProductName,reg.RDate from regnoregister reg ";
                        sqlSelect = sqlSelect + " inner join regproductmaster prd on prd.ProductMID=reg.ProductMID ";
                        sqlSelect = sqlSelect + " where reg.CDKey='" + txtCDKey.Text + "'";
                        dtProduct = regHelper.GetData(sqlSelect, conn);
                        if (dtProduct.Rows.Count > 0)
                        {
                            txtCustomerName.Text = dtProduct.Rows[0]["CustName"].ToString();
                            txtAddress.Text = dtProduct.Rows[0]["CustAddress"].ToString();
                            txtTelephone.Text = dtProduct.Rows[0]["Phone"].ToString();
                            txtEmail.Text = dtProduct.Rows[0]["Email"].ToString();
                            CmbCountry.Text = dtProduct.Rows[0]["country"].ToString();
                            txtCity.Text = dtProduct.Rows[0]["City"].ToString();
                            txtMobile.Text = dtProduct.Rows[0]["Mobile"].ToString();
                            txtBusinessType.Text = dtProduct.Rows[0]["BussinessType"].ToString();
                            txtState.Text = dtProduct.Rows[0]["state"].ToString();
                        }
                    }
                    //Check CD KEy Balance
                    sqlSelect = @"SELECT License,ClientLicense,ifnull(PartyName,'') as PartyName,prd.ProductName,prd.Tag,cdk.ProductMID  FROM regcdkeytoproduct cdk
                                INNER JOIN regproductmaster prd ON cdk.ProductMID=prd.ProductMID ";
                    sqlSelect += " WHERE CDKey='" + txtCDKey.Text + "' AND `Status`='Y'";
                    dtProduct = regHelper.GetData(sqlSelect, conn);
                    if (dtProduct.Rows.Count > 0)
                        lblStatus.Text = "Balance:   Server  " + dtProduct.Rows[0]["License"].ToString() + "   Client  " + dtProduct.Rows[0]["ClientLicense"].ToString();
                    else
                        lblStatus.Text = "Invalid Key";
                }
                catch (Exception ex)
                {
                    ExceptionManager.Process(ex);
                    txtRegistrationNo.Text = "";
                }
                finally
                {
                    conn.Close();
    
                }
            }
        }
        #endregion


    }
}
