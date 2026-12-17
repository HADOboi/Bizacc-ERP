using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using Ionic.Zip;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Xml.Serialization;
using System.Security.Policy;
using System.Net.Http;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LiveUpdater
{
    public partial class LiveUpdater : Form
    {
        string sSource = @"https://bizaccerp.com/erp-setup/";
        string sDest = Application.StartupPath + "\\" + "Setup Files.zip";
        Int64 bytes_total, bytes_rcvd;
        String sAppName;
        string sNewVers;
        bool blnAutoRun;

        public LiveUpdater(bool autoRun)
        {
            InitializeComponent();
            lblMsg.Text = lblPerc.Text = lblStatus.Text = "";
            progressBar.Minimum = 0;
            progressBar.Step = 10;
            progressBar.Maximum = 10000;
            progressBar.Visible = false;
            sAppName = lblCaption.Text;
            blnAutoRun = autoRun;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }
        private void SetMsg(string sMsg)
        {
            lblMsg.Text = sMsg;
            lblMsg.Refresh();
            this.Refresh();
        }
        private void AddNewReports(string sPath)
        {
            List<string> fromFiles = Directory.GetFiles(sPath + "\\Default").ToList();
            List<string> toFiles = Directory.GetFiles(sPath).ToList();
            foreach (var fitem in fromFiles)
            {
                string newFilePath = sPath + fitem.Substring((sPath + "\\Default").Length);
                if(!toFiles.Any(x=> x == newFilePath))
                    File.Copy(fitem, newFilePath);
            }
        }
        private void UpdateReports(string sPath)
        {
            List<string> fromFiles = Directory.GetFiles(sPath + "\\Default").ToList();
            List<string> toFiles = Directory.GetFiles(sPath).ToList();

            //Copy Current formats
            if (!Directory.Exists(sPath + "\\Old"))
                Directory.CreateDirectory(sPath + "\\Old");
            foreach (var fitem in toFiles)
            {
                string newFilePath = sPath + "\\Old\\" + fitem.Substring((sPath).Length);
                File.Copy(fitem, newFilePath, true);
            }

            //replace default formats
            foreach (var fitem in fromFiles)
            {
                string newFilePath = sPath + fitem.Substring((sPath + "\\Default").Length);
                File.Copy(fitem, newFilePath, true);
            }
        }
        private bool IsApplicationRunning()
        {
            const string appName = "ERP.UI";
            Process[] pname = Process.GetProcessesByName(appName);

            if (pname.Length != 0)
            {
                MessageBox.Show("Please close the application before proceeding.", pname[0].ProcessName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        private void lbClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbClose_MouseEnter(object sender, EventArgs e)
        {
            lbClose.BackColor = Color.Red;
            lbClose.ForeColor = Color.White;
        }

        private void lbClose_MouseLeave(object sender, EventArgs e)
        {
            lbClose.BackColor = pnlHeader.BackColor;
            lbClose.ForeColor = Color.Black;
        }

        private async void btnStart_ClickAsync(object sender, EventArgs e)
        {
            try
            {
                //if (IsApplicationRunning()) return;

                pnlLoad.Visible = true;
                pnlLoad.Refresh();
                btnStart.Enabled = lbClose.Enabled = lblVersion.Visible = cmbVersion.Visible = false;
                progressBar.Value = 0;
                progressBar.Visible = true;
                lblHeading.Text = "Uptating ...";
                SetMsg("Downloading");


                sSource += "Setup%20Files.zip";

                if (File.Exists(sDest))
                    File.Delete(sDest);

                //using (var client = new WebClient())
                //{
                //    client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
                //    client.OpenRead(sSource);
                //    bytes_total = Convert.ToInt64(client.ResponseHeaders["Content-Length"]);
                //    progressBar.Maximum = Convert.ToInt32(bytes_total);
                //    //client.DownloadFileCompleted += new AsyncCompletedEventHandler(client_DownloadFileCompleted);
                //    //client.DownloadProgressChanged += new DownloadProgressChangedEventHandler(client_DownloadProgressChanged);
                //    client.DownloadFile(new Uri(sSource), sDest);
                //}


                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMinutes(10);
                    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                    try
                    {
                        using (var response = await httpClient.GetAsync(sSource, HttpCompletionOption.ResponseHeadersRead))
                        {
                            response.EnsureSuccessStatusCode();

                            var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                            var canReportProgress = totalBytes != -1;
                            progressBar.Maximum = Convert.ToInt32(totalBytes);

                            using (var contentStream = await response.Content.ReadAsStreamAsync())
                            using (var fileStream = new FileStream(sDest, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                            {
                                var buffer = new byte[8192];
                                long totalRead = 0;
                                int bytesRead;
                                int lastProgress = 0;

                                while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                                {
                                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                                    totalRead += bytesRead;

                                    if (canReportProgress)
                                    {
                                        int progress = (int)((totalRead * 100) / totalBytes);
                                        if (progress != lastProgress)
                                        {
                                            progressBar.Value = Convert.ToInt32(totalRead);
                                            progressBar.Update();
                                            progressBar.Refresh();
                                            lblPerc.Text = progress.ToString() + "%";
                                            lblPerc.Refresh();

                                            lblStatus.Text = ((decimal)totalRead / (1024 * 1024)).ToString("0.0") + " MB of " + ((decimal)progressBar.Maximum / (1024 * 1024)).ToString("0.0") + " MB downloaded";


                                            //Console.Write($"\rDownload progress: {progress}%   ");
                                            lastProgress = progress;
                                        }
                                    }
                                }
                                fileStream.Close();
                            }
                        }
                        //Download completed, Updating
                        try
                        {
                            lblStatus.Text = "";
                            DoUpdate();
                        }
                        catch (Exception ex)
                        {
                            btnStart.Enabled = lbClose.Enabled = true;
                            MessageBox.Show("Something went wrong please try again after sometime.\n" + ex.Message, sAppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        if(ex.InnerException != null)
                            MessageBox.Show("\nError: " + ex.InnerException.Message, Text);
                        else
                            MessageBox.Show("\nError: " + ex.Message, Text);
                    }

                }
            }
            catch (WebException ex)
            {
                Console.WriteLine("Status: " + ex.Status);

                if (ex.Response != null)
                {
                    using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        string responseText = reader.ReadToEnd();
                        Console.WriteLine("Server Response: " + responseText);
                    }
                }
                else
                {
                    Console.WriteLine("Exception: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                btnStart.Enabled = lbClose.Enabled = true;
                picBox.Visible = false;
                MessageBox.Show("Something went wrong please try again after sometime.\n" + ex.Message, sAppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void DownloadReleaseNote()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                string sRNDest = Application.StartupPath + "\\" + "Release Note.pdf";
                string sRNDestCopy = Application.StartupPath + "\\" + "Release Note Copy.pdf";
                string sFile = sSource + "Release Note.pdf";

                if (File.Exists(sRNDestCopy))
                    File.Delete(sRNDestCopy);

                if (File.Exists(sRNDest))
                {
                    File.Move(sRNDest, sRNDestCopy);
                }

                using (var client = new WebClient())
                {
                    client.OpenRead(sFile);
                    client.DownloadFile(new Uri(sFile), sRNDest);
                }
                if (!File.Exists(sRNDest) && File.Exists(sRNDestCopy))
                {
                    File.Move(sRNDestCopy, sRNDest);
                }
            }
            finally { this.Cursor = Cursors.Default; }
        }
        private void CheckVersion()
        {
            try
            {
                //Checking Version
                SetMsg("Checking for updates . . .");
                btnStart.Enabled = btnWhatsNew.Enabled = false;
                FileVersionInfo fileVersionInfo = System.Diagnostics.FileVersionInfo.GetVersionInfo(Application.StartupPath + "\\ERP.UI.exe");
                int iCurrentVers = Convert.ToInt32(fileVersionInfo.FileVersion.Replace(".", ""));
                string sSourceVersion = sSource + "Setup Files.zip";// "Version.txt";
                string sOldSourceVersion = sSource + "OldVersion.txt";
                string sOldDate = File.GetLastWriteTime(Application.StartupPath + "\\ERP.UI.exe").ToString("yyyy-MM-dd");
                using (var client = new WebClient())
                {
                    client.OpenRead(sSourceVersion);
                    WebHeaderCollection headers = client.ResponseHeaders;

                    string lastModified = headers["Last-Modified"];
                    DateTime dt = Convert.ToDateTime(lastModified);
                    sNewVers = dt.ToString("yyyy-MM-dd");// client.DownloadString(new Uri(sSourceVersion));
                    //int iNewVers = Convert.ToInt32(sNewVers.Replace(".", ""));
                    string sMsg = sNewVers == sOldDate ? "Already up to date!" : "Update available!";
                    sMsg += "\n\nCurrent Version Date  " +  "\nLatest Version Date     " + ":";
                    SetMsg(sMsg);

                    lblVersion.Text = "\n  :   " + sOldDate + "\n" + "  :   " + sNewVers ;
                    lblVersion.Visible = true;
                    //lblVersion.ForeColor = sNewVers == sOldDate ? Color.Green : Color.Red;

                    //cmbVersion.Items.Add(GetVersionFormat(sNewVers));
                    //cmbVersion.SelectedIndex = 0;
                    //cmbVersion.Visible = true;

                    //string[] sOldVersions = client.DownloadString(new Uri(sOldSourceVersion)).Split(',');
                    //foreach (string item in sOldVersions)
                    //{
                    //    if (item != "") cmbVersion.Items.Add(item);
                    //}
                }
                btnStart.Enabled = btnWhatsNew.Enabled = true;
            }
            catch (Exception ex)
            {
                SetMsg("");
                btnStart.Enabled = btnWhatsNew.Enabled = true;
                MessageBox.Show("Something went wrong please try again after sometime.\n" + ex.Message, sAppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

        }
        private string GetVersionFormat(string sVersion)
        {
            return sVersion.Substring(5, 6);
        }
        private void WaitForFileRelease(string filePath, int checkIntervalMs = 1000)
        {
            while (true)
            {
                try
                {
                    // Try opening the file exclusively
                    using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        break; // If we can open it, file is not locked anymore
                    }
                }
                catch (IOException)
                {
                    // File is still locked — wait and retry
                    Thread.Sleep(checkIntervalMs);
                }
                
            }
        }
        private void DoUpdate()
        {
            SetMsg("Updating");
            progressBar.Value = 0;
            WaitForFileRelease(sDest);
            using (ZipFile zip = ZipFile.Read(sDest))
            {
                progressBar.Maximum = zip.Entries.Count();
                zip.ExtractProgress += new EventHandler<ExtractProgressEventArgs>(zip_ExtractProgress);
                zip.ExtractAll(Application.StartupPath, ExtractExistingFileAction.OverwriteSilently);
            }
            lblStatus.Text = "";
            SetMsg("Adding Report Formats");
            AddNewReports(Application.StartupPath + @"\ADM.Masters.Reports");
            AddNewReports(Application.StartupPath + @"\ADM.Reports");
            AddNewReports(Application.StartupPath + @"\ANI.PrintFormats\MasFormats");
            AddNewReports(Application.StartupPath + @"\ANI.PrintFormats\MasFormatsCrystal");
            AddNewReports(Application.StartupPath + @"\ANI.Reports");
            AddNewReports(Application.StartupPath + @"\HTL.PrintFormats\Crystal Report");
            AddNewReports(Application.StartupPath + @"\HTL.PrintFormats\RDLC");
            AddNewReports(Application.StartupPath + @"\HTL.Reports");
            AddNewReports(Application.StartupPath + @"\PRD.PrintFormats\Crystal Report");
            AddNewReports(Application.StartupPath + @"\PRD.PrintFormats\RDLC");
            AddNewReports(Application.StartupPath + @"\PRD.Reports");
            AddNewReports(Application.StartupPath + @"\PRS.PrintFormats");
            AddNewReports(Application.StartupPath + @"\PRS.Reports");
            AddNewReports(Application.StartupPath + @"\SRV.PrintFormats");
            AddNewReports(Application.StartupPath + @"\SRV.Reports");
            SetMsg("Done!");
            progressBar.Value = progressBar.Maximum;
            btnStart.Enabled = lbClose.Enabled = true;
            pnlLoad.Visible = false;
            lblHeading.Text = "Done.";
            if (!blnAutoRun)
                MessageBox.Show("Application updated successfully!", sAppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        void client_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            try
            {
                lblStatus.Text = "";
                if (bytes_rcvd >= bytes_total)
                    DoUpdate();
                else
                {
                    btnStart.Enabled = lbClose.Enabled = true;
                    if (MessageBox.Show("Download not complete, do you want to try again!", sAppName, MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                        btnStart_ClickAsync(null, null);
                }
            }
            catch (Exception ex)
            {
                btnStart.Enabled = lbClose.Enabled = true;
                MessageBox.Show("Something went wrong please try again after sometime.\n" + ex.Message, sAppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void client_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            progressBar.Value = Convert.ToInt32(e.BytesReceived);
            progressBar.Update();
            progressBar.Refresh();
            lblPerc.Text = e.ProgressPercentage.ToString() + "%";
            lblPerc.Refresh();
            bytes_rcvd = e.BytesReceived;
            lblStatus.Text = ((decimal)e.BytesReceived / (1024 * 1024)).ToString("0.0") + " MB of " + ((decimal)progressBar.Maximum / (1024 * 1024)).ToString("0.0") + " MB downloaded" ;
        }

        void zip_ExtractProgress(object sender, ExtractProgressEventArgs e)
        {
            //progressBar.Maximum = Convert.ToInt32(e.TotalBytesToTransfer / 1024);
            //progressBar.Value = Convert.ToInt32(e.BytesTransferred / 1024);
            if (e.EventType == ZipProgressEventType.Extracting_BeforeExtractEntry)
            {
                if(progressBar.Value < progressBar.Maximum)
                    progressBar.Value++;
                //progressBar.Update();
                progressBar.Refresh();
                if (progressBar.Maximum > 0)
                    lblPerc.Text = (progressBar.Value * 100 / progressBar.Maximum).ToString() + "%";
                else
                    lblPerc.Text = "0%";
                lblStatus.Text = e.EntriesExtracted.ToString() + " of " + e.EntriesTotal.ToString() + " files updated"; 
                lblPerc.Refresh();
                picBox.Refresh();
                lblStatus.Refresh();
            }
        }

        private void btnWhatsNew_Click(object sender, EventArgs e)
        {
            DownloadReleaseNote();
            string sFile = Application.StartupPath + "\\Release Note.pdf";
            if (File.Exists(sFile))
                Process.Start(sFile);
            else
                MessageBox.Show("File not found", this.Text);
        }

        private void lnkUpdateReports_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("Are you sure to update reports", this.Text, MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                UpdateReports(Application.StartupPath + @"\ADM.Masters.Reports");
                UpdateReports(Application.StartupPath + @"\ADM.Reports");
                UpdateReports(Application.StartupPath + @"\ANI.Reports");
                UpdateReports(Application.StartupPath + @"\HTL.Reports");
                UpdateReports(Application.StartupPath + @"\PRD.Reports");
                UpdateReports(Application.StartupPath + @"\PRS.Reports");
                UpdateReports(Application.StartupPath + @"\SRV.Reports");
                MessageBox.Show("Reports updated successfully", this.Text);
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                lnkUpdateReports_LinkClicked(sender, null);
        }

        private void LiveUpdater_Shown(object sender, EventArgs e)
        {
            CheckVersion();
            if (blnAutoRun)
            {                
                btnStart_ClickAsync(sender, e);
            }
        }

        
    }
    
}
