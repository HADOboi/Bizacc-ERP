using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using Timer = System.Windows.Forms.Timer;
using System.Timers;
using atACC.CommonExtensions;

namespace DataTransfer
{
    public partial class DataTransferView : Form
    {
        #region Private Variables
        ToolStripMenuItem menuItemShow;
        #endregion
        #region Constructor
        public DataTransferView()
        {
            InitializeComponent();
        }
        #endregion
        #region private Methods
        private void SaveSettings()
        {
            Properties.Settings.Default.ServerHost = txtserverhost.Text;
            Properties.Settings.Default.ServerDatabase = txtserverdatabase.Text;
            Properties.Settings.Default.ClientHost = txtclienthost.Text;
            Properties.Settings.Default.ClientDatabase = txtclientdatabase.Text;
            Properties.Settings.Default.SalesInvoice = chkSales.Checked;
            Properties.Settings.Default.SalesReturn = chksalesreturn.Checked;
            Properties.Settings.Default.PurchaseInvoice = chkpurchaseinvoice.Checked;
            Properties.Settings.Default.PurchaseReturn = chkpurchasereturn.Checked;
            Properties.Settings.Default.StockTransfer = chkstocktransfer.Checked;
            Properties.Settings.Default.StockReceive = chkstockreceive.Checked;
            Properties.Settings.Default.serverusername = txtserverUserName.Text;
            Properties.Settings.Default.serverpassword = txtserverpassword.Text;
            Properties.Settings.Default.clientusername = txtclientusername.Text;
            Properties.Settings.Default.clientpassword = txtclientpassword.Text;
            Properties.Settings.Default.pos = chkpos.Checked;
            Properties.Settings.Default.DeliveryNote = chkdeliverynote.Checked;
            Properties.Settings.Default.CashReceipt = chkcashreceipt.Checked;
            Properties.Settings.Default.CashPayment = chkcashPayment.Checked;
            Properties.Settings.Default.AutoTransferMasters = chkAutoTransMaster.Checked;
            Properties.Settings.Default.InventoryBeforeDays = txtBeforeDays.Text.ToInt32();
            Properties.Settings.Default.Save();
        }
        private void ReloadSettings()
        {
            txtserverhost.Text = Properties.Settings.Default.ServerHost;
            txtserverdatabase.Text = Properties.Settings.Default.ServerDatabase;
            txtclienthost.Text = Properties.Settings.Default.ClientHost;
            txtclientdatabase.Text = Properties.Settings.Default.ClientDatabase;
            chkSales.Checked = Properties.Settings.Default.SalesInvoice;
            chksalesreturn.Checked = Properties.Settings.Default.SalesReturn;
            chkpurchaseinvoice.Checked = Properties.Settings.Default.PurchaseInvoice;
            chkpurchasereturn.Checked = Properties.Settings.Default.PurchaseReturn;
            chkstocktransfer.Checked = Properties.Settings.Default.StockTransfer;
            chkstockreceive.Checked = Properties.Settings.Default.StockReceive;
            txtserverUserName.Text = Properties.Settings.Default.serverusername;
            txtserverpassword.Text = Properties.Settings.Default.serverpassword;
            txtclientusername.Text = Properties.Settings.Default.clientusername;
            txtclientpassword.Text = Properties.Settings.Default.clientpassword;
            chkpos.Checked = Properties.Settings.Default.pos;
            chkdeliverynote.Checked = Properties.Settings.Default.DeliveryNote;
            chkcashreceipt.Checked = Properties.Settings.Default.CashReceipt;
            chkcashPayment.Checked = Properties.Settings.Default.CashPayment;
            chkAutoTransMaster.Checked = Properties.Settings.Default.AutoTransferMasters;
            txtBeforeDays.Text = Properties.Settings.Default.InventoryBeforeDays.ToString();
            DataTransferHelper.initConnectionString();
            tmr.Enabled = chkAutoTransMaster.Checked;
        }
        private bool ValidateForm()
        {
            errPrvdr.Clear();
            if (txtserverhost.Text.Trim() == "")
            {
                errPrvdr.SetError(txtserverhost, "Server host must be selected!");
                txtserverhost.Focus();return false;
            }
            if (txtserverdatabase.Text.Trim()=="")
            {
                errPrvdr.SetError(txtserverdatabase, "Server database must be selected!");
                txtserverdatabase.Focus(); return false;
            }
            if (txtclienthost.Text.Trim() == "")
            {
                errPrvdr.SetError(txtclienthost, "Client host must be selected!");
                txtclienthost.Focus(); return false;
            }
            if (txtclientdatabase.Text.Trim() == "")
            {
                errPrvdr.SetError(txtclientdatabase, "Client database must be selected!");
                txtclientdatabase.Focus(); return false;
            }
            if (txtserverUserName.Text.Trim() == "")
            {
                errPrvdr.SetError(txtserverUserName, "Server user name must be selected!");
                txtserverUserName.Focus(); return false;
            }
            if (txtserverpassword.Text.Trim() == "")
            {
                errPrvdr.SetError(txtserverpassword, "Server password must be selected!");
                txtserverpassword.Focus(); return false;
            }
            if (txtclientusername.Text.Trim() == "")
            {
                errPrvdr.SetError(txtclientusername, "Client user name must be selected!");
                txtclientusername.Focus(); return false;
            }
            if (txtclientpassword.Text.Trim() == "")
            {
                errPrvdr.SetError(txtclientpassword, "Client password must be selected!");
                txtclientpassword.Focus(); return false;
            }
            return true;
        }
        private void CreateContextMenu()
        {
            ContextMenuStrip menuStrip = new ContextMenuStrip();
            menuItemShow = new ToolStripMenuItem("Hide");
            menuItemShow.Click += MenuItemShow_Click; ;
            menuItemShow.Name = "Show";
            menuStrip.Items.Add(menuItemShow);
            ToolStripMenuItem menuItemExit = new ToolStripMenuItem("Exit");
            menuItemExit.Click += MenuItemExit_Click;
            menuItemExit.Name = "Exit";
            menuStrip.Items.Add(menuItemExit);
            notifyIcon1.ContextMenuStrip = menuStrip;
        }
        private void MenuItemShow_Click(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                menuItemShow.Text = "Show";
                this.Visible = false;
            }
            else
            {
                menuItemShow.Text = "Hide";
                this.Visible = true;
                this.WindowState = FormWindowState.Normal;
            }
        }
        private void MenuItemExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        #endregion
        #region events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) { return; }
            SaveSettings();
            MessageBox.Show("Settings Saved!");
            ReloadSettings();
            
        }

        private void DataTransferView_Load(object sender, EventArgs e)
        {
            ReloadSettings();
            CreateContextMenu();
            LockButtons(false);
        }

        private void btnDownloadMasterData_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Downloading Masters...";
                if (DataTransferHelper.DownloadMastersAndSettings())
                {
                    lblStatus.Text = "";
                    MessageBox.Show("Master datas downloaded!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            //if(DataTransferHelper.TransferData(ENTransactions.SalesInvoice))
            //{
            //    MessageBox.Show("All Sales Pushed to Server");
            //}

            int iPending = 1;
            TransferSalesInvoice transferSI = new TransferSalesInvoice();
            while (iPending > 0)
            {
                iPending = Convert.ToInt32(DataTransferHelper.GetStatus("SI"));
                lblStatus.Text = "Transferring Sales Invoice Vouchers : " + iPending.ToString();
                lblStatus.Refresh();
                Application.DoEvents();

                transferSI.Transfer();
            }
            lblStatus.Text = "All Sales Invoice Vouchers Pushed to Server";


            TransferSalesEstimation transferSE = new TransferSalesEstimation();
            lblStatus.Text = "Transferring Sales Estimatiion Vouchers  ";
            lblStatus.Refresh();
            Application.DoEvents();
            transferSE.Transfer();

            lblStatus.Text = "All Sales Vouchers Pushed to Server";
        }

        private void btnSalesReturn_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.SalesReturn))
            {
                MessageBox.Show("All Sales Return Pushed to Server");
            }
        }

        private void btnPurchaseInvoice_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.PurchaseInvoice))
            {
                MessageBox.Show("All Purchase Invoice Pushed to Server");
            }
        }

        private void btnPurchaseReturn_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.PurchaseReturn))
            {
                MessageBox.Show("All Purchase Return Pushed to Server");
            }
        }

        private void btnStockTransfer_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.StockTransfer))
            {
                MessageBox.Show("All Stock Transfer Pushed to Server");
            }
        }

        private void btnStockReceive_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.StockReceive))
            {
                MessageBox.Show("All Stock Receive Pushed to Server");
            }
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            //DateTime dtStart = DateTime.Now;
            int iPending = 1;
            TransferPOS transferPOS = new TransferPOS();
            while (iPending > 0)
            {
                iPending = Convert.ToInt32(DataTransferHelper.GetStatus("POS"));
                lblStatus.Text = "Transferring POS Vouchers : " + iPending.ToString();
                lblStatus.Refresh();
                Application.DoEvents();

                //DataTransferHelper.TransferData(ENTransactions.POS);
                transferPOS.Transfer();
            }
            lblStatus.Text = "All POS Vouchers Pushed to Server";
            //MessageBox.Show("All POS Pushed to Server", this.Text);
            //if (DataTransferHelper.TransferData(ENTransactions.POS))
            //{

            //    MessageBox.Show("All POS Pushed to Server");
            //}
        }
        #endregion
        private void btnTestServer_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) { return; }
            SaveSettings();
            ReloadSettings();
            this.Cursor = Cursors.WaitCursor;
            using (SqlConnection conn = new SqlConnection(Common.sServerConnectionString))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("Server connection success!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btnTestClient_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) { return; }
            SaveSettings();
            ReloadSettings();
            this.Cursor = Cursors.WaitCursor;
            using (SqlConnection conn = new SqlConnection(Common.sClientConnectionString))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("Client connection success!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            this.Cursor = Cursors.Arrow;
        }

        private void DataTransferView_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                menuItemShow.Text = "Show";
                this.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (DataTransferHelper.DownloadMasters())
                {
                    MessageBox.Show("Master datas downloaded!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btnGenerateLinkServer_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (DataTransferHelper.GenerateLinkedServer())
                {
                    MessageBox.Show("Linked server generated!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btnDeliveryNote_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.DeliveryNote))
            {
                MessageBox.Show("All Delivery Note Pushed to Server");
            }
        }

        private void btnCashReceipt_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.CashReceipt))
            {
                MessageBox.Show("All Cash Receipt Pushed to Server");
            }
        }

        private void btnCashPayment_Click(object sender, EventArgs e)
        {
            if (DataTransferHelper.TransferData(ENTransactions.CashPayment))
            {
                MessageBox.Show("All Cash Payment Pushed to Server");
            }
        }

        private void btnTransferProds_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (DataTransferHelper.DownloadProducts())
                {
                    MessageBox.Show("Product datas downloaded!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            tmr.Enabled = false;
            lblStatus.Text = "Downloading..."; lblStatus.Refresh(); this.Refresh();
            DataTransferHelper.DownloadProducts();
            DataTransferHelper.DownloadProductGroups();
            lblStatus.Text = "Last Updated: " + DateTime.Now.ToShortTimeString(); lblStatus.Refresh(); this.Refresh();
            tmr.Enabled = true;
        }

        private void btnProdGroup_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (DataTransferHelper.DownloadProductGroups())
                {
                    MessageBox.Show("Product Group datas downloaded!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Remaining Vouchers : " + DataTransferHelper.GetStatus("POS");
        }
        private void LockButtons(bool bln)
        {
            groupBox1.Enabled = bln;
            groupBox2.Enabled = bln;
            btnGenerateLinkServer.Enabled = bln;
            btnDownloadMasterData.Enabled = bln;
            btnTransferProds.Enabled = bln;
            btnProdGroup.Enabled = bln;
            chkAutoTransMaster.Enabled = bln;
            groupBox3.Enabled = bln;
            foreach (Control item in groupBox4.Controls)
            {
                if (item.Name == btnPOS.Name)
                    item.Enabled = chkpos.Checked;
                else if (item.Name == btnSales.Name)
                    item.Enabled = chkSales.Checked;
                else
                    item.Enabled = false;
            }
            
        }

        private void chkUnlock_CheckedChanged(object sender, EventArgs e)
        {
            LockButtons(chkUnlock.Checked);
        }

        private void btnDownloadInventory_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (DataTransferHelper.DownloadInventory())
                {
                    MessageBox.Show("Inventory downloaded!", this.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void txtBeforeDays_TextChanged(object sender, EventArgs e)
        {

        }

        private void lnkVerifyPOS_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            lblStatus.Text = "Verifying...";
            lblStatus.Refresh();
            TransferPOS transferPOS = new TransferPOS();
            transferPOS.Verify();
            lblStatus.Text = "Verification Completed, please transfer again.";
        }


    }
}
