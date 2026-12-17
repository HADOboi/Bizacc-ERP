using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using System;
using System.Runtime.ConstrainedExecution;
using ZatcaEInvoicing;

namespace Onboarding
{
    public partial class FrmOnboarding : Form
    {
        AsymmetricCipherKeyPair keys = null;
        bool _wait;
        public FrmOnboarding()
        {
            InitializeComponent();
            cmbEnv.SelectedIndex = 0;
        }
        public void LogIt(string log)
        {
            rtConsole.SelectionColor = Color.DodgerBlue;
            rtConsole.AppendText("\r\n" + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss") + "=>\t" + log);
            rtConsole.ScrollToCaret();
        }
        public void LogTitle(string log)
        {
            rtConsole.SelectionColor = Color.Yellow;
            Font f = rtConsole.Font;
            f = new Font(f.FontFamily, 14);
            rtConsole.SelectionFont = f;
            rtConsole.AppendText("\r\n" + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss") + "=>\t" + log);
            f = rtConsole.Font;
            f = new Font(f.FontFamily, 12);
            rtConsole.SelectionFont = f;
            rtConsole.ScrollToCaret();
        }
        public void LogErr(string log)
        {
            rtConsole.SelectionColor = Color.Red;
            rtConsole.AppendText("\r\n" + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss") + "=>\t" + log);
            rtConsole.ScrollToCaret(); 
        }
        public void LogGreen(string log)
        {
            rtConsole.SelectionColor = Color.LightGreen;
            rtConsole.AppendText("\r\n\r\n" + log);
            rtConsole.ScrollToCaret();
        }
        public void InitOnboarding()
        {

        }
        private void GenerateKeys()
        {

        }

        private void FrmOnboarding_Load(object sender, EventArgs e)
        {
            rtConsole.Enabled = true;
            rtConsole.Clear();
            //rtConsole.BackColor = Color.FromArgb(176, 200, 226);
            rtConsole.BackColor = Color.Black;
            rtConsole.Enabled = true;

            txtON.Text = Properties.Settings.Default.Name;
            txtOUN.Text = Properties.Settings.Default.Branch;
            txtCN.Text = Properties.Settings.Default.CRNo;
            txtRegAddress.Text = Properties.Settings.Default.Address;
            txtUID.Text = Properties.Settings.Default.VATNo;
            txtSerialNumber.Text = Properties.Settings.Default.EGSNo;
            InitOnboarding();
        }
        private bool validateForm()
        {

            LogIt("Input Validation Started...");
            bool rtn = true;
            if (txtON.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Org Name Not Be Null...");
            }
            if (txtOUN.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Org Unit Not Be Null...");
            }
            if (txtCN.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Common Name Not Be Null...");
            }
            if (txtCountry.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Country Not Be Null...");
            }
            if (txtBusinessCategory.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Business Category Not Be Null...");
            }
            if (txtRegAddress.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Registered Address Not Be Null...");
            }
            if (txtUID.Text.Trim() == "")
            {
                rtn = false;
                LogErr("UID Not Be Null...");
            }
            if (txtSolutionName.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Solution Name Not Be Null...");
            }
            if (txtModel.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Model Not Be Null...");
            }
            if (txtSerialNumber.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Serial Number Not Be Null...");
            }
            if (txtInvoiceType.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Invoice Type Not Be Null...");
            }
            if (txtInvoiceType.Text.Trim() == "0000")
            {
                rtn = false;
                LogErr("Please Select Either Simplified or Sthandard or Both...");
            }
            if (txtOTP.Text.Trim() == "")
            {
                rtn = false;
                LogErr("Zatca OTP Not Be Null...");
            }

            if (rtn)
            {
                LogIt("Input Validation Success...");
            }
            else
            {
                LogErr("Input Validation Failed...");
            }
            return rtn;
        }

        public void GenerateCSR()
        {
            CsrGenerationDto csrc = new CsrGenerationDto();
            csrc.CommonName = txtCN.Text.Trim();
            csrc.SerialNumber = "1-" + txtSolutionName.Text.Trim() + "|2-" + txtModel.Text.Trim() + "|3-" + txtSerialNumber.Text.Trim();
            csrc.OrganizationIdentifier = txtUID.Text.Trim();
            csrc.OrganizationUnitName = txtOUN.Text.Trim();
            csrc.CountryName = txtCountry.Text.Trim();
            csrc.IndustryBusinessCategory = txtBusinessCategory.Text.Trim();
            csrc.LocationAddress = txtRegAddress.Text.Trim();
            csrc.InvoiceType = txtInvoiceType.Text.Trim();
            csrc.OrganizationName = txtON.Text.Trim();
            CsrResult res = null;

            if (cmbEnv.Text == "Production")
            {
                res = ZatcaEInvoicing.ZatcaEInvoicing.GenerateCSR(csrc, EnvironmentType.Production, true);
            }
            if (cmbEnv.Text == "Simulation")
            {
                res = ZatcaEInvoicing.ZatcaEInvoicing.GenerateCSR(csrc, EnvironmentType.Simulation, true);
            }
            if (cmbEnv.Text == "NonProduction")
            {
                res = ZatcaEInvoicing.ZatcaEInvoicing.GenerateCSR(csrc, EnvironmentType.NonProduction, true);
            }
            if (res.IsValid)
            {
                LogIt("Private Key Generation Successfull ...");
                LogGreen(res.PrivateKey);
                EgsData.PrivateKey = res.PrivateKey;
                LogIt("Public Key Generation Successfull ...");
                LogGreen(res.PublicKey);
                EgsData.PublicKey = res.PublicKey;
                LogIt("CSR Generation Successfull...");
                LogGreen(res.Csr);
                EgsData.Csr = res.Csr;
            }
            else
            {
                LogErr(" CSR Generation Failed...");
                LogErr(res.ErrorMessages[0]);
            }

        }

        private void chkStandard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSimplified.Checked && chkStandard.Checked)
            {
                txtInvoiceType.Text = "1100";
            }
            if (!chkSimplified.Checked && chkStandard.Checked)
            {
                txtInvoiceType.Text = "1000";
            }
            if (chkSimplified.Checked && !chkStandard.Checked)
            {
                txtInvoiceType.Text = "0100";
            }
            if (!chkSimplified.Checked && !chkStandard.Checked)
            {
                txtInvoiceType.Text = "0000";
            }
        }

        private void chkSimplified_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSimplified.Checked && chkStandard.Checked)
            {
                txtInvoiceType.Text = "1100";
            }
            if (!chkSimplified.Checked && chkStandard.Checked)
            {
                txtInvoiceType.Text = "1000";
            }
            if (chkSimplified.Checked && !chkStandard.Checked)
            {
                txtInvoiceType.Text = "0100";
            }
            if (!chkSimplified.Checked && !chkStandard.Checked)
            {
                txtInvoiceType.Text = "0000";
            }
        }

        private void IssuePreComplianceCSID()
        {
            LogIt("PREPARING DATA FOR CONTACTING ZATCA...");
            Api api = new Api();
            ApiEvents apiIssuePreComplianceCSID = new ApiEvents();
            apiIssuePreComplianceCSID.Complete += ApiIssuePreComplianceCSID_Complete;
            apiIssuePreComplianceCSID.Error += ApiIssuePreComplianceCSID_Error;
            LogIt("CONTACTING ZATCA FOR GETTING PRE-COMPLIANCE CSID...");
            api.IssuePreComplianceCSID(EgsData.Csr, txtOTP.Text.Trim(), apiIssuePreComplianceCSID);
        }

        private void ApiIssuePreComplianceCSID_Error(object? sender, EventArgs e)
        {
            ApiEventArgs ee = e as ApiEventArgs;
            if (ee == null)
            {
                MessageBox.Show("Type = " + e.GetType().Name);
            }
            else
            {
                MessageBox.Show(ee.Ex.Message);
                MessageBox.Show(ee.Ex.StackTrace);
                if (ee.Ex.InnerException != null)
                    MessageBox.Show(ee.Ex.InnerException.Message);
            }
        }

        private void ApiIssuePreComplianceCSID_Complete(object? sender, EventArgs e)
        {
            ApiEventArgs ex = (ApiEventArgs)e;

            if (ex.Data.Trim().Contains("Invalid") && ex.Data.Trim().Contains("OTP"))
            {
                LogErr("ERROR REPLY FROM ZATCA \"INVALID OTP\"");
            }
            else
            {
                JObject PreComplianceCSID = JObject.Parse(ex.Data);
                if(PreComplianceCSID == null)
                {
                    MessageBox.Show("JObject.Parse Error");
                    return;
                }
                EgsData.PreBinarySecurityToken = PreComplianceCSID["binarySecurityToken"].ToString();
                EgsData.PreSecret = PreComplianceCSID["secret"].ToString();
                EgsData.PreRequestID = PreComplianceCSID["requestID"].ToString();
                LogIt("PRE-COMPLIANCE CSID ISSUED SUCCESSFULLY...");
                LogGreen("PRE-COMPLIANCE CSID ISSUED " + PreComplianceCSID["dispositionMessage"].ToString() + " WITH REQUEST ID " + PreComplianceCSID["requestID"].ToString());
                InitInvoiceComplianceCheckSequence();
            }

        }
        private void InitInvoiceComplianceCheckSequence()
        {
            if (txtInvoiceType.Text.Trim().StartsWith("11"))
            {
                LogIt("STARTING COMPLIANCE CHECK FOR BOTH STANDARD & SIMPLIFIED [INVOICE,CREDIT NOTE,DEBIT NOTE]...");
                doSimplifiedCheck();

                for (int i = 0; i < 10; i++)
                {
                    Application.DoEvents();
                    Thread.Sleep(1000);
                }

                doStandardCheck();
                LogIt("COMPLETED COMPLIANCE CHECK FOR BOTH STANDARD & SIMPLIFIED [INVOICE,CREDIT NOTE,DEBIT NOTE]...");

                for (int i = 0; i < 10; i++)
                {
                    Application.DoEvents();
                    Thread.Sleep(1000);
                }
                LogIt("Click Finalyse");
            }
            if (txtInvoiceType.Text.Trim().StartsWith("01"))
            {
                LogIt("STARTING COMPLIANCE CHECK FOR SIMPLIFIED [INVOICE,CREDIT NOTE,DEBIT NOTE]...");
                doSimplifiedCheck();
                LogIt("COMPLETED COMPLIANCE CHECK FOR SIMPLIFIED [INVOICE,CREDIT NOTE,DEBIT NOTE]...");
            }
            if (txtInvoiceType.Text.Trim().StartsWith("10"))
            {
                LogIt("STARTING COMPLIANCE CHECK FOR STANDARD [INVOICE,CREDIT NOTE,DEBIT NOTE]...");
                doStandardCheck();
                LogIt("COMPLETED COMPLIANCE CHECK FOR STANDARD [INVOICE,CREDIT NOTE,DEBIT NOTE]...");
            }
        }
        private string GetUUID()
        {
            return Guid.NewGuid().ToString();
        }
        private void doSimplifiedCheck()
        {
            Api api = new Api();
            ApiEvents APISimplifiedCheck = new ApiEvents();
            APISimplifiedCheck.Complete += APISimplifiedCheck_Complete;
            APISimplifiedCheck.Error += APISimplifiedCheck_Error;


            string invoice = Utils.Base64Decode(SampleInvoices.SimplifiedInvoice).Replace("{VAT}", txtUID.Text.Trim()).Replace("{UUID}", GetUUID());
            SignedInvoiceData d = EgsSigner.GetSignedInvoice(invoice, EgsData.PreBinarySecurityToken, EgsData.PrivateKey);
            api.InvoiceComplianceCheck(Utils.Base64Encode(d.SignedInvoice), d.Uuid, d.InvoiceHash, EgsData.PreBinarySecurityToken, EgsData.PreSecret, "SIMPLIFIED_INVOICE", APISimplifiedCheck);

            ApiEvents APISimplifiedCheckC = new ApiEvents();
            APISimplifiedCheckC.Complete += APISimplifiedCheck_Complete;
            APISimplifiedCheckC.Error += APISimplifiedCheck_Error;

            invoice = Utils.Base64Decode(SampleInvoices.SimplifiedCreditNote).Replace("{VAT}", txtUID.Text.Trim()).Replace("{UUID}", GetUUID());
            d = EgsSigner.GetSignedInvoice(invoice, EgsData.PreBinarySecurityToken, EgsData.PrivateKey);
            api.InvoiceComplianceCheck(Utils.Base64Encode(d.SignedInvoice), d.Uuid, d.InvoiceHash, EgsData.PreBinarySecurityToken, EgsData.PreSecret, "SIMPLIFIED_CREDIT_NOTE", APISimplifiedCheckC);

            ApiEvents APISimplifiedCheckD = new ApiEvents();
            APISimplifiedCheckD.Complete += APISimplifiedCheck_Complete;
            APISimplifiedCheckD.Error += APISimplifiedCheck_Error;

            invoice = Utils.Base64Decode(SampleInvoices.SimplifiedDebitNote).Replace("{VAT}", txtUID.Text.Trim()).Replace("{UUID}", GetUUID());
            d = EgsSigner.GetSignedInvoice(invoice, EgsData.PreBinarySecurityToken, EgsData.PrivateKey);
            api.InvoiceComplianceCheck(Utils.Base64Encode(d.SignedInvoice), d.Uuid, d.InvoiceHash, EgsData.PreBinarySecurityToken, EgsData.PreSecret, "SIMPLIFIED_DEBIT_NOTE", APISimplifiedCheckD);

        }

        private void APISimplifiedCheck_Error(object? sender, EventArgs e)
        {

        }

        private void APISimplifiedCheck_Complete(object? sender, EventArgs e)
        {
            ApiEventArgs ex = (ApiEventArgs)e;
            //LogGreen(Utils.FormatJson(ex.Data));
            _wait = false;
        }

        private void doStandardCheck()
        {
            Api api = new Api();
            ApiEvents APIStandardCheck = new ApiEvents();
            APIStandardCheck.Complete += APIStandardCheck_Complete;
            APIStandardCheck.Error += APIStandardCheck_Error;


            string invoice = Utils.Base64Decode(SampleInvoices.StandardInvoice).Replace("{VAT}", txtUID.Text.Trim()).Replace("{UUID}", GetUUID());
            SignedInvoiceData d = EgsSigner.GetSignedInvoice(invoice, EgsData.PreBinarySecurityToken, EgsData.PrivateKey);
            api.InvoiceComplianceCheck(Utils.Base64Encode(d.SignedInvoice), d.Uuid, d.InvoiceHash, EgsData.PreBinarySecurityToken, EgsData.PreSecret, "STANDARD_INVOICE", APIStandardCheck);

            ApiEvents APIStandardCheckC = new ApiEvents();
            APIStandardCheckC.Complete += APIStandardCheck_Complete;
            APIStandardCheckC.Error += APIStandardCheck_Error;

            invoice = Utils.Base64Decode(SampleInvoices.StandardCreditNote).Replace("{VAT}", txtUID.Text.Trim()).Replace("{UUID}", GetUUID());
            d = EgsSigner.GetSignedInvoice(invoice, EgsData.PreBinarySecurityToken, EgsData.PrivateKey);
            api.InvoiceComplianceCheck(Utils.Base64Encode(d.SignedInvoice), d.Uuid, d.InvoiceHash, EgsData.PreBinarySecurityToken, EgsData.PreSecret, "STANDARD_CREDIT_NOTE", APIStandardCheckC);

            ApiEvents APIStandardCheckD = new ApiEvents();
            APIStandardCheckD.Complete += APIStandardCheck_Complete;
            APIStandardCheckD.Error += APIStandardCheck_Error;

            invoice = Utils.Base64Decode(SampleInvoices.StandardDebitNots).Replace("{VAT}", txtUID.Text.Trim()).Replace("{UUID}", GetUUID());
            d = EgsSigner.GetSignedInvoice(invoice, EgsData.PreBinarySecurityToken, EgsData.PrivateKey);
            api.InvoiceComplianceCheck(Utils.Base64Encode(d.SignedInvoice), d.Uuid, d.InvoiceHash, EgsData.PreBinarySecurityToken, EgsData.PreSecret, "STANDARD_DEBIT_NOTE", APIStandardCheckD);
        }

        private void APIStandardCheck_Error(object? sender, EventArgs e)
        {

        }

        private void APIStandardCheck_Complete(object? sender, EventArgs e)
        {
            ApiEventArgs ex = (ApiEventArgs)e;
            //LogGreen(Utils.FormatJson(ex.Data));
            _wait = false;
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Name = txtON.Text;
            Properties.Settings.Default.Branch = txtOUN.Text;
            Properties.Settings.Default.CRNo = txtCN.Text;
            Properties.Settings.Default.Address = txtRegAddress.Text;
            Properties.Settings.Default.VATNo = txtUID.Text;
            Properties.Settings.Default.EGSNo = txtSerialNumber.Text;
            Properties.Settings.Default.Save();

            rtConsole.Clear();
            LogTitle("Running Onboarding Sequences ...");
            if (validateForm())
            {


                GenerateCSR();

                IssuePreComplianceCSID();

            }
        }

        private void btnFinalyze_Click(object sender, EventArgs e)
        {
            Api api = new Api();
            ApiEvents ProductionCSIDEVT = new ApiEvents();
            ProductionCSIDEVT.Complete += ProductionCSIDEVT_Complete;
            ProductionCSIDEVT.Error += ProductionCSIDEVT_Error;
            api.IssueProductionCSID(EgsData.PreBinarySecurityToken, EgsData.PreSecret, EgsData.PreRequestID, ProductionCSIDEVT);
        }

        private void ProductionCSIDEVT_Error(object? sender, EventArgs e)
        {
            ApiEventArgs apiEventArgs = (ApiEventArgs)e;
            LogErr("ONBOARDING FAILED : " + apiEventArgs.Ex.Message);
            LogErr(apiEventArgs.Ex.StackTrace);
        }

        private void ProductionCSIDEVT_Complete(object? sender, EventArgs e)
        {
            var data = ((ApiEventArgs)e).Data;
            JObject job = JObject.Parse(data);
            LogIt(job.ToString());
            EgsData.ProductionSecret = job["secret"].ToString();
            EgsData.ProductionSecurityToken = job["binarySecurityToken"].ToString();
            if (job["dispositionMessage"].ToString().Equals("ISSUED"))
            {
                //File.WriteAllText(Application.StartupPath + "onboarding\\onboarding.json", data);
                LogIt("ONBOARDING SUCCESSFULLY COMPLETED...");
                LogGreen(Utils.FormatJson(data));
                SaveEGS();
            }
            else
            {
                LogErr("ONBOARDING FAILED :( ");
            }

        }
        private void SaveEGS()
        {
            JObject job = new JObject();
            job["PUBLIC_KEY"] = EgsData.PublicKey;
            job["PRIVATE_KEY"] = EgsData.PrivateKey;
            job["PRE_BINARY_TOKEN"] = EgsData.PreBinarySecurityToken;
            job["PRE_SECRET"] = EgsData.PreSecret;
            job["CSR_REQUEST_ID"] = EgsData.PreRequestID;
            job["PROFUCTION_BINARY_TOKEN"] = EgsData.ProductionSecurityToken;
            job["PRODUCTION_SECRET"] = EgsData.ProductionSecret;

            string egs = job.ToString();

            //string en_egs = AESCrypto.Encrypt(egs, "Uw4wG4OW0ERO8h083dgscEoOQbItNIMAGH8Hsd1wh17uZrtah9");
            Random rnd = new Random();
            string fname = "EGS_" + rnd.Next(11111, 99999).ToString() + ".egs";
            File.WriteAllText(fname, egs);

            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                if(chkStandard.Checked)
                {
                    File.WriteAllText(folderDialog.SelectedPath + "\\standard_egs.json", egs);
                }
                if (chkSimplified.Checked)
                {
                    File.WriteAllText(folderDialog.SelectedPath + "\\simplified_egs.json", egs);
                }
                LogTitle("EGS FILE SAVED ON " + folderDialog.SelectedPath + "  ... Bye :)");
            }
            else
            {
                LogTitle("EGS FILE SAVED ON " + fname + "  ... Bye :)");
            }
        }

        private void txtUID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
