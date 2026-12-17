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
using atACC.Common.SubForms;

namespace atACC.ADM.Masters.SubForms
{
    public partial class UserProductGroupMappView : FormBase
    {
        #region Private Variables
        DataGridViewComboBoxEditingControl cb;
        public List<LoginUserProductGroupMapp> entUserProductGroup { get; set; }
        List<ProductGroup> entProductGroups;
        #endregion

        #region Constructor
        public UserProductGroupMappView(string userName, List<LoginUserProductGroupMapp> _entUserProductGroup)
        {
            InitializeComponent();
            lblUserName.Text = userName;
            atACCContextEntities db = atContext.CreateContext();
            entUserProductGroup = _entUserProductGroup;
            entProductGroups = db.ProductGroups.OrderBy(x => x.Name).ToList();
            colProductGroup.DisplayMember = "Name";
            colProductGroup.ValueMember = "id";
            colProductGroup.DataSource = entProductGroups;
            colProductGroup.AutoComplete = true;
            BindGrid();
        }
        #endregion

        #region Populate Events
        private void BindGrid()
        {
            dgUser.AutoGenerateColumns = false;
            dgUser.DataSource = null;
            bindData.DataSource = null;
            bindData.DataSource = entUserProductGroup;
            dgUser.DataSource = bindData;
        }
        #endregion

        #region Form Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void dgUser_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                cb = (DataGridViewComboBoxEditingControl)e.Control;
                if (cb != null)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDown;
                    cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                    cb.SelectedIndex = -1;
                    cb.Focus();
                }
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion
    }
}
