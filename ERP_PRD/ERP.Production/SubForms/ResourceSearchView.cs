using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ProductionORM;
using atACC.CommonExtensions;
using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
using atACC.Production;
using atACC.Production.Classes;

namespace atACC.Production.SubForms
{
    public partial class ResourceSearchView : FormBase
    {
        #region Private Variables
        List<ResouceSearchClass> entCurrent;
        atACCContextEntities2 db;
        DataTable dtSearchResult;
        SqlHelper2 sqlHelper;
        string NumberFormat;
        string QtyFormat;
        #endregion
        #region public Properties
        public int selectedResouceID;
        public int SelectedProductRateID;
		public string selectedResourceName;
		public string selectedResourceCode;
        public decimal selectedResourceRate;
        string sFormatString = "";
        #endregion
        #region private Methods
        private void SaveSettings()
        {
            Properties.Settings.Default.SRCH_CODE = hdrCode.Width;
            Properties.Settings.Default.SRCH_NAME = hdrName.Width;
            if (hdrRate.Width != 0)
            {
                Properties.Settings.Default.SRCH_RATE = hdrRate.Width == 0 ? 2 : hdrRate.Width;
            }
            if (hdrUnit.Width != 0)
            {
                Properties.Settings.Default.SRCH_UNIT = hdrUnit.Width;
            }
                      
            Properties.Settings.Default.Save();
        }
        #endregion
        #region Constructor
        public ResourceSearchView(string CurrentResource)
        {
            InitializeComponent();
            
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            QtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
            
            db = atContext2.CreateContext();
            
            if (CurrentResource != "\b")
            {
                txtItem.Text = CurrentResource;
            }
            sFormatString=  GlobalFunctions.getFormatString(GlobalFunctions.CompanyNoofDecimals);
            SelectEnd();

            hdrRate.Width = Properties.Settings.Default.SRCH_RATE;
            hdrCode.Width = Properties.Settings.Default.SRCH_CODE;
            hdrName.Width = Properties.Settings.Default.SRCH_NAME;
            hdrUnit.Width = GlobalFunctions.blnUnit ? Properties.Settings.Default.SRCH_UNIT : 0;
            if (CurrentResource == "")
            {
                SearchListView();
            }
        }
        #endregion
        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length ;
            
            
        }
        private void SearchListView()
        {
            //dtSearchResult = new DataTable();

            var dtl = (from res in db.ProductionResources                       
                          where ((res.Code.Contains(txtItem.Text.Replace("'", "")) ||
                          res.Name.Contains(txtItem.Text.Replace("'", "")))
                          && res.Status == true)
                       select new { res}).ToList();            
            entCurrent = dtl.Select(x=> new ResouceSearchClass()
            { 
              id = x.res.id,
              Name = x.res.Name,
              Code = x.res.Code,
              Unit = x.res.Unit,
              Rate = x.res.Rate.ToDecimal().ToString(NumberFormat)
            }).ToList();
            BindListView();
        }      
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (ResouceSearchClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if(lstItemSearch.Items.Count>0)
            lstItemSearch.Items[0].Selected = true;

        }
        
        
        private string[] ToStringArray(ResouceSearchClass prd)
        {
            string[] sColumns = new string[] { "id", "Code", "Name", "Unit", "Rate", "Account"};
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
        
        
        #endregion
        #region private events
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();            
        }
        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0) 
            {
                if (e.KeyCode == Keys.Return)
                {
                    selectedResouceID = 0;
                    selectedResourceCode = "";
                    selectedResourceName = txtItem.Text;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                }
                return; 
            }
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
                   selectedResouceID = lstItemSearch.SelectedItems[0].Text.ToInt32();
				   selectedResourceCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
				   selectedResourceName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                   selectedResourceRate= lstItemSearch.SelectedItems[0].SubItems[3].Text.ToDecimal();
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;            
                    break;
            }
        }
        
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedResouceID = lstItemSearch.SelectedItems[0].Text.ToInt32();
			selectedResourceCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
			selectedResourceName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            selectedResourceRate = lstItemSearch.SelectedItems[0].SubItems[3].Text.ToDecimal();
            this.DialogResult = DialogResult.OK;
        }
        private void ResourceSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        #endregion

        private void txtItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
            }
        }

        private void lstItemSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                txtItem_KeyDown(sender, e);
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

        private void lstItemSearch_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void lstItemSearch_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item.Selected)
            {
                //lstItemSearch.BackColor = Color.DarkGray;
                //lstItemSearch.ForeColor = Color.White;
                int ListViewPosition = lstItemSearch.Location.Y;
                int itemposition = e.Item.Position.Y;
                btnSelectedItem.Location = new Point(btnSelectedItem.Location.X, itemposition + ListViewPosition);
            }
            else if (!e.Item.Selected)
            {
                //lstItemSearch.BackColor = Color.White;
                //lstItemSearch.ForeColor = Color.Black;
            }
        }

        private void ResourceSearchView_FormClosing(object sender, FormClosingEventArgs e)
        {

            SaveSettings();

        }

        private void ResourceSearchView_Load(object sender, EventArgs e)
        {

        }
    }
}
