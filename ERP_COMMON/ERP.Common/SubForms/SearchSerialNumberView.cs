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
//using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using atACC.Common.Classes;
using System.Data.SqlClient;
using System.IO;
using atACC.CommonMessages;
namespace atACC.Common.SubForms
{
    public partial class SearchSerialNumberView : FormBase
    {
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        List<SerialNumberSearchClass> entCurrent;
        public SearchSerialNumberView(string Currentstring)
        {
            InitializeComponent();
            txtItem.Text = Currentstring;
            hdrProductID.Width = 0;
            if(!GlobalFunctions.blnAlternateSerialNumber)
            {
                hdrSerialNumber2.Width = 0;
            }
            SelectEnd();
        }
        #region public Properties
        public int selectedProductID;
        public string selectedProductName;
        public string selectedSerialNumber1;
        public string selectedSerialNumber2;
        string sFormatString = "";
        #endregion
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length;

        }
        private void SearchListView()
        {
            dtSearchResult = new DataTable();
            sqlHelper = new SqlHelper();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text.Replace("'", "")));
            sqlHelper.SPName = "spSearchSerialNumber";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new SerialNumberSearchClass
                {
                    ProductID=x["ProductID"].ToString().ToInt32(),
                    SerialNo1=x["SerialNo1"].ToString(),
                    SerialNo2 = x["SerialNo2"].ToString(),
                    ProductName= x["ProductName"].ToString()

                }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (SerialNumberSearchClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(SerialNumberSearchClass prd)
        {
            string[] sColumns = new string[] { "SerialNo1", "SerialNo2", "ProductID", "ProductName" };
            return prd.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(prd, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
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
                    selectedSerialNumber1 = lstItemSearch.SelectedItems[0].Text;
                    selectedSerialNumber2 = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                    selectedProductID = lstItemSearch.SelectedItems[0].SubItems[2].Text.ToInt32();
                    selectedProductName = lstItemSearch.SelectedItems[0].SubItems[3].Text;

                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }

        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedSerialNumber1 = lstItemSearch.SelectedItems[0].Text;
            selectedSerialNumber2 = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            selectedProductID = lstItemSearch.SelectedItems[0].SubItems[2].Text.ToInt32();
            selectedProductName = lstItemSearch.SelectedItems[0].SubItems[3].Text;
            this.DialogResult = DialogResult.OK;
        }

        private void SearchSerialNumberView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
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
    }
}
