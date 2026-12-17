using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using LocalORM;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACC.Common;
using System.Data.Objects;
using System.Data.SqlClient;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Microsoft.SqlServer.Server;
using System.Globalization;
using atACC.ADM.Tools.Class;

namespace atACC.ADM.Tools
{
    public partial class ShortcutListView : FormBase
    {
        #region Constructor
        public ShortcutListView()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Variables
        List<ShortcutListClass> entShortcutlist;
        #endregion

        #region Populate Events
        private void PopulateSearchCategory()
        {
            var items = new[] {
                      new { Text = "Common", Value = "CM" },
                      new { Text = "Cash Receipt", Value = "CR" },
                      new { Text = "Cash Payment", Value = "CP" },
                      new { Text = "Bank Receipt", Value = "BR" },
                      new { Text = "Bank Payment", Value = "BP" },
                      new { Text = "Bank Reconciliation", Value = "BRE" },
                      new { Text = "Journal Entry", Value = "JE" },
                      new { Text = "Opening Balance", Value = "OB" },
                      new { Text = "Credit Note", Value = "CN" },
                      new { Text = "Debit Note", Value = "DN" },
                      new { Text = "Purchase Invoice", Value = "PI" },
                      new { Text = "Purchase Return", Value = "PR" },
                      new { Text = "Purchase Order", Value = "PO" },
                      new { Text = "Purchase Estimation", Value = "PE" },
                      new { Text = "Material Receipt", Value = "MR" },
                      new { Text = "Sales Invoice", Value = "SI" },
                      new { Text = "Sales Return", Value = "SR" },
                      new { Text = "Sales Order", Value = "SO" },
                      new { Text = "Sales Estimation", Value = "SE" },
                      new { Text = "Delivery Note", Value = "DN" },
                      new { Text = "Counter Sales", Value = "CS" },
                      new { Text = "Floor Sales", Value = "FS" },
                      new { Text = "POS", Value = "POS" },
                      new { Text = "POS-Card Payment", Value = "POS-CRD" },
                      new { Text = "POS-Cash Payment", Value = "POS-CAP" },
                      new { Text = "POS-Payment Window", Value = "POS-PAY" },
                      new { Text = "POS-Product Detail Edit Window", Value = "POS-E" },
                      new { Text = "Service Purchase Invoice", Value = "SVPI" },
                      new { Text = "Service Purchase Order", Value = "SVPO" },
                      new { Text = "Service Sales Invoice", Value = "SVSI" },
                      new { Text = "Service Sales Order", Value = "SVSO" },
                      new { Text = "Opening Stock", Value = "OS" },
                      new { Text = "Excess", Value = "EX" },
                      new { Text = "Shortage", Value = "SH" },
                      new { Text = "Damage", Value = "DG" },
                      new { Text = "Stock Transfer", Value = "STTR" },
                      new { Text = "Stock Receive", Value = "STRE" },
                      new { Text = "Bundling", Value = "BU" }
                  };
            cmbSearchCategory.DisplayMember = "Text";
            cmbSearchCategory.ValueMember = "Value";
            cmbSearchCategory.DataSource = items;
        }
        private void PopulateCommonShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F8", Description = "Save" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F11", Description = "Search" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Combo Search" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + W", Description = "Close" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + T", Description = "Disable or Enable the Tab Order" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Alt + O", Description = "OK" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Alt + S", Description = "Save" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F9", Description = "Open Purchase and Sales History view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F11", Description = "Open POS window from Dashboard" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "Stock Monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Shift + P", Description = "Add POS to Favourite" });
            
            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateCashReceiptShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Billwise allocations window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "New Cashier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateCashPaymentShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Billwise allocations window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "New Cashier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateBankReceiptShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Billwise allocations window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "New Cashier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateBankPaymentShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Billwise allocations window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "New Cashier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateBankReconciliationShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateJournalEntryShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateOpeningBalanceShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateCreditNoteShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Billwise allocations window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateDebitNoteShortcut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Billwise allocations window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePurchaseInvoiceShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Supplier by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F", Description = "Find product from the invoice list" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + P", Description = "Show Payment view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + A", Description = "Agent Commission view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F7' from Qty Column", Description = "Generate or update sales rate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePurchaseReturnShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Supplier by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + A", Description = "Agent Commission view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePurchaseOrderShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Supplier by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePurchaseEstimationShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Supplier by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateMaterialReceiptShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Supplier by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateSalesInvoiceShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F4", Description = "Quick pay" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F", Description = "Find product from the invoice list" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Alt + D", Description = "Show Discount Voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Alt + P", Description = "Show Bill profit" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Alt + C", Description = "Copy invoice" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Alt + V", Description = "Paste Invoice" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + L", Description = "Set focus to redeem loyalty point" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + M", Description = "Set focus to Mobile number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + P", Description = "Show Payment view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + A", Description = "Agent Commission view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateSalesReturnShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F4", Description = "Balance Calculator" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Alt + D", Description = "Show Discount Voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + A", Description = "Agent Commission view" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateSalesOrderShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F10", Description = "Balance Calculator" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateSalesEstimationShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F10", Description = "Balance Calculator" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateDeliveryNoteShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateCounterSalesShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F10", Description = "Balance Calculator" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateFloorSalesShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Create new salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F10", Description = "Balance Calculator" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Select Party by search mobile number and contact person" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Apply Slab" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F5", Description = "Sales History" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Set print format" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Set Multirate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F12", Description = "show stock monitor" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + A", Description = "Create new agent" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F5' from Batch Column", Description = "Create new batch" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "'F12' from ItemNote coulmn", Description = "Multiline typing option for ItemNote" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePOSShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F1", Description = "Card Pay" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F2", Description = "Focus items" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Enable Return Mode" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F4", Description = "Change salesman" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Edit Rate of selected product" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Hold voucher " });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F7", Description = "Retrieve voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F8", Description = "Save voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "New voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F10", Description = "Focus Barcode" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F11", Description = "Cash Pay" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "Save and Print voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Pg Dn", Description = "Save without Print" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F1", Description = "Edit Qty of selected product" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Change Depot" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F3", Description = "Change Cash or Party" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F6", Description = "Select Sales Type" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F7", Description = "Select Table" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F10 from Product column", Description = "Edit or Verify the Serial Number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + C", Description = "Open Cash Drawer" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + D", Description = "Focus to Additional discount percentage" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + B", Description = "Focus to Additional discount amount" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + G", Description = "Focus to Special Discount amount" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + R", Description = "Focus to Additional Round off" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + E", Description = "Show rate edit window" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F", Description = "Find product from the invoice list" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + T", Description = "Show tax details" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + P", Description = "Show product details" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + M", Description = "Focus to Mobile number" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + L", Description = "Focus to redeem points" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Q", Description = "Toggle Free Qty" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + Alt + D", Description = "Show Discount Voucher" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Alt + L", Description = "Open Look up option" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Add button (+)", Description = "Add Qty" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Subtract button (-)", Description = "Less Qty" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePOSCardPayShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Choose Card Type" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "OK" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Esc", Description = "Cancel" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePOSCashPayShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "OK" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Esc", Description = "Cancel" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePOSPaymentShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Numpad 1", Description = "Cash Pay" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Numpad 2", Description = "Cheque" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Numpad 3", Description = "Credit Card" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Numpad 4", Description = "DD" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Numpad 5", Description = "Online Banking" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Numpad 6", Description = "E-Wallet" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F12", Description = "OK" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Esc", Description = "Cancel" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulatePOSDetailEditWindowShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Esc", Description = "Cancel" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F1", Description = "Focus to Qty" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Focus to Sales rate" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + I", Description = "Focus to Inclusive " });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + D", Description = "Focus to Special Discount Percentage" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + V", Description = "Focus to Special Discount Amount" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateServicePurchaseInvoiceShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new Supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateServicePurchaseOrderShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new Supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateServiceSalesInvoiceShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new Supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateServiceSalesOrderShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F6", Description = "Show Adjustment" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Ctrl + F2", Description = "Create new Supplier" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateOpeningStockShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateExcessShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });
            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateShortageShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateDamageShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateStockTransferShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "Shift + Enter from Grid", Description = "Insert new row" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateStockReceiveShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Show Miscellaneous" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateBundlingShortCut(string _search)
        {
            entShortcutlist = new List<ShortcutListClass>();
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F3", Description = "Fill last products in bundle" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F5", Description = "Show Analysis" });
            entShortcutlist.Add(new ShortcutListClass { Shortcut = "F9", Description = "Set focus to grid" });

            if (_search != "")
            {
                entShortcutlist = entShortcutlist.Where(x => x.Description.ToUpper().Contains(_search.ToUpper())).ToList();
            }
            dgShortcut.AutoGenerateColumns = false;
            dgShortcut.DataSource = entShortcutlist;
        }
        private void PopulateAllShortCut()
        {
            if (cmbSearchCategory.SelectedValue.ToString() == "CM")
            {
                PopulateCommonShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "CR")
            {
                PopulateCashReceiptShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "CP")
            {
                PopulateCashPaymentShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "BR")
            {
                PopulateBankReceiptShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "BP")
            {
                PopulateBankPaymentShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "BRE")
            {
                PopulateBankReconciliationShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "JE")
            {
                PopulateJournalEntryShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "OB")
            {
                PopulateOpeningBalanceShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "CN")
            {
                PopulateCreditNoteShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "DN")
            {
                PopulateDebitNoteShortcut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "PI")
            {
                PopulatePurchaseInvoiceShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "PR")
            {
                PopulatePurchaseReturnShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "PO")
            {
                PopulatePurchaseOrderShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "PE")
            {
                PopulatePurchaseEstimationShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "MR")
            {
                PopulateMaterialReceiptShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SI")
            {
                PopulateSalesInvoiceShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SR")
            {
                PopulateSalesReturnShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SO")
            {
                PopulateSalesOrderShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SE")
            {
                PopulateSalesEstimationShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "DN")
            {
                PopulateDeliveryNoteShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "CS")
            {
                PopulateCounterSalesShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "FS")
            {
                PopulateFloorSalesShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "POS")
            {
                PopulatePOSShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "POS-CRD")
            {
                PopulatePOSCardPayShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "POS-CAP")
            {
                PopulatePOSCashPayShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "POS-PAY")
            {
                PopulatePOSPaymentShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "POS-E")
            {
                PopulatePOSDetailEditWindowShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SVPI")
            {
                PopulateServicePurchaseInvoiceShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SVPO")
            {
                PopulateServicePurchaseOrderShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SVSI")
            {
                PopulateServiceSalesInvoiceShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SVSO")
            {
                PopulateServiceSalesOrderShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "OS")
            {
                PopulateOpeningStockShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "EX")
            {
                PopulateExcessShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "SH")
            {
                PopulateShortageShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "DG")
            {
                PopulateDamageShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "STTR")
            {
                PopulateStockTransferShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "STRE")
            {
                PopulateStockReceiveShortCut(txtSearch.Text);
            }
            else if (cmbSearchCategory.SelectedValue.ToString() == "BU")
            {
                PopulateBundlingShortCut(txtSearch.Text);
            }
        }
        #endregion

        #region Form Events
        private void ShortcutListView_Load(object sender, EventArgs e)
        {
            PopulateSearchCategory();
            PopulateCommonShortCut(txtSearch.Text);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose1_MouseEnter(object sender, EventArgs e)
        {
            btnClose1.ForeColor = Color.White;
        }
        private void btnClose1_MouseLeave(object sender, EventArgs e)
        {
            btnClose1.ForeColor = Color.DarkGray;
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                PopulateAllShortCut();
                e.Handled = true;
            }
        }
        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            PopulateAllShortCut();
        }
        private void cmbSearchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateAllShortCut();
        }
        private void ShortcutListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.W)
            {
                this.Close();
            }
        }
        #endregion
    }
}
