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
    public partial class DialogBase : FormBaseWindow
    {
        #region "Public Events"
        public event OKClickEventHandler atOkClick;
        public event CancelClickEventHandler atCancelClick;
        public event BeforeClosingEventHandler atBeforeClosing;
        public event NotClosedEventHandler atNotClosed;
        public event ValidateOKClickHandler atValidate;
        public event InitialiseEventHandler atInitialise;
        #endregion
        #region constructor
        public DialogBase()
        {
            InitializeComponent();
            atInitialise+=new InitialiseEventHandler(DialogBase_atInitialise);
            atValidate+=new ValidateOKClickHandler(DialogBase_atValidate);
            atOkClick+=new OKClickEventHandler(DialogBase_atOkClick);
            atCancelClick+=new CancelClickEventHandler(DialogBase_atCancelClick);
            atBeforeClosing += new BeforeClosingEventHandler(DialogBase_atBeforeClosing);
            atNotClosed += new NotClosedEventHandler(DialogBase_atNotClosed);
        }
        #endregion
        #region dummyEvents
        private void DialogBase_atBeforeClosing(object source) { }
        private void DialogBase_atNotClosed(object source) { }
        private bool DialogBase_atOkClick(object source,OKClickEventArgs e) { return true; }
        private void DialogBase_atCancelClick(object source,CancelClickEventArgs e){}
        private void DialogBase_atInitialise() { }
        private bool DialogBase_atValidate(object source) { return true; }
        #endregion
        #region Public Properties
        public int iContextID { get; set; }
        #endregion
        #region Public Variables
        public bool NewRecord { get; set; }
        #endregion
        #region Private Methods
        private void fnEnableCRUD()
        {
            this.Controls.EnableControls();
        }
        private void fnDisableCRUD()
        {
            this.Controls.DisableControls();
        }
        public  void SaveRecord()
        {
            errProvider.Clear();
			this.Cursor = Cursors.WaitCursor;
			if(atValidate(this) == false) { this.Cursor = Cursors.Arrow; return; }
            if (atOkClick(this, new OKClickEventArgs("OnSave")) == true)
            {
				this.Cursor = Cursors.Arrow;
                if (NewRecord == true)
                {
                    MessageBox.Show("Record Saved Successfully...");
                }
                else
                {
                    MessageBox.Show("Record Updated Successfully...");
                }
                this.Close();
            }
        }
        #endregion
        #region "Private Events"
       
        public void SaveClick()
        {
            SaveRecord();
            
           
        }
       
        private void DialogBase_Load(object sender, EventArgs e)
        {
            NewRecord = true;
            fnEnableCRUD();
            this.Controls.ClearControls();
            atInitialise();
        }

        private void tsOK_Click(object sender, EventArgs e)
        {
            SaveClick();
        }

        private void tsCancel_Click(object sender, EventArgs e)
        {
            try
            {

                atBeforeClosing(this);
                if (MessageBox.Show("Are you sure to Close", "Closing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    atCancelClick(btnCancel, new CancelClickEventArgs("Cancel Clicked"));
                    this.Close();   
                }
                else
                {
                    atNotClosed(this);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void picMax_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DialogBase_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black, 2),
                           this.DisplayRectangle);   
        }
    }
        #endregion
    #region Event Argument Classes
    public class OKClickEventArgs : EventArgs
    {
        private string EventInfo;
        public OKClickEventArgs(string Text)
        {
            EventInfo = Text;
        }
        public string GetInfo()
        {
            return EventInfo;
        }
    }
    public class CancelClickEventArgs : EventArgs
    {
        private string EventInfo;
        public CancelClickEventArgs(string Text)
        {
            EventInfo = Text;
        }
        public string GetInfo()
        {
            return EventInfo;
        }
    }
#endregion
}
