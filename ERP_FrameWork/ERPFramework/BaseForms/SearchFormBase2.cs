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
using atACCORM;
using atACCFramework.UserControls;
using atACC.CommonExtensions;
using atACC.CommonMessages;
//using atACC.Common;
using System.Globalization;
using System.Data.SqlClient;
namespace atACCFramework.BaseClasses
{
    public partial class SearchFormBase2 : FormBase, ISearchFormBase
    {
        #region Private Variables
        public Point downPoint = Point.Empty;
        private List<EntityField> Fields;
        public ErrorProvider errProvider;
        private IContainer components;
        private List<ControlProperti> _controlProperties;
        private atACCContextEntities db;
        private Panel pnlHeader;
        private PictureBox picCap;
        private Label lblCaption;
        private Button tsBarcode;
        private Button tsSearch;
        private Button tsPrint;
        private Button tsDelete;
        private Button tsEdit;
        private Button tsSave;
        private Button tsNew;
        public FlowLayoutPanel pnlflow;
        public Panel panel1;
        private Button btnMaximize;
        private Button btnMinimize;
        private Button btnClose;
        private Button btnShare;
        private Button btnSettings;
        ToolTip tooltip;
        public atPanel pnlHeader2;
        List<MenuAccessRights> m_MenuAccessRights;
        ContextMenuStrip _shareMenu;
        ContextMenuStrip _SettingsMenu;
        public bool onClearControls;
        #endregion
        #region public events
        public event SaveClickEventHandler atSaveClick;
        public event BarcodePrintEventHandler atBarcodePrint;
        public event BeforeInitialiseEventHandler atBeforeInitialise;
        public event InitialiseEventHandler atInitialise;
        public event AfterInitialiseEventHandler atAfterInitialise;
        public event NewClickEventHandler atNewClick;
        public event EditClickEventHandler atEditClick;
        public event AfterEditClickEventHandler atAfterEditClick;
        public event DeleteClickEventHandler atDelete;
        public event AfterSaveClickEventHandler atAfterSave;
        public event AfterDeleteEventHandler atAfterDelete;
        public event ValidateEventHandler atValidate;
        public event ClosingEventHandler atClosing;
        public event BeforeClosingEventHandler atBeforeClosing;
        public event NotClosedEventHandler atNotClosed;
        public event OnPrintEventHandler atPrint;
        public event AfterSearchEventHandler atAfterSearch;
        public event BeforeSearchEventHandler atBeforeSearch;
        public event ShareEventHandler atShareClick;
        bool IsClose;
        #endregion
        #region Public Properties
        public bool NewRecord { get; set; }
        public int iContextID { get; set; }
		public bool FromOtherForm { get; set; }
        public bool FirstSaveClick { get; set; }
        public List<ControlProperti> ControlProperties { get { return _controlProperties; } set { _controlProperties = value; } }
        public bool ShowSettingsMenue { get; set; }
        public FormBorderStyle FormBorderStyle { get { return base.FormBorderStyle; } set { base.FormBorderStyle = FormBorderStyle.None; } }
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
        #endregion
        #region Constructor
        public SearchFormBase2()
        {
			if(GlobalFunctions2.LanguageCulture == null)
			{
				System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
			}
			else
			{
				System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions2.LanguageCulture);
			}
			FromOtherForm = false;
            DoubleBuffered = true;
            FirstSaveClick = false;
            InitializeComponent();
            _shareMenu = new ContextMenuStrip();
            _SettingsMenu = new ContextMenuStrip();
            if (GlobalFunctions2.LanguageCulture == "ar-QA")
            {
                errProvider.RightToLeft = true;
            }
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchFormBase2));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            atSaveClick+=new SaveClickEventHandler(FormBase2_atSaveClick);
            atBeforeInitialise += new BeforeInitialiseEventHandler(FormBase2_BeforeInitialise);
            atInitialise += new InitialiseEventHandler(FormBase2_Initialise);
            atAfterInitialise+=new AfterInitialiseEventHandler(FormBase2_AfterInitialise);
            atNewClick+=new NewClickEventHandler(FormBase2_atNewClick);
            atEditClick+=new EditClickEventHandler(FormBase2_atEditClick);
            atAfterEditClick+=new AfterEditClickEventHandler(SearchFormBase2_atAfterEditClick);
            atDelete+=new DeleteClickEventHandler(FormBase2_atDelete);
            atAfterSave+=new AfterSaveClickEventHandler(FormBase2_atAfterSave);
            atAfterDelete+=new AfterDeleteEventHandler(FormBase2_atAfterDelete);
            atValidate+=new ValidateEventHandler(FormBase2_atValidate);
            atClosing+=new ClosingEventHandler(FormBase2_atClosing);
            atBeforeClosing+=new BeforeClosingEventHandler(FormBase2_atBeforeClosing);
            atNotClosed+=new NotClosedEventHandler(FormBase2_atNotClosed);
            atPrint+=new OnPrintEventHandler(FormBase2_atPrint);
            atAfterSearch += new AfterSearchEventHandler(SearchFormBase_atAfterSearch);
            atBeforeSearch += new BeforeSearchEventHandler(SearchFormBase_atBeforeSearch);
            atBarcodePrint += new BarcodePrintEventHandler(SearchFormBase2_atBarcodePrint);
            this.BackColor = atACC.CommonExtensions.atColorSettings.Default.FormBackColor;
        }
        #endregion
        #region DummyEvents
        private bool FormBase2_atSaveClick(object source, SaveClickEventArgs e) { return true; }
        private void FormBase2_BeforeInitialise() { }
        private void FormBase2_Initialise() { }
        private void FormBase2_AfterInitialise() { }
        private void FormBase2_atNewClick(object source) { }
        private bool FormBase2_atEditClick(object source, EditClickEventArgs e) { return true; }
        private void SearchFormBase2_atAfterEditClick(object source, EditClickEventArgs e) { }
        private bool FormBase2_atDelete(object source, DeleteClickEventArgs e) { return true; }
        private bool FormBase2_atAfterSave(object source) { return true; }
        private void FormBase2_atAfterDelete(object source) { }
        private bool FormBase2_atValidate(object source) { return true; }
        private void FormBase2_atClosing(object source) { }
        private void FormBase2_atBeforeClosing(object source) { }
        private void FormBase2_atNotClosed(object source) { }
        private bool FormBase2_atPrint(object source) { return true; }
        private bool SearchFormBase2_atBarcodePrint(object source) { return true; }
        public bool SearchFormBase_atAfterSearch(object source, AfterSearchEventArgs e) { return true; }
        public void SearchFormBase_atBeforeSearch(object source, BeforeSearchEventArgs e) { }
        #endregion
        #region VirtualMethods
        public virtual void AfterOnPopulate()
        {

        }
        public virtual void onSettingsClick()
        { }
        public virtual void LoadVouchers() { }
        public virtual void ReLoadData(int id) { }
        public virtual void ReLoadData(string VoucherNo) { }
        #endregion
        #region Public Clicks
        public void SaveClick()
        {
            EventArgs e = new EventArgs();
            errProvider.Clear();
            this.Cursor = Cursors.WaitCursor;
            FirstSaveClick = true;
            if (atValidate(this) == false) { this.Cursor = Cursors.Arrow; return; }
            if (atSaveClick(this, new SaveClickEventArgs(e)) == true)
            {
                if (NewRecord == true)
                {
                    this.Cursor = Cursors.Arrow;
                    atMessageBox.Show(MessageKeys.MsgRecordSavedSuccessfully);
                }
                else
                {
                    this.Cursor = Cursors.Arrow;
                    atMessageBox.Show(MessageKeys.MsgRecordUpdatedSuccessfully);
                }
                atAfterSave(this);
                fnEnableCRUD();
                onClearControls = true;
                this.Controls.ClearControls();
                onClearControls = false;
                atNewClick(this);
                NewRecord = true; 
                LoadVouchers();
            }
            this.Cursor = Cursors.Arrow;
        }
        public void NewClick()
        {
            
            fnEnableCRUD();
            onClearControls = true;
            this.Controls.ClearControls();
            onClearControls = false;
            NewRecord = true;
            atNewClick(this);
            errProvider.Clear();
            LoadVouchers();
            
        }
        public void EditClick(EventArgs e)
        {
            if (atEditClick(this, new EditClickEventArgs(e)))
            {
                fnEnableCRUD();
                NewRecord = false;
                atAfterEditClick(this, new EditClickEventArgs(e));
            }
        }
      
        public void DeleteClick(EventArgs e)
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureTo + DeleteButton.Text.Replace("&","") + "  ?",  MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            if (GlobalFunctions2.blnAdminVerificationBeforeDeleting)
            {
                AdminVerificationView frmAdm = new AdminVerificationView();
                if (frmAdm.ShowDialog() == DialogResult.OK)
                {
                    if (!frmAdm.blnSuccess)
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            if (atDelete(this, new DeleteClickEventArgs(e)))
            {
                fnEnableCRUD();
                NewRecord = true;
                onClearControls = true;
                this.Controls.ClearControls();
                onClearControls = false;
                atAfterDelete(this);
            }
            LoadVouchers();
        }
        public void PrintClick()
        {
            if (atPrint(this)) { }
        }
        public void BarcodeClick()
        {
            if (atBarcodePrint(this)) { }
        }
        public void ShareClick()
        {
            if (atShareClick != null)
            {
                atShareClick(btnShare);
            }
        }
        #endregion
        #region Public Methods
        public void ApplyUserRights()
        {
            //GlobalFunctions2.ApplySecurity(ref db);
            m_MenuAccessRights = GlobalFunctions2.entMenuAccessRights.Where(x => x.FK_MenuContextID == iContextID).ToList();
        }
        public void fnEnableCRUD()
        {
            if (m_MenuAccessRights != null && m_MenuAccessRights.Count > 0)
            {
                MenuAccessRights menuAccess = m_MenuAccessRights.First();
                tsSave.Enabled = menuAccess.EnableSave.toBool();
                tsPrint.Enabled = menuAccess.EnablePrint.toBool();

                tsSave.Visible = menuAccess.EnableSave.toBool();
                tsPrint.Visible = menuAccess.EnablePrint.toBool();
                tsEdit.Visible = menuAccess.EnableEdit.toBool();
                tsDelete.Visible = menuAccess.EnableDelete.toBool();
            }
            else
            {
                tsSave.Enabled = true;
            }
            tsEdit.Enabled = false;
            tsDelete.Enabled = false;            
            if (GlobalFunctions2.boolSubScriptionExpired)
            {
                tsEdit.Visible = false;
                tsSave.Visible = false;
            }
            if (GlobalFunctions2.financialPeriod != null && GlobalFunctions2.financialPeriod.Status == 0)
            {
                tsEdit.Visible = false;
                tsSave.Visible = false;
                tsDelete.Visible = false;
            }
            this.Controls.EnableControls();
        }
        public void fnDisableCRUD()
        {
            if (m_MenuAccessRights != null && m_MenuAccessRights.Count > 0)
            {
                MenuAccessRights menuAccess = m_MenuAccessRights.First();
                tsEdit.Enabled = menuAccess.EnableEdit.toBool();
                tsDelete.Enabled = menuAccess.EnableDelete.toBool();
                tsPrint.Enabled = menuAccess.EnablePrint.toBool();
            }
            else
            {
                tsEdit.Enabled = true;
                tsDelete.Enabled = true;
            }
            tsSave.Enabled = false;
            this.Controls.DisableControls();
        }
        public void onPopulate()
        {
            fnDisableCRUD();
            NewRecord = false;
            errProvider.Clear();
        }
        public void ClearControls()
        {
            onClearControls = true;
            this.Controls.ClearControls();
            onClearControls = false;
        }
		public void ClearForm()
		{						
			ClearControls();
			errProvider.Clear();
			fnEnableCRUD();
			NewRecord = true;
		}
        private void ApplySpecialContextSettings()
        {
            if (iContextID == (int)EnContextID.ANI_PurchaseInvoice || iContextID == (int)EnContextID.ANI_OpeningStockView || iContextID == (int)EnContextID.ANI_MaterialReceipt || iContextID == (int)EnContextID.ANI_Product)
            {
                tsBarcode.Visible = true;
            }
            else
            {
                tsBarcode.Visible = false;
                
            }
        }
        private void RestoreFormState()
        {
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("FormName", this.GetType().FullName));
            DataTable dt = sqlh.ExecuteProcedure("sp_GetFormState", sqlParameters).Tables[0];
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToBoolean(dt.Rows[0]["Maxmised"]))
                {
                    this.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    //this.Left = Convert.ToInt32(dt.Rows[0]["LeftLocation"]);
                    //this.Top = Convert.ToInt32(dt.Rows[0]["TopLocation"]);
                }

            }
        }
        private void SaveFormState()
        {
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();

            sqlParameters.Add(new SqlParameter("FormName", this.GetType().FullName));
            sqlParameters.Add(new SqlParameter("Maximised", this.WindowState == FormWindowState.Maximized ? "1" : "0"));
            sqlParameters.Add(new SqlParameter("LeftLocation", this.Left));
            sqlParameters.Add(new SqlParameter("TopLocation", this.Top));

            sqlh.ExecuteProcedure("sp_SaveFormState", sqlParameters);
        }
        #endregion
        #region Private Events
        private void FormBase2_Load(object sender, EventArgs e)
        {
            try
            {
               
                if (GlobalFunctions2.LanguageCulture == "ar-QA")
                {
                    tooltip = new ToolTip();
                    tooltip.SetToolTip(tsNew, MessageKeys.MsgNew);
                    tooltip.SetToolTip(tsSave, "[F8] "+ MessageKeys.MsgSave);
                    tooltip.SetToolTip(tsEdit, MessageKeys.MsgEdit);
                    tooltip.SetToolTip(tsPrint, MessageKeys.MsgPrint);
                    tooltip.SetToolTip(tsDelete, MessageKeys.MsgDelete);
                    tooltip.SetToolTip(tsSearch, "[F11] " + MessageKeys.MsgSearch);
                    tooltip.SetToolTip(tsBarcode, MessageKeys.MsgBarcode);
                }
                else
                {
                    tooltip = new ToolTip();
                    tooltip.SetToolTip(tsNew, MessageKeys.MsgNew);
                    tooltip.SetToolTip(tsSave, MessageKeys.MsgSave +" [F8]");
                    tooltip.SetToolTip(tsEdit, MessageKeys.MsgEdit);
                    tooltip.SetToolTip(tsPrint, MessageKeys.MsgPrint);
                    tooltip.SetToolTip(tsDelete, MessageKeys.MsgDelete);
                    tooltip.SetToolTip(tsSearch, MessageKeys.MsgSearch + " [F11]");
                    tooltip.SetToolTip(tsBarcode, MessageKeys.MsgBarcode);
                }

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
                db = atContext.CreateContext();
                if (db != null)
                {
                    RestoreFormState();
                    _controlProperties = new List<ControlProperti>(); //db.ControlPropertis.ToList().Where(x => x.FK_ContextID == iContextID).ToList();
                    if (!ShowSettingsMenue) { btnSettings.Visible = false; }
                    ApplyUI();
                    ApplyUserRights();
                    ApplySpecialContextSettings();
					atBeforeInitialise();
					NewRecord = true;
					fnEnableCRUD();
					atInitialise();
                    onClearControls = true;
                    this.Controls.ClearControls();
                    onClearControls = false;
                    atAfterInitialise();
                    LoadVouchers();
                }
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message + "1");
            }
        }
        private void tsNew_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalFunctions2.blnConformBeforeClear)
                {
                    if (atMessageBox.Show(MessageKeys.MsgAreYouSureTo + " " + MessageKeys.MsgClear, MessageBoxButtons.YesNo) == DialogResult.No)
                        return;
                }
                NewClick();
               
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void tsSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveClick();
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void tsEdit_Click(object sender, EventArgs e)
        {
            try
            {
                EditClick(e);
                
            }
            catch (Exception ex)
            {

                atMessageBox.Show(ex.Message);
            }
        }
        private void tsDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteClick(e);
            }
            catch (Exception ex)
            {

                atMessageBox.Show(ex.Message);
            }
        }
        private void tsPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintClick();
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
            }
        }
        private void tsBarcode_Click(object sender, EventArgs e)
        {
            try
            {
                BarcodeClick();
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
            }
        }
        private void tsSearch_Click(object sender, EventArgs e)
        {
            BeforeSearchEventArgs BeforeSearchArgs = new BeforeSearchEventArgs();
            atBeforeSearch(sender, BeforeSearchArgs);
            if (BeforeSearchArgs.SearchEntityList != null)
            {
                Object objEntity = null;
                if (BeforeSearchArgs.SearchEntityList.Count() > 0)
                {
                    Object UnderEntity;
                    UnderEntity = BeforeSearchArgs.SearchEntityList.First();
                    Fields = new List<EntityField>();
                    foreach (PropertyInfo p in UnderEntity.GetType().GetProperties())
                    {
                        if (p.Name != "EntityState" && p.Name != "EntityKey")
                        {
                            EntityField fld = new EntityField();
                            fld.Name = p.Name;
                            fld.DisplayName = p.Name;
                            fld.DataType = p.PropertyType.ToString();
                            Fields.Add(fld);
                        }
                    }
                    frmCommonSearch frm = new frmCommonSearch();
                    frm.SearchFields = Fields;
                    frm.SearchEntityList = BeforeSearchArgs.SearchEntityList;
                    frm.fnFillGrid();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        objEntity = frm.selectedEntity;
                        atAfterSearch(sender, new AfterSearchEventArgs(objEntity));
                        onPopulate();
                        AfterOnPopulate();
                    }
                    else
                    {
                        atAfterSearch(sender, new AfterSearchEventArgs(objEntity));
                    }
                    frm.Dispose();
                }
                else
                {
                    atMessageBox.Show(MessageKeys.MsgRecordNotFound.GetMsg());
                    atAfterSearch(sender, new AfterSearchEventArgs(objEntity));
                }
            }
            else 
            {
                    Object objEntity = null;
                    frmCommonSearch frm = new frmCommonSearch();
                    frm.MVTransactionType = BeforeSearchArgs.MVTransactionType;
                    frm.fnFillGrid();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        objEntity = frm.selectedEntity;
                        atAfterSearch(sender, new AfterSearchEventArgs(objEntity));
                        onPopulate();
                        AfterOnPopulate();
                    }
                    else
                    {
                        atAfterSearch(sender, new AfterSearchEventArgs(objEntity));
                    }
                    frm.Dispose();
            }
          
        }
        private void tsClose_Click(object sender, EventArgs e)
        {
            try
            {
                atBeforeClosing(this);
             
                this.Close();
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void SearchFormBase2_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (GlobalFunctions2.blnConformWindowClose && !FromOtherForm)
            //{
            //    if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClose, MessageBoxButtons.YesNo) == DialogResult.Yes)
            //    {
            //        atClosing(this);
            //        fnSaveUI();
            //        e.Cancel = false;
            //    }
            //    else
            //    {
            //        atNotClosed(this);
            //        e.Cancel = true;
            //    }
            //}
            //else
            //{
            //    atClosing(this);
            //    fnSaveUI();
            //    e.Cancel = false;

            //}

            if (IsClose || FromOtherForm)
            {
                atClosing(this);
               // fnSaveUI();
                e.Cancel = false;
            }
            else
            {
                atNotClosed(this);
                e.Cancel = true;
                IsClose = false;
            }
            SaveFormState();
        }
        private void SearchFormBase2_Activated(object sender, EventArgs e)
        {
           
        }
        private void tsMenuItemdesignForm_Click(object sender, EventArgs e)
        {
            if (this.iContextID == 0)
            {
                atMessageBox.Show(MessageKeys.MsgContextIDNotSet);
                return;
            }
            frmDesignForm frm = new frmDesignForm(this, _controlProperties);
            frm.ShowDialog();
            _controlProperties = frm.ControlProperties;

        }
        private void SearchFormBase2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F8 && SaveButton.Visible) //Save
            {
                if (GlobalFunctions2.boolSubScriptionExpired)
                {
                    return;
                }
                if (tsSave.Enabled)
                { tsSave_Click(sender, e); }
            }
            if (e.KeyCode == Keys.F11 && SearchButton.Visible)//
            {
                if (tsSearch.Enabled)
                {
                    tsSearch_Click(sender, e);
                }
            }
            if (e.Control && e.KeyCode == Keys.W)
            {
                btnClose_Click(null, null);
            }
        }
        #endregion
        #region UI Methods
        private void fnSaveUI()
        {
            string ControlName = "";
            foreach (ControlProperti prop in _controlProperties)
            {
                if (prop.EditStatus)
                {
                    ControlName = prop.ControlName;
                    if (db.ControlPropertis.Where(x => x.FK_ContextID == iContextID && x.ControlName == ControlName && x.PropertyName == prop.PropertyName).ToList().Count <= 0)
                    {
                        db.ControlPropertis.AddObject(prop);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(prop, System.Data.EntityState.Modified);
                    }
                }
            }
            db.SaveChanges();
            this.DialogResult = DialogResult.OK;
        }
        private void ApplyUI()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBoxExt || ctrl is ComboBoxExt || ctrl is TextAreaExt || ctrl is atRadioButton || ctrl is atCheckBox || ctrl is atDateTimePicker || ctrl is atButton || ctrl is atLabel || ctrl is atListBox)
                {
                    ApplyProperties(ctrl);
                }
                else if (ctrl is atPanel || ctrl is atGroupBox || ctrl is atTabControl)
                {
                    ApplyToChildControls(ctrl);
                }
            }
        }
        private void ApplyToChildControls(Control parentControl)
        {
            foreach (Control ctrl in parentControl.Controls)
            {
                if (ctrl is TextBoxExt || ctrl is ComboBoxExt || ctrl is TextAreaExt || ctrl is atRadioButton || ctrl is atCheckBox || ctrl is atDateTimePicker || ctrl is atButton || ctrl is atLabel || ctrl is atListBox)
                {
                    ApplyProperties(ctrl);
                }
                else if (ctrl is atPanel || ctrl is atGroupBox || ctrl is atTabControl)
                {
                    ApplyToChildControls(ctrl);
                }
            }
        }
        private void ApplyProperties(Control ctrl)
        {
            Type t = ctrl.GetType();
            PropertyInfo[] props = t.GetProperties();
            foreach (PropertyInfo prp in props)
            {
                ApplyProperti(prp.Name, ctrl);
            }
        }
        private void ApplyProperti(string propertyname, Control ctrl)
        {
            if (_controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).ToList().Count <= 0)
            {
                return;
            }
            switch (propertyname)
            {
                case "Enabled":
                    string sEnabled=_controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value;
                    ctrl.Enabled = sEnabled.ToUpper() == "TRUE" ? true : false;
                    break;
                case "Height":
                     ctrl.Height = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value.ToInt32(); 
                    break;
                case "Left":
                     ctrl.Left = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value.ToInt32(); 
                    break;
                case "MaxLength":
                    if (ctrl is TextBoxExt)
                    {
                          ((TextBoxExt)ctrl).MaxLength = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value.ToInt32(); 
                    }
                    break;
                case "ReadOnly":
                    if (ctrl is TextBoxExt)
                    {
                        string sReadOnly=_controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value;
                            ((TextBoxExt)ctrl).ReadOnly = sReadOnly.ToUpper() == "TRUE" ? true : false;
                    }
                    break;
                case "TabStop":
                         string sTabstop=_controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value;
                         ctrl.TabStop = sTabstop.ToUpper()=="TRUE"?true:false; 
                    break;
                case "Text":
                    if (ctrl is atLabel)
                    {
                            ((atLabel)ctrl).Text = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value;
                    }
                    break;
                case "Top":
                   ctrl.Top = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value.ToInt32(); 
                    break;
                case "Visible":
                        string sVisible = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value;
                        ctrl.Visible = sVisible.ToUpper() == "TRUE" ? true : false;
                        break;
                case "Width":
                        ctrl.Width = _controlProperties.Where(x => x.ControlName == ctrl.Name && x.PropertyName == propertyname).Single().Value.ToInt32(); 
                        break;
            }
        }
        #endregion
        #region Public Properties
        public Button EditButton
        {
            get { return tsEdit; }
            set { value = tsEdit; }
        }
        public Button DeleteButton
        {
            get { return tsDelete; }
            set { value = tsDelete; }
        }
        public Button SaveButton
        {
            get { return tsSave; }
            set { value = tsSave; }
        }
        public Button NewButton
        {
            get { return tsNew; }
            set { value = tsNew; }
        }
        public Button SearchButton
        {
            get { return tsSearch; }
            set { value = tsSearch; }
        }
        public Button PrintButton
        {
            get { return tsPrint; }
            set { value = tsPrint; }
        }
        public Button SettingsButton
        {
            get { return btnSettings; }
            set { value = btnSettings; }
        }
        public Button ShareButton
        {
            get { return btnShare; }
            set { value = btnShare; }
        }
        public Button MaximizeButton
        {
            get { return btnMaximize ; }
            set { value = btnMaximize; }
        }
        public Button MinimizeButton
        {
            get { return btnMinimize ; }
            set { value = btnMinimize; }
        }
		public bool IsFromOtherWindow
		{
			get;
			set;
		}
        public ContextMenuStrip ShareMenu
        {
            get { return _shareMenu; }
            set { value = _shareMenu; }
        }
        public ContextMenuStrip SettingsMenu
        {
            get { return _SettingsMenu; }
            set { value = _SettingsMenu; }
        }
        #endregion
        #region InitializeDocument
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchFormBase2));
            this.tsBarcode = new System.Windows.Forms.Button();
            this.tsSearch = new System.Windows.Forms.Button();
            this.tsPrint = new System.Windows.Forms.Button();
            this.tsDelete = new System.Windows.Forms.Button();
            this.tsEdit = new System.Windows.Forms.Button();
            this.tsSave = new System.Windows.Forms.Button();
            this.tsNew = new System.Windows.Forms.Button();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCaption = new System.Windows.Forms.Label();
            this.btnShare = new System.Windows.Forms.Button();
            this.picCap = new System.Windows.Forms.PictureBox();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.pnlHeader2 = new atACCFramework.UserControls.atPanel();
            this.pnlflow = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCap)).BeginInit();
            this.pnlflow.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsBarcode
            // 
            resources.ApplyResources(this.tsBarcode, "tsBarcode");
            this.tsBarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsBarcode.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsBarcode.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsBarcode.FlatAppearance.BorderSize = 0;
            this.tsBarcode.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsBarcode.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsBarcode.ForeColor = System.Drawing.Color.White;
            this.tsBarcode.Name = "tsBarcode";
            this.tsBarcode.UseVisualStyleBackColor = false;
            this.tsBarcode.Click += new System.EventHandler(this.tsBarcode_Click);
            // 
            // tsSearch
            // 
            resources.ApplyResources(this.tsSearch, "tsSearch");
            this.tsSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsSearch.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsSearch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsSearch.FlatAppearance.BorderSize = 0;
            this.tsSearch.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsSearch.ForeColor = System.Drawing.Color.White;
            this.tsSearch.Name = "tsSearch";
            this.tsSearch.UseVisualStyleBackColor = false;
            this.tsSearch.Click += new System.EventHandler(this.tsSearch_Click);
            // 
            // tsPrint
            // 
            resources.ApplyResources(this.tsPrint, "tsPrint");
            this.tsPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsPrint.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsPrint.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsPrint.FlatAppearance.BorderSize = 0;
            this.tsPrint.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsPrint.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsPrint.ForeColor = System.Drawing.Color.White;
            this.tsPrint.Name = "tsPrint";
            this.tsPrint.UseVisualStyleBackColor = false;
            this.tsPrint.Click += new System.EventHandler(this.tsPrint_Click);
            // 
            // tsDelete
            // 
            resources.ApplyResources(this.tsDelete, "tsDelete");
            this.tsDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsDelete.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsDelete.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsDelete.FlatAppearance.BorderSize = 0;
            this.tsDelete.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsDelete.ForeColor = System.Drawing.Color.White;
            this.tsDelete.Name = "tsDelete";
            this.tsDelete.UseVisualStyleBackColor = false;
            this.tsDelete.Click += new System.EventHandler(this.tsDelete_Click);
            // 
            // tsEdit
            // 
            resources.ApplyResources(this.tsEdit, "tsEdit");
            this.tsEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsEdit.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsEdit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsEdit.FlatAppearance.BorderSize = 0;
            this.tsEdit.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsEdit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsEdit.ForeColor = System.Drawing.Color.White;
            this.tsEdit.Name = "tsEdit";
            this.tsEdit.UseVisualStyleBackColor = false;
            this.tsEdit.Click += new System.EventHandler(this.tsEdit_Click);
            // 
            // tsSave
            // 
            resources.ApplyResources(this.tsSave, "tsSave");
            this.tsSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsSave.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsSave.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsSave.FlatAppearance.BorderSize = 0;
            this.tsSave.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsSave.ForeColor = System.Drawing.Color.White;
            this.tsSave.Name = "tsSave";
            this.tsSave.UseVisualStyleBackColor = false;
            this.tsSave.Click += new System.EventHandler(this.tsSave_Click);
            // 
            // tsNew
            // 
            resources.ApplyResources(this.tsNew, "tsNew");
            this.tsNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsNew.Cursor = System.Windows.Forms.Cursors.Default;
            this.tsNew.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.tsNew.FlatAppearance.BorderSize = 0;
            this.tsNew.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.tsNew.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.tsNew.ForeColor = System.Drawing.Color.White;
            this.tsNew.Name = "tsNew";
            this.tsNew.UseVisualStyleBackColor = false;
            this.tsNew.Click += new System.EventHandler(this.tsNew_Click);
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblCaption);
            this.pnlHeader.Controls.Add(this.btnShare);
            this.pnlHeader.Controls.Add(this.picCap);
            this.pnlHeader.Controls.Add(this.btnSettings);
            this.pnlHeader.Controls.Add(this.btnMaximize);
            this.pnlHeader.Controls.Add(this.btnMinimize);
            this.pnlHeader.Controls.Add(this.pnlHeader2);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseDown);
            this.pnlHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseMove);
            this.pnlHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseUp);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            // 
            // btnShare
            // 
            resources.ApplyResources(this.btnShare, "btnShare");
            this.btnShare.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnShare.FlatAppearance.BorderSize = 0;
            this.btnShare.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnShare.ForeColor = System.Drawing.Color.White;
            this.btnShare.Name = "btnShare";
            this.btnShare.TabStop = false;
            this.btnShare.UseVisualStyleBackColor = true;
            this.btnShare.Click += new System.EventHandler(this.btnShare_Click);
            // 
            // picCap
            // 
            resources.ApplyResources(this.picCap, "picCap");
            this.picCap.Name = "picCap";
            this.picCap.TabStop = false;
            // 
            // btnSettings
            // 
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.TabStop = false;
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMaximize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.TabStop = false;
            this.btnMaximize.UseVisualStyleBackColor = true;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.TabStop = false;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader2.Name = "pnlHeader2";
            this.pnlHeader2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHeader2_MouseDown);
            this.pnlHeader2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHeader2_MouseMove);
            this.pnlHeader2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlHeader2_MouseUp);
            // 
            // pnlflow
            // 
            resources.ApplyResources(this.pnlflow, "pnlflow");
            this.pnlflow.Controls.Add(this.tsNew);
            this.pnlflow.Controls.Add(this.tsSave);
            this.pnlflow.Controls.Add(this.tsEdit);
            this.pnlflow.Controls.Add(this.tsPrint);
            this.pnlflow.Controls.Add(this.tsDelete);
            this.pnlflow.Controls.Add(this.tsSearch);
            this.pnlflow.Controls.Add(this.tsBarcode);
            this.pnlflow.Name = "pnlflow";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.pnlflow);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // SearchFormBase2
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlHeader);
            this.KeyPreview = true;
            this.Name = "SearchFormBase2";
            this.Activated += new System.EventHandler(this.SearchFormBase2_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SearchFormBase2_FormClosing);
            this.Load += new System.EventHandler(this.FormBase2_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.SearchFormBase2_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchFormBase2_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCap)).EndInit();
            this.pnlflow.ResumeLayout(false);
            this.pnlflow.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion
        #region Control Events
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            onSettingsClick();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (GlobalFunctions2.blnConformWindowClose && !FromOtherForm)
            {
                if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClose, MessageBoxButtons.YesNo) == DialogResult.Yes)
                {                    
                    IsClose = true;
                    this.Close();
                }
            }
            else
            {                
                IsClose = true;
                this.Close();
            }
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
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            onSettingsClick();
            Point _loc = pnlHeader.Location;
            _loc.Y = _loc.Y + btnSettings.Height;
            _SettingsMenu.Show(btnSettings, _loc);
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void pnlHeader2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void pnlHeader2_MouseMove(object sender, MouseEventArgs e)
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
        private void pnlHeader2_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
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
        #endregion

        private void SearchFormBase2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Silver, 2),
                           this.DisplayRectangle);   
        }

        private void btnShare_Click(object sender, EventArgs e)
        {
            ShareClick();
            Point _loc = pnlHeader.Location;
            _loc.Y = _loc.Y + btnShare.Height;
            _shareMenu.Show(btnShare,_loc);
        }

        
    }
}
