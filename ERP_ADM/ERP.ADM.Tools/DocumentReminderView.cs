using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using LocalORM;
using Microsoft.SqlServer.Server;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.ADM.Tools
{
    public partial class DocumentReminderView : UserControl
    {
        #region Private Variables
        public string m_NumberFormat;
        #endregion

        public bool IsEmpty { get; set; }
        public DataTable DataSource { get; set; }
        #region Constructor
        public DocumentReminderView()
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            ColIssueDate.DefaultCellStyle.Format = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            ColExpiryDate.DefaultCellStyle.Format = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            foreach (DataGridViewColumn col in dgDetails.Columns)
            {
                col.HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
            }
        }
        public void fnPopulateDocumentReminderReceipt()
        {
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LoginUserID ", GlobalFunctions.LoginUserID));
            sqlParameters.Add(new SqlParameter("BranchID ", GlobalFunctions.LoginLocationID));
            ds = _sqlhelper.ExecuteProcedure("SPDocumentReminder", sqlParameters);

            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = this.DataSource = ds.Tables[0];
            IsEmpty = dgDetails.Rows.Count == 0;
        }
        

        #endregion

        #region Form Events
        private void dgDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.CurrentRow.DataBoundItem != null)
            {
                string _Type = dgDetails.CurrentRow.Cells[ColTransactionType.Name].Value.ToString();
                int _ID = dgDetails.CurrentRow.Cells[ColID.Name].Value.ToInt32();
                ANIHelper aniHelper = new ANIHelper();
                if (_Type == "Emp")
                {
                    aniHelper.DrillDownTransactionAsNewTab(EnContextID.PRS_EmployeeView, _ID);
                }
                else if( _Type == "Com")
                {
                    aniHelper.DrillDownTransactionAsNewTab(EnContextID.ADM_CompanyDocumentsView, _ID);
                }
            }
        }
        private void DocumentReminderView_Load(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }

        #endregion

        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == ColView.Index)
            {
                DataRowView drv = dgDetails.CurrentRow.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    if (drv[ColTransactionType.DataPropertyName].ToString() == "Com")
                    {
                        int docId = drv[ColID.DataPropertyName].ToInt32();
                        using (atACCContextEntities db = atContext.CreateContext())
                        {
                            CompanyDocument doc = db.CompanyDocuments.FirstOrDefault(x => x.id == docId);
                            if (doc != null && doc.Attachment != null)
                            {
                                Image img = GlobalFunctions2.byteArrayToImage(doc.Attachment);
                                if (img != null)
                                {
                                    ImageViewer frm = new ImageViewer();
                                    frm.StartPosition = FormStartPosition.CenterParent;
                                    frm.picImage.BackgroundImage = img;
                                    frm.ShowDialog();
                                }
                                else
                                {
                                    try
                                    {
                                        byte[] filebytes = doc.Attachment;
                                        string sExtension = GlobalFunctions.GetExtensionFromByteArray(filebytes);
                                        string sTemFile = Application.StartupPath + "\\Attachment." + sExtension;
                                        File.WriteAllBytes(sTemFile, filebytes);
                                        Process.Start(sTemFile);
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.Message);
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }
    }
}
