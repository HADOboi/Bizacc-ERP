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
using atACC.Common;
using System.Globalization;
namespace atACCFramework.BaseClasses
{
    public partial class SearchFormBase2 : FormBaseWindow, ISearchFormBase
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
        private PictureBox picMax;
        private PictureBox pcEmail;
        private Label lblMinimize;
        private PictureBox pcSettings;
        private Label lblClose;
        private Button tsBarcode;
        private Button tsSearch;
        private Button tsPrint;
        private Button tsDelete;
        private Button tsEdit;
        private Button tsSave;
        private Button tsNew;
        public FlowLayoutPanel pnlflow;
        public Panel panel1;
        List<MenuAccessRights> m_MenuAccessRights;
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
        #endregion
        #region Public Properties

        public bool NewRecord { get; set; }
        public int iContextID { get; set; }
		public bool FromOtherForm { get; set; }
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
            
			if(GlobalFunctions.LanguageCulture == null)
			{
				System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
			}
			else
			{
				System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions.LanguageCulture);
			}
			FromOtherForm = false;
            DoubleBuffered = true;
            InitializeComponent();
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
            this.BackColor = atACC.Common.atColorSettings.Default.FormBackColor;
               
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
            if (atValidate(this) == false) { this.Cursor = Cursors.Arrow; return; }
            if (atSaveClick(this, new SaveClickEventArgs(e)) == true)
            {
                if (NewRecord == true)
                {
                    this.Cursor = Cursors.Arrow;
                    atMessageBox.Show(MessageKeys.MsgRecordSavedSuccessfully + "...");
                }
                else
                {
                    this.Cursor = Cursors.Arrow;
                    atMessageBox.Show(MessageKeys.MsgRecordUpdatedSuccessfully + "...");
                }
                atAfterSave(this);
                fnEnableCRUD();
                this.Controls.ClearControls();
                atNewClick(this);
                NewRecord = true;
                LoadVouchers();
            }
            this.Cursor = Cursors.Arrow;
        }
        public void NewClick()
        {
            fnEnableCRUD();
            this.Controls.ClearControls();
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
            if (atMessageBox.Show("Are you sure to " + DeleteButton.Text.Replace("&","") + "  ?",  MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            if (atDelete(this, new DeleteClickEventArgs(e)))
            {
                fnEnableCRUD();
                NewRecord = true;
                this.Controls.ClearControls();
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
        #endregion
        #region Public Methods
        public void ApplyUserRights()
        {
            GlobalFunctions.ApplySecurity(ref db);
            m_MenuAccessRights = GlobalFunctions.entMenuAccessRights.Where(x => x.FK_MenuContextID == iContextID).ToList();
        }
        public void fnEnableCRUD()
        {
            if (m_MenuAccessRights != null && m_MenuAccessRights.Count > 0)
            {
                MenuAccessRights menuAccess = m_MenuAccessRights.First();
                tsSave.Enabled = menuAccess.EnableSave.toBool();
                tsPrint.Enabled = menuAccess.EnablePrint.toBool();
            }
            else
            {
                tsSave.Enabled = true;
            }
            tsEdit.Enabled = false;
            tsDelete.Enabled = false;
            if (GlobalFunctions.boolSubScriptionExpired)
            {
                tsEdit.Visible = false;
                tsSave.Visible = false;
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
            this.Controls.ClearControls();
        }
        private void ApplySpecialContextSettings()
        {
            if (iContextID == (int)EnContextID.ANI_PurchaseInvoice || iContextID == (int)EnContextID.ANI_OpeningStockView || iContextID == (int)EnContextID.ANI_MaterialReceipt)
            {
                tsBarcode.Visible = true;
            }
            else
            {
                tsBarcode.Visible = false;
                
            }
        }
        #endregion
        #region Private Events
        private void FormBase2_Load(object sender, EventArgs e)
        {
            try
            {
                if (GlobalFunctions.entMenuDetails != null)
                {
                    MenuDetail md = GlobalFunctions.entMenuDetails.Where(x => x.id == iContextID).SingleOrDefault();
                    if (md != null && md.Icon != null)
                    {
                        picCap.Image = null;
                        picCap.BackgroundImageLayout = ImageLayout.Stretch;
                        picCap.BackgroundImage = ANIHelper.byteArrayToImage(md.Icon);
                    }
                }
                db = atContext.CreateContext();
				if(db != null)
				{
					_controlProperties = db.ControlPropertis.ToList().Where(x => x.FK_ContextID == iContextID).ToList();
                    if (!ShowSettingsMenue) { pcSettings.Visible = false; }
					ApplyUI();
                    ApplyUserRights();
                    ApplySpecialContextSettings();
					atBeforeInitialise();
					NewRecord = true;
					fnEnableCRUD();
					atInitialise();
					this.Controls.ClearControls();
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
            if (GlobalFunctions.blnConformWindowClose && !FromOtherForm)
            {
                if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClose, MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    atClosing(this);
                    fnSaveUI();
                    e.Cancel = false;
                }
                else
                {
                    e.Cancel = true;
                    atNotClosed(this);
                }
            }
            else
            {
                atClosing(this);
                fnSaveUI();
                e.Cancel = false;
            }
        }
        private void SearchFormBase2_Activated(object sender, EventArgs e)
        {
           
        }
        private void tsMenuItemdesignForm_Click(object sender, EventArgs e)
        {
            if (this.iContextID == 0)
            {
                atMessageBox.Show("Context ID Not Set!");
                return;
            }
            frmDesignForm frm = new frmDesignForm(this, _controlProperties);
            frm.ShowDialog();
            _controlProperties = frm.ControlProperties;

        }
        private void SearchFormBase2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F8) //Save
            {
                if (GlobalFunctions.boolSubScriptionExpired)
                {
                    return;
                }
                if (tsSave.Enabled)
                { tsSave_Click(sender, e); }
            }
            if (e.KeyCode == Keys.F11)//
            {
                if (tsSearch.Enabled)
                {
                    tsSearch_Click(sender, e);
                }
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
        public PictureBox SettingsButton
        {
            get { return pcSettings; }
            set { value = pcSettings; }
        }
		public bool IsFromOtherWindow
		{
			get;
			set;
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
            this.picCap = new System.Windows.Forms.PictureBox();
            this.lblCaption = new System.Windows.Forms.Label();
            this.picMax = new System.Windows.Forms.PictureBox();
            this.pcEmail = new System.Windows.Forms.PictureBox();
            this.lblMinimize = new System.Windows.Forms.Label();
            this.pcSettings = new System.Windows.Forms.PictureBox();
            this.lblClose = new System.Windows.Forms.Label();
            this.pnlflow = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcEmail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSettings)).BeginInit();
            this.pnlflow.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsBarcode
            // 
            resources.ApplyResources(this.tsBarcode, "tsBarcode");
            this.tsBarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsBarcode.ForeColor = System.Drawing.Color.White;
            this.tsBarcode.Name = "tsBarcode";
            this.tsBarcode.UseVisualStyleBackColor = false;
            this.tsBarcode.Click += new System.EventHandler(this.tsBarcode_Click);
            // 
            // tsSearch
            // 
            resources.ApplyResources(this.tsSearch, "tsSearch");
            this.tsSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsSearch.ForeColor = System.Drawing.Color.White;
            this.tsSearch.Name = "tsSearch";
            this.tsSearch.UseVisualStyleBackColor = false;
            this.tsSearch.Click += new System.EventHandler(this.tsSearch_Click);
            // 
            // tsPrint
            // 
            resources.ApplyResources(this.tsPrint, "tsPrint");
            this.tsPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsPrint.ForeColor = System.Drawing.Color.White;
            this.tsPrint.Name = "tsPrint";
            this.tsPrint.UseVisualStyleBackColor = false;
            this.tsPrint.Click += new System.EventHandler(this.tsPrint_Click);
            // 
            // tsDelete
            // 
            resources.ApplyResources(this.tsDelete, "tsDelete");
            this.tsDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsDelete.ForeColor = System.Drawing.Color.White;
            this.tsDelete.Name = "tsDelete";
            this.tsDelete.UseVisualStyleBackColor = false;
            this.tsDelete.Click += new System.EventHandler(this.tsDelete_Click);
            // 
            // tsEdit
            // 
            resources.ApplyResources(this.tsEdit, "tsEdit");
            this.tsEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsEdit.ForeColor = System.Drawing.Color.White;
            this.tsEdit.Name = "tsEdit";
            this.tsEdit.UseVisualStyleBackColor = false;
            this.tsEdit.Click += new System.EventHandler(this.tsEdit_Click);
            // 
            // tsSave
            // 
            resources.ApplyResources(this.tsSave, "tsSave");
            this.tsSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.tsSave.ForeColor = System.Drawing.Color.White;
            this.tsSave.Name = "tsSave";
            this.tsSave.UseVisualStyleBackColor = false;
            this.tsSave.Click += new System.EventHandler(this.tsSave_Click);
            // 
            // tsNew
            // 
            resources.ApplyResources(this.tsNew, "tsNew");
            this.tsNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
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
            this.pnlHeader.Controls.Add(this.picCap);
            this.pnlHeader.Controls.Add(this.lblCaption);
            this.pnlHeader.Controls.Add(this.picMax);
            this.pnlHeader.Controls.Add(this.pcEmail);
            this.pnlHeader.Controls.Add(this.lblMinimize);
            this.pnlHeader.Controls.Add(this.pcSettings);
            this.pnlHeader.Controls.Add(this.lblClose);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseDown);
            this.pnlHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseMove);
            this.pnlHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseUp);
            // 
            // picCap
            // 
            resources.ApplyResources(this.picCap, "picCap");
            this.picCap.Name = "picCap";
            this.picCap.TabStop = false;
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            // 
            // picMax
            // 
            resources.ApplyResources(this.picMax, "picMax");
            this.picMax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMax.Name = "picMax";
            this.picMax.TabStop = false;
            this.picMax.Click += new System.EventHandler(this.picMax_Click);
            // 
            // pcEmail
            // 
            resources.ApplyResources(this.pcEmail, "pcEmail");
            this.pcEmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pcEmail.Name = "pcEmail";
            this.pcEmail.TabStop = false;
            // 
            // lblMinimize
            // 
            resources.ApplyResources(this.lblMinimize, "lblMinimize");
            this.lblMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMinimize.Name = "lblMinimize";
            this.lblMinimize.Click += new System.EventHandler(this.lblMinimize_Click);
            this.lblMinimize.MouseEnter += new System.EventHandler(this.lblMinimize_MouseEnter);
            this.lblMinimize.MouseLeave += new System.EventHandler(this.lblMinimize_MouseLeave);
            // 
            // pcSettings
            // 
            resources.ApplyResources(this.pcSettings, "pcSettings");
            this.pcSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pcSettings.Name = "pcSettings";
            this.pcSettings.TabStop = false;
            this.pcSettings.Click += new System.EventHandler(this.pcSettings_Click);
            // 
            // lblClose
            // 
            resources.ApplyResources(this.lblClose, "lblClose");
            this.lblClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblClose.Name = "lblClose";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            this.lblClose.MouseEnter += new System.EventHandler(this.lblClose_MouseEnter);
            this.lblClose.MouseLeave += new System.EventHandler(this.lblClose_MouseLeave);
            // 
            // pnlflow
            // 
            resources.ApplyResources(this.pnlflow, "pnlflow");
            this.pnlflow.Controls.Add(this.tsNew);
            this.pnlflow.Controls.Add(this.tsSave);
            this.pnlflow.Controls.Add(this.tsEdit);
            this.pnlflow.Controls.Add(this.tsPrint);
            this.pnlflow.Controls.Add(this.tsDelete);
            this.pnlflow.Controls.Add(this.tsBarcode);
            this.pnlflow.Controls.Add(this.tsSearch);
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
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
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
            ((System.ComponentModel.ISupportInitialize)(this.picMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcEmail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSettings)).EndInit();
            this.pnlflow.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion
        #region Control Events
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            onSettingsClick();
        }
		
        #endregion

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void lblMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pcSettings_Click(object sender, EventArgs e)
        {
            onSettingsClick();
        }

        private void lblClose_MouseEnter(object sender, EventArgs e)
        {
            lblClose.BackColor = Color.Crimson;
            lblClose.ForeColor = Color.White;
        }

        private void lblClose_MouseLeave(object sender, EventArgs e)
        {
            lblClose.BackColor = SystemColors.Window;
            lblClose.ForeColor = Color.Gray;
        }

        private void lblMinimize_MouseEnter(object sender, EventArgs e)
        {
            lblMinimize.BackColor = Color.MediumSlateBlue;
            lblMinimize.ForeColor = Color.White;
        }

        private void lblMinimize_MouseLeave(object sender, EventArgs e)
        {
            lblMinimize.BackColor = SystemColors.Window;
            lblMinimize.ForeColor = Color.Gray;
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
          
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

        private void SearchFormBase2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black, 2),
                           this.DisplayRectangle);   
        }
      

		

		

       












    }
}
