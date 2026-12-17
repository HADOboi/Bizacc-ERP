using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACCFramework.BaseClasses
{
    
    public partial class FormBase1 : FormBase
    {
        #region public Events
        public event SaveClickEventHandler atSaveClick;
        public event InitialiseEventHandler atInitialise;
        public event AfterInitialiseEventHandler atAfterInitialise;
        public event NewClickEventHandler atNewClick;
        public event EditClickEventHandler atEditClick;
        public event DeleteClickEventHandler atDelete;
        public event AfterSaveClickEventHandler atAfterSave;
        public event AfterDeleteEventHandler atAfterDelete;
        public event ValidateEventHandler atValidate;
        public event ClosingEventHandler atClosing;
        public event BeforeClosingEventHandler atBeforeClosing;
        public event NotClosedEventHandler atNotClosed;
        #endregion
        #region DummyEvents
        private bool FormBase2_atSaveClick(object source, SaveClickEventArgs e) { return true; }
        private void FormBase2_Initialise() { }
        private void FormBase2_AfterInitialise() { }
        private void FormBase2_atNewClick(object source) { }
        private bool FormBase2_atEditClick(object source, EditClickEventArgs e) { return true; }
        private bool FormBase2_atDelete(object source, DeleteClickEventArgs e) { return true; }
        private bool FormBase2_atAfterSave(object source) { return true; }
        private void FormBase2_atAfterDelete(object source) { }
        private bool FormBase2_atValidate(object source) { return true; }
        private void FormBase2_atClosing(object source) { }
        private void FormBase2_atBeforeClosing(object source) { }
        private void FormBase2_atNotClosed(object source) { }
        #endregion
        #region Public Properties
        public bool NewRecord { get; set; }

#endregion
        #region "Constructor"
        public FormBase1()
        {
            InitializeComponent();
            atSaveClick += new SaveClickEventHandler(FormBase2_atSaveClick);
            atInitialise += new InitialiseEventHandler(FormBase2_Initialise);
            atAfterInitialise += new AfterInitialiseEventHandler(FormBase2_AfterInitialise);
            atNewClick += new NewClickEventHandler(FormBase2_atNewClick);
            atEditClick += new EditClickEventHandler(FormBase2_atEditClick);
            atDelete += new DeleteClickEventHandler(FormBase2_atDelete);
            atAfterSave += new AfterSaveClickEventHandler(FormBase2_atAfterSave);
            atAfterDelete += new AfterDeleteEventHandler(FormBase2_atAfterDelete);
            atValidate += new ValidateEventHandler(FormBase2_atValidate);
            atClosing += new ClosingEventHandler(FormBase2_atClosing);
            atBeforeClosing += new BeforeClosingEventHandler(FormBase2_atBeforeClosing);
            atNotClosed += new NotClosedEventHandler(FormBase2_atNotClosed);
            DoubleBuffered = true;
        }
#endregion
        #region "Public Methods"
        private void fnEnableCRUD()
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            this.Controls.EnableControls();
        }
        private void fnDisableCRUD()
        {
            btnSave.Enabled = false;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
            this.Controls.DisableControls();
        }
#endregion
        #region "Private Events"
        private void FormBase_Load(object sender, EventArgs e)
        {
            atInitialise();
            NewRecord = true;
            fnEnableCRUD();
            this.Controls.ClearControls();
            atAfterInitialise();
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            fnEnableCRUD();
            this.Controls.ClearControls();
            NewRecord = true;
            atNewClick(this);
            errProvider.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (atValidate(this) == false) { return; }
            if (atSaveClick(this,new SaveClickEventArgs(e)) == true)
            {
                fnEnableCRUD();
                this.Controls.ClearControls();
                if (NewRecord == true)
                {
                    MessageBox.Show("Record saved successfully!");
                }
                else
                {
                    MessageBox.Show("Record updated successfully!");
                }
                NewRecord = true;
                atAfterSave(this);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            fnEnableCRUD();
            NewRecord = false;
            atEditClick(sender,new EditClickEventArgs(e));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete?", "Tracker", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            atDelete(sender,new DeleteClickEventArgs(e));
            fnEnableCRUD();
            NewRecord = true;
            this.Controls.ClearControls();
            atAfterDelete(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            atBeforeClosing(this);
            this.Close();
        }
#endregion
        #region Public Methods
        public void onPopulate()
        {
            fnDisableCRUD();
            NewRecord = false;
        }
        #endregion

        private void FormBase1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close?", "Closing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                atClosing(this);
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
                atNotClosed(this);
            }
        }
        

      
    }
}
