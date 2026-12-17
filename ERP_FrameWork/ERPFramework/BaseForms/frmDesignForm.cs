using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;
using System.Reflection;
using atACCORM;
using System.Data.Entity;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.Common;
namespace atACCFramework.BaseClasses
{
    public partial class frmDesignForm : FormBase
    {
        #region PrivateVariables
        private atACCContextEntities db;
        List<ControlProperti> entcontrolProperties;
        List<String> controlNames;
        private SearchFormBase2 parentForm;
        public List<ControlProperti> ControlProperties { get { return entcontrolProperties; } }
        #endregion

        #region Constructor
        public frmDesignForm(SearchFormBase2 _parentForm, List<ControlProperti> _controlProperties)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            parentForm = _parentForm;
            controlNames = new List<string>();
            entcontrolProperties = _controlProperties;
        }
        #endregion

        private void BindGrid()
        {
            dgProperties.AutoGenerateColumns = false;
            bindProperty.DataSource = entcontrolProperties.Where(x=>x.ControlName==cbControlName.Text).ToList().OrderBy(x=>x.PropertyName).ToList();
            dgProperties.DataSource = bindProperty;
        }
        private void frmDesignForm_Load(object sender, EventArgs e)
        {
            fnPopulateControls();
            cbControlName.DataSource = controlNames;
        }
        private void fnPopulateControls()
        {
            foreach (Control ctrl in parentForm.Controls)
            {
                if (ctrl is TextBoxExt || ctrl is ComboBoxExt || ctrl is TextAreaExt || ctrl is atRadioButton || ctrl is atCheckBox || ctrl is atDateTimePicker || ctrl is atButton || ctrl is atLabel || ctrl is atListBox)
                {
                    controlNames.Add(ctrl.Name);
                }
                else if (ctrl is atPanel || ctrl is atGroupBox || ctrl is atTabControl)
                {
                    fnPopulateChildControls(ctrl);
                }
            }
        }
        private void fnPopulateChildControls(Control parentControl)
        {
            foreach (Control ctrl in parentControl.Controls)
            {
                if (ctrl is TextBoxExt || ctrl is ComboBoxExt || ctrl is TextAreaExt || ctrl is atRadioButton || ctrl is atCheckBox || ctrl is atDateTimePicker || ctrl is atButton || ctrl is atLabel || ctrl is atListBox)
                {
                    controlNames.Add(ctrl.Name);
                }
                else if (ctrl is atPanel || ctrl is atGroupBox || ctrl is atTabControl)
                {
                    fnPopulateChildControls(ctrl);
                }
            }
        }
        private void fnPopulateProperties()
        {
            if (cbControlName.Text == "") { return; }
            object atype = getControl(cbControlName.Text);
            if (atype == null) return;
            Type t = atype.GetType();
            PropertyInfo[] props = t.GetProperties();
            foreach (PropertyInfo prp in props)
            {
                if (isValidProperti(prp.Name))
                {
                    if (entcontrolProperties.Where(x => x.ControlName == cbControlName.Text && x.PropertyName==prp.Name).ToList().Count <= 0)
                    {
                        object value = prp.GetValue(atype, new object[] { });
                        ControlProperti properti = new ControlProperti();
                        properti.FK_ContextID = parentForm.iContextID;
                        properti.ControlName = cbControlName.Text;
                        properti.PropertyName = prp.Name;
                        properti.Value = value.ToString2();
                        entcontrolProperties.Add(properti);
                    }
                }
            }
        }
        private bool isValidProperti(string propertiName)
        {
            switch (propertiName)
            {
                case "Enabled":
                    return true;
                case "Height":
                    return true;
                case "Left":
                    return true;
                case "MaxLength":
                    return true;
                case "ReadOnly":
                    return true;
                case "Reight":
                    return true;
                case "TabStop":
                    return true;
                case "Text":
                    return true;
                case "Top":
                    return true;
                case "Visible":
                    return true;
                case "Width":
                    return true;
            }
            return false;
        }
        private Control getControl(string controlname)
        {

            Control ctrl = parentForm.Controls[controlname];
           if (ctrl is TextBoxExt || ctrl is ComboBoxExt || ctrl is TextAreaExt || ctrl is atRadioButton || ctrl is atCheckBox || ctrl is atDateTimePicker || ctrl is atButton || ctrl is atLabel || ctrl is atListBox)
           {
               return ctrl;
           }
           else 
           {
               foreach (Control childctrl in parentForm.Controls)
               {
                   ctrl = getChildControl(childctrl, controlname);
                   if (ctrl != null)
                   {
                       return ctrl;
                   }
               }
           }
           return ctrl;
        }
        private Control getChildControl(Control parentControl,string controlname)
        {
            Control ctrl = parentControl.Controls[controlname];
            if (ctrl is TextBoxExt || ctrl is ComboBoxExt || ctrl is TextAreaExt || ctrl is atRadioButton || ctrl is atCheckBox || ctrl is atDateTimePicker || ctrl is atButton || ctrl is atLabel || ctrl is atListBox)
            {
                return ctrl;
            }
            else
            {
                foreach (Control childctrl in parentControl.Controls)
                {
                    ctrl = getChildControl(childctrl, controlname);
                }
            }
            return ctrl;
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            int iContextID = parentForm.iContextID;
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToResettheDesign, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            foreach (ControlProperti prop in db.ControlPropertis.Where(x=>x.FK_ContextID==iContextID).ToList())
            {
                if (db.ControlPropertis.Where(x =>x.FK_ContextID==iContextID && x.ControlName==prop.ControlName && x.PropertyName==prop.PropertyName).ToList().Count > 0)
                {
                    db.ControlPropertis.DeleteObject(prop);
                }
            }
            db.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgDefaultDesignApplied);
            entcontrolProperties = db.ControlPropertis.ToList().Where(x => x.FK_ContextID == iContextID).ToList();
            fnPopulateProperties();
            BindGrid();
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void dgProperties_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            ControlProperti prop =(ControlProperti)dgProperties.CurrentRow.DataBoundItem;
            if (prop != null)
            {
                prop.EditStatus = true;
            }
        }
		private void cbControlName_SelectedIndexChanged(object sender, EventArgs e)
		{
			fnPopulateProperties();
			BindGrid();
		}
        private void frmDesignForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Silver, 2),
                           this.DisplayRectangle);   
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDesignForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.W)
            {
                btnClose_Click(null, null);
            }
        }
    }
}
