using atACC.ADM.Tools;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.UserControls;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.UI.SubForms
{
    public partial class DocumentExpiryReminderView : FormBase
    {
        public string m_NumberFormat;
        public DocumentExpiryReminderView(DataTable dt)
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            dgDetails.DataSource = dt;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DocumentExpiryReminderView_Shown(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }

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
                    Close();
                }
                else if (_Type == "Com")
                {
                    aniHelper.DrillDownTransactionAsNewTab(EnContextID.ADM_CompanyDocumentsView, _ID);
                    Close();
                }
            }
        }

        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ColView.Index)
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
