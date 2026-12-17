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
    public partial class UserAccountGroupMappView : FormBase
    {
        #region Private Variables
        DataGridViewComboBoxEditingControl cb;
        public List<LoginUserAccountGroupMapp> entUserAccountGroup { get; set; }
        List<AccountGroup> entAccountGroups;
        #endregion

        #region Constructor
        public UserAccountGroupMappView(string userName, List<LoginUserAccountGroupMapp> _entUserAccountGroup)
        {
            InitializeComponent();
            lblUserName.Text = userName;
            atACCContextEntities db = atContext.CreateContext();
            entUserAccountGroup = _entUserAccountGroup;
            entAccountGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
            colAccountGroup.DisplayMember = "GroupName";
            colAccountGroup.ValueMember = "id";
            colAccountGroup.DataSource = entAccountGroups;
            colAccountGroup.AutoComplete = true;
            BindGrid();
        }
        #endregion

        #region Populate Events
        private void BindGrid()
        {
            dgUser.AutoGenerateColumns = false;
            dgUser.DataSource = null;
            bindData.DataSource = null;
            bindData.DataSource = entUserAccountGroup;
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

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            entUserAccountGroup.Clear();
            entUserAccountGroup.Add(new LoginUserAccountGroupMapp { FK_AccountGroupID = (int)ENAccountGroups.ProfitandLossAccount });
            entUserAccountGroup.Add(new LoginUserAccountGroupMapp { FK_AccountGroupID = (int)ENAccountGroups.BalanceSheet });
            BindGrid();
        }

        private void btnUnselectAll_Click(object sender, EventArgs e)
        {
            entUserAccountGroup.Clear();
            BindGrid();
        }
    }
}
