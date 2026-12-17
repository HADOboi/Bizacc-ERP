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
using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    
    public partial class UserTypeSelectionPOSView : FormBase
    {
        int iProductID;
        int index = 0;
        atACCContextEntities db;
        List<UserType1> entUserType;
        List<UserType1> entSearchUserType;
        ENMVMTTransactionType _transtype;
        public string SelectedTypeName { get; set; }
		Form _parent;
        public UserTypeSelectionPOSView(List<UserType1> _entUserType,int _iProductID,string sProductName,ENMVMTTransactionType transtype, Form parent = null)
        {
            InitializeComponent();
            dgType.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            db = atContext.CreateContext();
            _transtype = transtype;
            entUserType = _entUserType;
            iProductID = _iProductID;
            lblPCodeName.Text = sProductName;
            SelectedTypeName = "";
            SearchListView();
            lblHeading.Text = "Select " + GlobalFunctions.UserType1Caption;

            _parent = parent;
        }
        private void SearchListView()
        {
            if (txtItem.Text != "")
            {
                entSearchUserType = entUserType.Where(x => x.Name.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entSearchUserType = entUserType;
            }
            BindListView();
        }
        private void BindListView()
        {
            dgType.AutoGenerateColumns = false;
            dgType.DataSource = null;
            bindType.DataSource = null;
            bindType.DataSource = entSearchUserType;
            dgType.DataSource = bindType;
        }

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
			SearchListView();
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                e.SuppressKeyPress = true;
                bindType.MovePrevious();
            }
            else if (e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                bindType.MoveNext();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ActiveControl = dgType;
                SelectData();

            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }
        private void BatchSelectionView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
              
                if (dgType.SelectedRows.Count <= 0) { return; }
                switch (e.KeyCode)
                {
                    case Keys.Down:
                        e.Handled = true;
                        index = dgType.SelectedRows[0].Index;
                        if (index < dgType.Rows.Count - 1)
                        {
                            this.dgType.Rows[index].Selected = false;
                            index = index + 1;
                            this.dgType.Rows[index].Selected = true;
                        }
                        break;
                    case Keys.Up:
                        e.Handled = true;
                        index = dgType.SelectedRows[0].Index;
                        if (index > 0)
                        {
                            this.dgType.Rows[index].Selected = false;
                            index = index - 1;
                            this.dgType.Rows[index].Selected = true;
                        }
                        break;
                    case Keys.Return:
                        SelectDataByEnter();
                        e.Handled = true;
                        break;
                    case Keys.Escape:
                        this.DialogResult = DialogResult.Cancel;
                        break;
                }

            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message);
            }
        }

        private void txtItem_KeyPress(object sender, KeyPressEventArgs e)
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

		private void BatchSelectionView_Shown(object sender, EventArgs e)
		{
			if(_parent != null)
			{
				_parent.Hide();
			}
		}

		private void BatchSelectionView_FormClosed(object sender, FormClosedEventArgs e)
		{
			if(this.DialogResult != System.Windows.Forms.DialogResult.OK && _parent != null)
			{
				_parent.Show();
			}
		}

        private void dgBatch_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectData();
        }

        private void SelectData()
        {
            try
            {
                if (dgType.CurrentRow.DataBoundItem != null)
                {
                    UserType1 al = (UserType1)dgType.CurrentRow.DataBoundItem;
                    SelectedTypeName = al.Name;
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception) { }
        }
        private void SelectDataByEnter()
        {
            try
            {
                if (dgType.CurrentRow.DataBoundItem != null)
                {
                    UserType1 al = (UserType1)dgType.Rows[index].DataBoundItem;
                    SelectedTypeName = al.Name;
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception) { }
        }
        private void dgBatch_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void dgBatch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SelectData();
        }


    }
}
