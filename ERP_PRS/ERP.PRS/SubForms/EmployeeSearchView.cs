using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
using atACC.Payroll.Classes;
namespace atACC.Payroll.SubForms
{
    public partial class EmployeeSearchView : FormBase
    {
        #region Private Variables
        List<EmployeeSearchClass> entCurrent;
        atACCContextEntities db;
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        int entstatus;
        int entrelieved;
        DateTime entvoucherdate;
        int entemployeetype;
        int entSalaryType;
        #endregion

        #region Public Properties
        public int SelectedEmployeeID { get; set; }
        public string SelectedEmployeeCode { get; set; }
        public string SelectedEmployeeName { get; set; }
        public string SelectedMobileNumber { get; set; }
        #endregion

        #region Constructor
        public EmployeeSearchView(string CurrentEmployee, int status, int relieved, DateTime voucherdate, int employeetype, int SalaryType)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            hdrCode.Width = 80;
            hdrName.Width = 250;
            hdrMobileNumber.Width = 110;
            hdrEmployeeType.Width = 110;
            hdrUserRole.Width = 130;
            hdrBranch.Width = 110;
            entstatus = status;
            entrelieved = relieved;
            entvoucherdate = voucherdate.ToEnd();
            entemployeetype = employeetype;
            entSalaryType = SalaryType;
            txtItem.Text = CurrentEmployee;
        }
        //public EmployeeSearchView(string CurrentEmployee)
        //{
        //    InitializeComponent();
        //    db = atContext.CreateContext();
        //    hdrCode.Width = 80;
        //    hdrName.Width = 250;
        //    hdrMobileNumber.Width = 110;
        //    hdrEmployeeType.Width = 110;
        //    hdrUserRole.Width = 130;
        //    hdrBranch.Width = 110;
        //    txtItem.Text = CurrentEmployee;
        //}
        #endregion

        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length;

        }
        private void SearchListView()
        {
            dtSearchResult = new DataTable();
            sqlHelper = new SqlHelper();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text));
            sqlHelper.SqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlHelper.SqlParameters.Add(new SqlParameter("Status", entstatus));
            sqlHelper.SqlParameters.Add(new SqlParameter("RelievedOrNot", entrelieved));
            sqlHelper.SqlParameters.Add(new SqlParameter("RelieveDate", entvoucherdate));
            sqlHelper.SqlParameters.Add(new SqlParameter("EmployeeType", entemployeetype));
            sqlHelper.SqlParameters.Add(new SqlParameter("SalaryType", entSalaryType));
            sqlHelper.SPName = "Sp_SearchEmployee";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new EmployeeSearchClass
                {
                    Id = x["id"].ToString().ToInt32(),
                    Code = x["Code"].ToString(),
                    Name = x["Name"].ToString(),
                    MobileNumber = x["MobileNumber"].ToString(),
                    EmployeeType = x["EmployeeType"].ToString(),
                    UserRole = x["UserRole"].ToString(),
                    Branch = x["Branch"].ToString(), 
                }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (EmployeeSearchClass emp in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(emp));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(EmployeeSearchClass emp)
        {
            string[] sColumns = new string[] { "Id", "Code", "Name", "MobileNumber", "EmployeeType", "UserRole", "Branch" };
            return emp.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(emp, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
        #endregion

        #region Form Events
        private void EmployeeSearchView_Activated(object sender, EventArgs e)
        {
            SelectEnd();
        }
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0) { return; }
            if (lstItemSearch.SelectedItems.Count <= 0) { return; }
            switch (e.KeyCode)
            {
                case Keys.Down:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index < lstItemSearch.Items.Count - 1)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index + 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    break;
                case Keys.Up:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index > 0)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index - 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    break;
                case Keys.Return:
                    SelectedEmployeeID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    SelectedEmployeeCode = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                    SelectedEmployeeName = lstItemSearch.SelectedItems[0].SubItems[2].Text;
                    SelectedMobileNumber = lstItemSearch.SelectedItems[0].SubItems[3].Text;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectedEmployeeID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            SelectedEmployeeCode = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            SelectedEmployeeName = lstItemSearch.SelectedItems[0].SubItems[2].Text;
            SelectedMobileNumber = lstItemSearch.SelectedItems[0].SubItems[3].Text;
            this.DialogResult = DialogResult.OK;
        }
        private void EmployeeSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void EmployeeSearchView_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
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
        private void lstItemSearch_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item.Selected)
            {
                int ListViewPosition = lstItemSearch.Location.Y;
                int itemposition = e.Item.Position.Y;
                btnSelectedItem.Location = new Point(btnSelectedItem.Location.X, itemposition + ListViewPosition);
            }
            else if (!e.Item.Selected)
            {
                
            }
        }
        #endregion  
    }
}
