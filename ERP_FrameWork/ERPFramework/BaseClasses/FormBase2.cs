using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.Common;
using System.Reflection;
namespace atACCFramework.BaseClasses
{
    public partial class FormBase2 : FormBase
    {

        public Panel panel1;
        public Button btnNew;
        public Button btnClose;
        public Button btnDelete;
        public Button btnEdit;
        public ErrorProvider errProvider;
        private IContainer components;
        public Button btnPrint;
        public Button btnSave;
        #region public events
        public event SaveClickEventHandler atSaveClick;
        public event BeforeInitialiseEventHandler atBeforeInitialise;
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
        public event OnPrintEventHandler atPrint;
        #endregion
        #region Public Properties
        public bool NewRecord { get; set; }
        #endregion
        #region "Constructor"
        public FormBase2()
        {
            System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            DoubleBuffered = true;
            InitializeComponent();
            atSaveClick+=new SaveClickEventHandler(FormBase2_atSaveClick);
            atBeforeInitialise += new BeforeInitialiseEventHandler(FormBase2_BeforeInitialise);
            atInitialise += new InitialiseEventHandler(FormBase2_Initialise);
            atAfterInitialise+=new AfterInitialiseEventHandler(FormBase2_AfterInitialise);
            atNewClick+=new NewClickEventHandler(FormBase2_atNewClick);
            atEditClick+=new EditClickEventHandler(FormBase2_atEditClick);
            atDelete+=new DeleteClickEventHandler(FormBase2_atDelete);
            atAfterSave+=new AfterSaveClickEventHandler(FormBase2_atAfterSave);
            atAfterDelete+=new AfterDeleteEventHandler(FormBase2_atAfterDelete);
            atValidate+=new ValidateEventHandler(FormBase2_atValidate);
            atClosing+=new ClosingEventHandler(FormBase2_atClosing);
            atBeforeClosing+=new BeforeClosingEventHandler(FormBase2_atBeforeClosing);
            atNotClosed+=new NotClosedEventHandler(FormBase2_atNotClosed);
            atPrint+=new OnPrintEventHandler(FormBase2_atPrint);
        }
        #endregion
        #region DummyEvents
        private bool FormBase2_atSaveClick(object source, SaveClickEventArgs e) { return true; }
        private void FormBase2_BeforeInitialise() { }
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
        private bool FormBase2_atPrint(object source) { return true; }
        #endregion
        #region "Public Methods"
        public void SaveClick()
        {
            EventArgs e = new EventArgs();
            errProvider.Clear();
            if (atValidate(this) == false) { return; }
            if (atSaveClick(this, new SaveClickEventArgs(e)) == true)
            {
                if (NewRecord == true)
                {
                    MessageBox.Show("Record saved successfully!");
                }
                else
                {
                    MessageBox.Show("Record updated successfully!");
                }
                atAfterSave(this);
                fnEnableCRUD();
                this.Controls.ClearControls();
                atNewClick(this);
                NewRecord = true;

            }
        }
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
        private void FormBase2_Load(object sender, EventArgs e)
        {
            try
            {
                
                atBeforeInitialise();
                NewRecord = true;
                fnEnableCRUD();
                this.Controls.ClearControls();
                atInitialise();
                atAfterInitialise();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "1");
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
               
                fnEnableCRUD();
                this.Controls.ClearControls();
                NewRecord = true;
                atNewClick(this);
                errProvider.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                fnEnableCRUD();
                NewRecord = false;
                atEditClick(this,new EditClickEventArgs(e));
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to delete?", "Tracker", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                if (atDelete(this,new DeleteClickEventArgs(e)))
                {
                    fnEnableCRUD();
                    NewRecord = true;
                    this.Controls.ClearControls();
                    atAfterDelete(this);
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                atBeforeClosing(this);
                this.Close();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (atPrint(this)) { }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message );
            }
        }
        #endregion
        #region Public Methods
        public void onPopulate()
        {
            fnDisableCRUD();
            NewRecord = false;
            errProvider.Clear();
        }
        #endregion
        
       
        
        
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBase2));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.btnNew);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.btnEdit);
            this.panel1.Controls.Add(this.btnSave);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.TabStop = false;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnNew
            // 
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.Name = "btnNew";
            this.btnNew.TabStop = false;
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabStop = false;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            resources.ApplyResources(this.btnEdit, "btnEdit");
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.TabStop = false;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.Name = "btnSave";
            this.btnSave.TabStop = false;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // FormBase2
            // 
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.panel1);
            this.Name = "FormBase2";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormBase2_FormClosing);
            this.Load += new System.EventHandler(this.FormBase2_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);

        }

        private void FormBase2_FormClosing(object sender, FormClosingEventArgs e)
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
