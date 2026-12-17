using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonMessages;
using atACCFramework.Common;
//using atACC.Common;
using atACCORM;
using atACC.CommonExtensions;
namespace atACCFramework.BaseClasses
{
    public partial class DialogBase : FormBase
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
            if (GlobalFunctions2._oemData != null)
            {
                this.Icon = GlobalFunctions2.byteArrayToImage(GlobalFunctions2._oemData.IConData).ToIcon();
            }
        }
        #endregion
        #region DummyEvents
        private void DialogBase_atBeforeClosing(object source) { }
        private void DialogBase_atNotClosed(object source) { }
        private bool DialogBase_atOkClick(object source,OKClickEventArgs e) { return true; }
        private void DialogBase_atCancelClick(object source,CancelClickEventArgs e){}
        private void DialogBase_atInitialise() { }
        private bool DialogBase_atValidate(object source) { return true; }
        #endregion
        #region Public Properties
        public int iContextID { get; set; }
        public Button MaximizeButton
        {
            get { return btnMaximize; }
            set { value = btnMaximize; }
        }
        public Button MinimizeButton
        {
            get { return btnMinimize; }
            set { value = btnMinimize; }
        }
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
                    atMessageBox.Show(MessageKeys.MsgRecordSavedSuccessfully);
                }
                else
                {
                    atMessageBox.Show(MessageKeys.MsgRecordUpdatedSuccessfully);
                }
                this.Close();
            }
        }
        #endregion
        #region "Private Events"
        public override sealed string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
                if (lblCaption != null)
                {
                    lblCaption.Text = value;
                }
            }
        }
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
            if (GlobalFunctions2.entMenuDetails != null)
            {

                MenuDetail md = GlobalFunctions2.entMenuDetails.Where(x => x.id == iContextID).SingleOrDefault();
                if (md != null && md.Icon != null)
                {
                    picCap.Image = null;
                    picCap.BackgroundImageLayout = ImageLayout.Stretch;
                    picCap.BackgroundImage = GlobalFunctions2.byteArrayToImage(md.Icon);
                }
            }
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
                if (atMessageBox.Show(MessageKeys.MsgAreYouSureToCancel, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btnMaximize_Click(object sender, EventArgs e)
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
        private void picMax_Click(object sender, EventArgs e)
        {
            
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DialogBase_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Silver, 2),
                           this.DisplayRectangle);
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void pnlHeader_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
        private void DialogBase_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.W)
            {
                this.Close();
            }
        }
        #endregion
    }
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
