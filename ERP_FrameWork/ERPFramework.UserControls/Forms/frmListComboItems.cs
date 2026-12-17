using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace atACCFramework.UserControls
{
    public partial class frmListComboItems : FormBase
    {
        #region Private Variables
        string m_DisplayMember;
        string m_ValueMember;
        IEnumerable<Object> m_Source;
        #endregion

        #region Public Properties
        public Object SelectedItem {get;set;}
        public string SelectedText { get; set; }
        #endregion

        #region Private Methods
        private void SelectItem()
        {
            try
            {
                if(m_DisplayMember == m_ValueMember)
                {
                    if(dgvList.Rows.Count == 0 && txtSearch.Text.Trim() != "")
                    {
                        SelectedText = txtSearch.Text.Trim();
                        this.DialogResult = DialogResult.OK;
                        return;
                    }
                }
                if (dgvList.CurrentRow == null) { return; }
                if (dgvList.CurrentRow.DataBoundItem != null)
                {
                    SelectedItem = (Object)dgvList.CurrentRow.DataBoundItem;
                }
                else
                {
                    return;
                }
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Constructors
        public frmListComboItems()
        {
            InitializeComponent();
            
        }
        public frmListComboItems(IEnumerable<Object> objSource,string sDisplayMember,string sValueMember, string text="")
        {
            InitializeComponent();
            m_Source = objSource;
            m_DisplayMember = sDisplayMember;
            m_ValueMember = sValueMember;
            
            col_Name.DataPropertyName = sDisplayMember;
            dgvList.AutoGenerateColumns = false;
            bindList.DataSource = objSource;
            dgvList.DataSource = bindList;
            txtSearch.Text = text;            
        }
        #endregion

        #region Form Events
        private void dgvList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectItem();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            SelectItem();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                bindList.DataSource = m_Source.Where(
                    x => x.GetType().GetProperty(m_DisplayMember).GetValue(x, null).ToString().ToUpper().Contains(txtSearch.Text.ToUpper())
                    
                    ).ToList();
            }
            catch (Exception)
            {
                
                
            }
        }
        private void frmListComboItems_Load(object sender, EventArgs e)
        {
            txtSearch.Focus();
            dgvList.BackgroundColor = Color.White;
        }
        private void frmListComboItems_Shown(object sender, EventArgs e)
        {
            txtSearch.SelectionStart = txtSearch.Text.Length;
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            int CurrentRow;
            switch (e.KeyCode)
            {
                case Keys.Return:
                    SelectItem();
                    e.Handled = true;
                    break;
                case Keys.Down:
                   CurrentRow = dgvList.CurrentCell.RowIndex;
                     CurrentRow++;
                     if (CurrentRow < dgvList.Rows.Count)
                    {
                        dgvList.CurrentCell = dgvList.Rows[CurrentRow].Cells[0];
                    }
                    else
                    {
                        dgvList.CurrentCell = dgvList.Rows[0].Cells[0];
                    }
                    SendKeys.Send("{End}");
                    break;
                case Keys.Up:
                    CurrentRow = dgvList.CurrentCell.RowIndex;
                    CurrentRow--;
                    if (CurrentRow >= 0)
                    {
                        dgvList.CurrentCell = dgvList.Rows[CurrentRow].Cells[0];
                    }
                    SendKeys.Send("{End}");
                    break;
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

        private void btnClose_MouseMove(object sender, MouseEventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion

        
    }
}
