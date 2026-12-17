using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using atACCFramework.Common;
using atACCORM;
using Newtonsoft.Json;

namespace atACC.ANI.Transactions.SubForms
{
    public partial class ZATCAResultView : BFormBase
    {
        string _vno;
        public ZATCAResultView(string sVNo)
        {
            InitializeComponent();
            _vno = sVNo;
            lblHeading.Text += " : " + sVNo;
        }

        private void LoadData()
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                EInvoiceHDR hdr = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == _vno 
                    && x.ACstate != null
                    && !x.ACstate.Contains("Call failed"));
                if (hdr == null)
                {
                    atMessageBox.Show("Invoice Not Submitted");
                    Close();
                }
                else
                {
                    // Read the JSON content
                    byte[] data = Convert.FromBase64String(hdr.OutLog);
                    string jsonContent = Encoding.UTF8.GetString(data);

                    try
                    {
                        // Deserialize the JSON data into the ApiResponse object
                        ApiResponse response = JsonConvert.DeserializeObject<ApiResponse>(jsonContent);

                        // Access and print data
                        //Console.WriteLine($"Reporting Status: {validationData.ReportingStatus}");
                        //Console.WriteLine($"Validation Status: {validationData.ValidationResults.Status}");

                        //Console.WriteLine("\nInfo Messages:");
                        //foreach (var message in validationData.ValidationResults.InfoMessages)
                        //{
                        //    Console.WriteLine($"- {message.Text} (Code: {message.Code})");
                        //}

                        dgWarn.Rows.Clear();
                        foreach (var info in response.WarningMessages)
                        {
                            dgWarn.Rows.Add(info.MessageText);
                        }

                        dgError.Rows.Clear();
                        foreach (var info in response.ErrorMessages)
                        {
                            dgError.Rows.Add(info.MessageText);
                        }
                    }
                    catch (Exception)
                    {

                        atMessageBox.Show("Invalid Result.\n" + jsonContent);
                        Close();
                    }
                    
                }
            }
            
        }

        private void ZATCAResultViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnResubmit_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show("Are you sure to submit voucher no " + _vno, MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ANICommon.SubmitInvoiceZATCA(new SqlHelper(), _vno);
                LoadData();
            }
        }
    }

    // Classes to map the JSON structure

    public class Message
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("message")]
        public string MessageText { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class ApiResponse
    {
        [JsonProperty("infoMessages")]
        public List<Message> InfoMessages { get; set; }

        [JsonProperty("warningMessages")]
        public List<Message> WarningMessages { get; set; }

        [JsonProperty("errorMessages")]
        public List<Message> ErrorMessages { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

}
