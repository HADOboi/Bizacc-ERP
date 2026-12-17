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
namespace atACC.ADM.Tools
{
    public partial class BarcodeFieldsView : FormBase
    {
        atACCContextEntities db;
        ContextMenu contextmenu;
        public BarcodeFieldsView()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void PopulateContextMenu()
        {
            contextmenu = new ContextMenu();
            MenuItem cmCopyClipBoard = new MenuItem("Copy");
            cmCopyClipBoard.Click += new EventHandler(cmCopyClipBoard_Click);
            contextmenu.MenuItems.Add(cmCopyClipBoard);
            
        }

        void cmCopyClipBoard_Click(object sender, EventArgs e)
        {
            if(dgFields.CurrentRow == null) { return; }
            string sFieldName= dgFields.CurrentRow.Cells[col_Name.Name].Value.ToString();
            Clipboard.SetText(sFieldName);
        }
        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (dgFields.CurrentRow == null) { return; }
            string sFieldName= dgFields.CurrentRow.Cells[col_Name.Name].Value.ToString();
            Clipboard.SetText(sFieldName);
        }

        private void BarcodeFieldsView_Load(object sender, EventArgs e)
        {
            PopulateContextMenu();
            db = atContext.CreateContext();
            var entFields = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BarcodeFields)
                .Select(x => new { Name="@" + x.Name + "@" , Description  = x.Name }).ToList();
                ;
            entFields.Add(new { Name = "@TexBarcode@", Description = "Textiles Barcode" });
            entFields.Add(new { Name = "@SalesQty@", Description = "Sales Qty" });
            entFields.Add(new { Name = "@SalesRate@", Description = "Sales Rate" });
            entFields.Add(new { Name = "@SalesAmount@", Description = "Sales Amount" });
            entFields.Add(new { Name = "10000007", Description = "EAN-8 Barcode" });
            entFields.Add(new { Name = "100000000007", Description = "UPC-A Barcode" });
            entFields.Add(new { Name = "1000000000009", Description = "EAN-13 Barcode" });
            
            dgFields.AutoGenerateColumns = false;
            dgFields.DataSource = entFields;
          

        }

        private void dgFields_MouseClick(object sender, MouseEventArgs e)
        {
           
                contextmenu.Show(dgFields, e.Location);
            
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
}
