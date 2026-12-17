using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using LocalORM;

namespace atACC.ANI.Transactions
{
    public partial class GroupWisePrinterView : FormBase
    {
        #region Private Variable
        atACCContextEntities db;
        SettingsDbEntities sdb;
        #endregion
        #region Construcotr
        public GroupWisePrinterView()
        {
            InitializeComponent();
            dgUserBranch.AutoGenerateColumns = false;
        }
        #endregion
        #region Private Methods
        private void PopulateCombos()
        {
            DataTable Dt = new DataTable();
            DataColumn dcName = new DataColumn("PrinterName");
            Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["PrinterName"] = printer;
                Dt.Rows.Add(newRow);
            }
            DataRow defRow = Dt.NewRow();
            defRow["PrinterName"] = MessageKeys.MsgDefault;
            Dt.Rows.Add(defRow);

            colPrinter.DataSource = null;
            colPrinter.DisplayMember = "PrinterName";
            colPrinter.ValueMember = "PrinterName";
            colPrinter.DataSource = Dt;

        }
        private void FillData()
        {
            List<int> GroupIds = db.Products.Select(x => x.FK_ProductGroupID ?? 0).Distinct().ToList();
            List<ProductGroup> groups = db.ProductGroups.Where(x => GroupIds.Contains(x.id)).ToList();
            List<GroupWisePrinter> grpprinters = sdb.GroupWisePrinters.Where(x=> x.DbName == GlobalFunctions.DatabaseName).ToList();
            var source = (from pg in groups
                          join pr in grpprinters on pg.id equals pr.GroupID into gj
                     from prset in gj.DefaultIfEmpty()
                     where GroupIds.Contains(pg.id)
                     select new GrouWisePrinterSource()
                     {
                         GroupID = pg.id,
                         GroupName = pg.Name,
                         PrinterName = prset?.PrinterName ?? MessageKeys.MsgDefault
                     }).ToList();
            dgUserBranch.DataSource = source;
        }

        #endregion

        private void GroupWisePrinterView_Load(object sender, EventArgs e)
        {
            db = atContext.CreateContext();
            sdb = new SettingsDbEntities();
            
            
            PopulateCombos();
            FillData();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            foreach (GroupWisePrinter item in sdb.GroupWisePrinters.Where(x=> x.DbName == GlobalFunctions.DatabaseName).ToList())
            {
                sdb.DeleteObject(item);
            }
            int i = 0;
            foreach (DataGridViewRow item in dgUserBranch.Rows)
            {
                GrouWisePrinterSource printerSource = (GrouWisePrinterSource)item.DataBoundItem;
                if (printerSource != null)
                {
                    GroupWisePrinter printer = new GroupWisePrinter()
                    {
                        id = ++i,
                        DbName = GlobalFunctions.DatabaseName,
                        GroupID = printerSource.GroupID,
                        PrinterName = printerSource.PrinterName
                    };
                    sdb.GroupWisePrinters.AddObject(printer);
                }
            }
            sdb.SaveChanges();
            atMessageBox.Show("Group Printer Mapping Saved!");
            DialogResult = DialogResult.OK;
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
    }
    class GrouWisePrinterSource
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public string PrinterName { get; set; }
    }
}
