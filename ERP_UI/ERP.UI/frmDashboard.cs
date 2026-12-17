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
using atACC.UI.UIClasses;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using System.IO;
using atACC.Common;
using LocalORM;
namespace atACC.UI
{
    public partial class frmDashboard : FormBase
    {
        #region "Private Variables"
        public List<MenuDetail> m_MenuDetails;
        public List<Module> m_Modules;
        atACCContextEntities db;
        ContextMenu contextmenu ;
        ContextMenu favouriteContext;
        TreeNode RightclickedNode;
        MenuDetail Currentmenudetail;
        TreeNode CurrenttreeNode;
        Button currentFavourite;
        List<AllMenuClass> entAllMenuList;
        bool NewMenue = false;
        #endregion
        #region "Constructor"
        public frmDashboard()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            this.Icon = UICommon._currentICon;
        }
        #endregion
        #region Public Methods
        private void AddImages()
        {
            imageList.Images.Clear();
            foreach (MenuDetail md in m_MenuDetails.OrderBy(x => x.id).ToList())
            {
                if (md.Icon != null)
                {
                    imageList.Images.Add(md.id.ToString(), UICommon.byteArrayToImage(md.Icon));
                }
            }
            trvMenue.ImageList = imageList;
        }
        public void fnPopulateModules()
        {
            try
            {
                AddImages();
                trvMenue.Nodes.Clear();

				foreach(Module module in m_Modules.Where(x => x.status.Value).ToList())
                {
                    if (isVisibleMenuInsideModule(module.id))
                    {
                        TreeNode tnode = new TreeNode();
                        tnode.Tag = module;
                        tnode.Expand();
                        Font f = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                        tnode.NodeFont = f;
                        string lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                        switch (GlobalFunctions.LanguageCulture.ToString2())
                        {
                            case "":
                                lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                                break;
                            case "en-US":
                                lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                                break;
                            case "ar-QA":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionArabic);
                                break;
                            case "fr-FR":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionFrench);
                                break;
                            case "ml-IN":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionMalayalam);
                                break;
                            case "hi-IN":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionHindi);
                                break;
                            case "es-ES":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionSpanish);
                                break;
                            case "si-LK":
                                lineAlignedLeft = String.Format("{0,-50}", module.CaptionSinhala);
                                break;
                        }
                        tnode.Text = lineAlignedLeft;
                        trvMenue.Nodes.Add(tnode);
                        fnPopulateMenus(tnode, module.id);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void fnPopulateMenus(TreeNode ParentNode, int ModuleID)
        {

            try
            {
                foreach (MenuDetail menu in m_MenuDetails.Where(x => x.FK_ModuleID == ModuleID && x.Parentid==0).OrderBy(x=>x.DisplayPosition).ToList())
                {
                    if (menu.MenuVisible.toBool())
                    {
                        TreeNode tnode = new TreeNode(menu.MenuName);
                        switch (GlobalFunctions.LanguageCulture.ToString2())
                        {
                            case "":
                                tnode.Text = menu.MenuCaption;
                                break;
                            case "en-US":
                                tnode.Text = menu.MenuCaption;
                                break;
                            case "ar-QA":
                                tnode.Text = menu.CaptionArabic==null?menu.MenuCaption:menu.CaptionArabic;
                                break;
                            case "fr-FR":
                                tnode.Text = menu.CaptionFrench==null?menu.MenuCaption:menu.CaptionFrench;
                                break;
                            case "ml-IN":
                                tnode.Text = menu.CaptionMalayalam==null? menu.MenuCaption : menu.CaptionMalayalam;
                                break;
                            case "hi-IN":
                                tnode.Text = menu.CaptionHindi == null ? menu.MenuCaption : menu.CaptionHindi;
                                break;
                            case "es-ES":
                                tnode.Text = menu.CaptionSpanish == null ? menu.MenuCaption : menu.CaptionSpanish;
                                break;
                            case "si-LK":
                                tnode.Text = menu.CaptionSinhala==null? menu.MenuCaption : menu.CaptionSinhala;
                                break;
                        }
                        
                        tnode.Name = menu.MenuName;
                        tnode.Tag = menu;
                        Font f = new System.Drawing.Font("Arial", 8, FontStyle.Regular);
                        tnode.NodeFont = f;
                        tnode.ImageKey = menu.id.ToString();
                        tnode.SelectedImageKey = menu.id.ToString();
                        ParentNode.Nodes.Add(tnode);
                        fnAddChildTree(tnode, menu.id);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

        }
        public void fnAddChildTree(TreeNode tParent, int MenueID)
        {
            try
            {
                foreach (MenuDetail menu in m_MenuDetails.Where(x => x.Parentid == MenueID).OrderBy(x=>x.DisplayPosition).ToList())
                {
                    if (menu.MenuVisible.toBool())
                    {
                        TreeNode tnode = new TreeNode(menu.MenuName);
                        switch (GlobalFunctions.LanguageCulture.ToString2())
                        {
                            case "":
                                tnode.Text = menu.MenuCaption;
                                break;
                            case "en-US":
                                tnode.Text = menu.MenuCaption;
                                break;
                            case "ar-QA":
                                tnode.Text = menu.CaptionArabic == null ? menu.MenuCaption : menu.CaptionArabic;
                                break;
                            case "fr-FR":
                                tnode.Text = menu.CaptionFrench == null ? menu.MenuCaption : menu.CaptionFrench;
                                break;
                            case "ml-IN":
                                tnode.Text = menu.CaptionMalayalam == null ? menu.MenuCaption : menu.CaptionMalayalam;
                                break;
                            case "hi-IN":
                                tnode.Text = menu.CaptionHindi == null ? menu.MenuCaption : menu.CaptionHindi;
                                break;
                            case "es-ES":
                                tnode.Text = menu.CaptionSpanish == null ? menu.MenuCaption : menu.CaptionSpanish;
                                break;
                            case "si-LK":
                                tnode.Text = menu.CaptionSinhala == null ? menu.MenuCaption : menu.CaptionSinhala;
                                break;
                        }
                        
                        tnode.Name = menu.MenuName;
                        tnode.Tag = menu;
                        Font f = new System.Drawing.Font("Arial", 8, FontStyle.Regular);
                        tnode.NodeFont = f;
                        tnode.ImageKey = menu.id.ToString();
                        tnode.SelectedImageKey = menu.id.ToString();
                        tParent.Nodes.Add(tnode);
                        fnAddChildTree(tnode, menu.id);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateEntireTree()
        {
            GlobalFunctions.LoadMenuDetails(ref db);
            m_MenuDetails = GlobalFunctions.entMenuDetails;
            CreateFavouriteContext();
            m_Modules = db.Modules.ToList();
            fnPopulateModules();
        }
        public bool isAnyActiveChild(int menuID)
        {
            bool isActive = m_MenuDetails.Where(x => x.Parentid == menuID && x.MenuVisible == true).Any();
            if (isActive)
            {
                return true;
            }
            else
            {
                foreach (MenuDetail menu in m_MenuDetails.Where(x => x.Parentid == menuID).ToList())
                {
                    isActive = isActive || isAnyActiveChild(menu.id);
                }
            }
            return isActive;
        }
        public bool isVisibleMenuInsideModule(int iModuleID)
        {
            if (m_MenuDetails.Where(x => x.FK_ModuleID == iModuleID && x.MenuVisible == true).ToList().Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void PopulateFavourites()
        {
            pnlFavourite.Controls.Clear();
            List<Favourite> entFavourites = new List<Favourite>();
            SettingsDbEntities sdb = new SettingsDbEntities();
            entFavourites = sdb.Favourites.ToList();
            foreach (Favourite favourite in entFavourites)
            {
                MenuDetail menudetail = GlobalFunctions.entMenuDetails.Where(x => x.id == favourite.id).SingleOrDefault();
                if (menudetail != null && menudetail.MenuVisible.toBool())
                {
                    FavouriteItem favouriteItem = new FavouriteItem();
                    favouriteItem.Text = favourite.FavouritePath;
                    favouriteItem.menuItem = menudetail;
                    favouriteItem.Path = favourite.FavouritePath;
                    AddToFavouriteList(favouriteItem);
                }
            }
        }
        public void AddToFavouriteList(FavouriteItem favouriteItem)
        {
            MenuDetail menudetail = (MenuDetail)favouriteItem.menuItem;
			Button btn = new Button();
			btn.BackColor = Color.Transparent;
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
            switch (GlobalFunctions.LanguageCulture.ToString2())
            {
                case "":
                    btn.Text = menudetail.MenuCaption;
                    break;
                case "en-US":
                    btn.Text = menudetail.MenuCaption;
                    break;
                case "ar-QA":
                    btn.Text = menudetail.CaptionArabic == null ? menudetail.MenuCaption : menudetail.CaptionArabic;
                    break;
                case "fr-FR":
                    btn.Text = menudetail.CaptionFrench == null ? menudetail.MenuCaption : menudetail.CaptionFrench;
                    break;
                case "ml-IN":
                    btn.Text = menudetail.CaptionMalayalam == null ? menudetail.MenuCaption : menudetail.CaptionMalayalam;
                    break;
                case "hi-IN":
                    btn.Text = menudetail.CaptionHindi == null ? menudetail.MenuCaption : menudetail.CaptionHindi;
                    break;
                case "es-ES":
                    btn.Text = menudetail.CaptionSpanish == null ? menudetail.MenuCaption : menudetail.CaptionSpanish;
                    break;
                case "si-LK":
                    btn.Text = menudetail.CaptionSinhala == null ? menudetail.MenuCaption : menudetail.CaptionSinhala;
                    break;
            }
			if(btn.Text.Length > 10)
				btn.Text = btn.Text.Substring(0, 8) + "...";
            btn.Tag = favouriteItem;
            btn.BackgroundImage = UICommon.byteArrayToImage(menudetail.Icon);
            btn.Size = new Size(75, 75);
         //   btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn.TextAlign = ContentAlignment.BottomCenter;
			btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            btn.BackgroundImageLayout = ImageLayout.Center;
            tooltips.SetToolTip(btn, favouriteItem.Path);
         //   btn.ImageAlign = ContentAlignment.TopCenter;

            btn.ContextMenu = favouriteContext;
            btn.MouseClick += (snd, e) =>
            {
                
                if (e.Button == System.Windows.Forms.MouseButtons.Right)
                {
                  
                    favouriteContext.Show(btn, e.Location);
                }
                else
                {
                    try
                    {
                        if (menudetail.isDialog.toBool())
                        {
                            if (menudetail.AssemblyName == "")
                            {
                                this.Cursor = Cursors.WaitCursor;
                                UICommon.fnActivateProcess(menudetail.ClassName, menudetail);
                                this.Cursor = Cursors.Arrow;
                            }
                            else
                            {
                                UICommon.fnActivateDialog(menudetail.AssemblyName, menudetail.ClassName);
                            }
                        }
                        else
                        {
                            if (menudetail.AssemblyName == "")
                            {
                                this.Cursor = Cursors.WaitCursor;
                                UICommon.fnActivateProcess(menudetail.ClassName, menudetail);
                                this.Cursor = Cursors.Arrow;
                            }
                            else
                            {
                                this.Cursor = Cursors.WaitCursor;
                                UICommon.fnActivateForm(menudetail.AssemblyName, menudetail.ClassName);
                                this.Cursor = Cursors.Arrow;
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            };
            pnlFavourite.Controls.Add(btn);
        }
        public void FillAllMenus()
        {
            lstAllmenus.Items.Clear();
            entAllMenuList = new List<AllMenuClass>();
             entAllMenuList = (from md in m_MenuDetails
                                                 join parent in m_MenuDetails
                                                 on md.Parentid equals parent.id
                                                 where md.isForm==true && md.MenuVisible==true && parent.MenuVisible==true
                                                 select new AllMenuClass
                                                 {
                                                     id=md.id,
                                                     Md = md,
                                                     MenuName=md.MenuName,
                                                     MenuCaption = md.MenuCaption,
                                                     Parent = parent
                                                 }).ToList();
            foreach (AllMenuClass allmenu in entAllMenuList)
            {
                switch (GlobalFunctions.LanguageCulture.ToString2())
                {
                    case "":
                        allmenu.MenuCaption =allmenu.Parent.MenuCaption + @"\" + allmenu.MenuCaption;
                        break;
                    case "en-US":
                        allmenu.MenuCaption = allmenu.Parent.MenuCaption + @"\" + allmenu.MenuCaption;
                        break;
                    case "ar-QA":
                        allmenu.MenuCaption = allmenu.Parent.CaptionArabic + @"\" + allmenu.Md.CaptionArabic;
                        break;
                    case "fr-FR":
                        allmenu.MenuCaption = allmenu.Parent.CaptionFrench + @"\" + allmenu.Md.CaptionFrench;
                        break;
                    case "ml-IN":
                        allmenu.MenuCaption = allmenu.Parent.CaptionMalayalam + @"\" + allmenu.Md.CaptionMalayalam;
                        break;
                    case "hi-IN":
                        allmenu.MenuCaption = allmenu.Parent.CaptionHindi + @"\" + allmenu.Md.CaptionHindi;
                        break;
                    case "es-ES":
                        allmenu.MenuCaption = allmenu.Parent.CaptionSpanish + @"\" + allmenu.Md.CaptionSpanish;
                        break;
                    case "si-LK":
                        allmenu.MenuCaption = allmenu.Parent.CaptionSinhala + @"\" + allmenu.Md.CaptionSinhala;
                        break;
                }
            }
            lstAllmenus.DisplayMember = "MenuCaption";
            lstAllmenus.ValueMember = "MenuName";
            bndAllmenus.DataSource = entAllMenuList;
            lstAllmenus.DataSource = bndAllmenus;
        }
        #endregion
        #region Context Menu Methods
        private void populateModuleCombo()
        {
            cmbModule.DisplayMember = "ModuleName";
            cmbModule.ValueMember = "id";
            cmbModule.DataSource = m_Modules;
        }
        private void AddorUpdateMenuDetails()
        {
            int iParentID = txtParentID.Text.ToInt32();
            if (txtParentID.Text.Trim() == "")
            {
                errPrvdr.SetError(txtParentID, "Parent ID can't be Blank!"); return;
            }
            //if (!db.MenuDetails.Where(x => x.id == iParentID).Any())
            //{
            //    errPrvdr.SetError(txtParentID, "Invalid Parent ID"); return;
            //}
            if (cmbModule.SelectedIndex == -1)
            {
                errPrvdr.SetError(cmbModule, "Invalid Module"); return;
            }
            MenuDetail menudet;
            if (NewMenue)
            {
                menudet = new MenuDetail();
                menudet.Parentid = Currentmenudetail.id;
                menudet.FK_ModuleID = Currentmenudetail.FK_ModuleID;
            }
            else
            {
                menudet = db.MenuDetails.Where(x => x.id == Currentmenudetail.id).Single();
            }
            menudet.MenuName = txtMenuName.Text;
            menudet.MenuCaption = txtMenuCaption.Text;
            menudet.DisplayPosition = txtDisplayPosition.Text.ToInt32();
            menudet.AssemblyName = txtAssemblyName.Text;
            menudet.ClassName = txtClassName.Text;
            menudet.isDialog = chkIsDialog.Checked;
            menudet.isForm = chkisForm.Checked;
            menudet.status = chkStatus.Checked;
            menudet.Parentid = txtParentID.Text.ToInt32();
            menudet.FK_ModuleID = cmbModule.SelectedValue.ToString().ToInt32();
            if (NewMenue)
            {
                db.MenuDetails.AddObject(menudet);
                pnlMenuDetails.Visible = false;
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(menudet, EntityState.Modified);
            }
            db.SaveChanges();
        }
        public void AddFavouriteDb(string sFavouritePath,int imenuid)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                if (sdb.Favourites.Where(x => x.id == imenuid).Any())
                {
                    Favourite favExisting = sdb.Favourites.Where(x => x.id == imenuid).SingleOrDefault();
                    sdb.Favourites.DeleteObject(favExisting);
                }
                Favourite favourite = new Favourite();
                favourite.id = imenuid;
                favourite.FavouritePath = sFavouritePath;
                sdb.Favourites.AddObject(favourite);
                sdb.SaveChanges();
            }
        }
        public void DeleteFromFavourite(int imenuid)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                if (sdb.Favourites.Where(x => x.id == imenuid).Any())
                {
                    Favourite favExisting = sdb.Favourites.Where(x => x.id == imenuid).SingleOrDefault();
                    sdb.Favourites.DeleteObject(favExisting);
                }
                sdb.SaveChanges();
            }
        }
        public void CreateFavouriteContext()
        {
            favouriteContext = new ContextMenu();
            favouriteContext.MenuItems.Clear();
            MenuItem favMenuItem = new MenuItem("Delete");
            favMenuItem.Click += new EventHandler(favMenuItem_Click);
            favouriteContext.MenuItems.Add(favMenuItem);
        }
        void favMenuItem_Click(object sender, EventArgs e)
        {
            if (favouriteContext.SourceControl != null)
            {
                FavouriteItem item = (FavouriteItem)((Button)favouriteContext.SourceControl).Tag;
                MenuDetail menudetail = (MenuDetail)item.menuItem;
                DeleteFromFavourite(menudetail.id);
                PopulateFavourites();
            }
           
        }
        public void CreateContextMenu()
        {
            contextmenu = new ContextMenu();
            contextmenu.MenuItems.Clear();
            MenuItem menuItemFavorite = new MenuItem("Add to Favourite");
            menuItemFavorite.Click+=new EventHandler(menuItemFavorite_Click);
            contextmenu.MenuItems.Add(menuItemFavorite);
            LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (loginUser != null && loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
            {
                MenuItem menuItemEdit = new MenuItem("Edit Menu");
                menuItemEdit.Click += new EventHandler(menuItemEdit_Click);
                contextmenu.MenuItems.Add(menuItemEdit);

                MenuItem menuItemNew = new MenuItem("New Menu");
                menuItemNew.Click += new EventHandler(menuItemNew_Click);
                contextmenu.MenuItems.Add(menuItemNew);

                MenuItem menuItemDelete = new MenuItem("Delete Menu");
                menuItemDelete.Click += new EventHandler(menuItemDelete_Click);
                contextmenu.MenuItems.Add(menuItemDelete);

                MenuItem menuItemRefresh = new MenuItem("Refresh");
                menuItemRefresh.Click += new EventHandler(menuItemRefresh_Click);
                contextmenu.MenuItems.Add(menuItemRefresh);
            }
        }
        private void ClearMenuDetails()
        {
            txtMenuName.Text = "";
            txtMenuCaption.Text = "";
            txtDisplayPosition.Text = "";
            txtAssemblyName.Text = "";
            txtClassName.Text = "";
            chkisForm.Checked = false;
            chkIsDialog.Checked = false;
            chkStatus.Checked = false;
        }
        private void fillCurrentNodeDetails(TreeNode tnode)
        {
            try
            {
                if (pnlMenuDetails.Visible)
                {
                    if (tnode.Tag == null) { return; }
                    NewMenue = false;
                    btnSave.Text = "&Update";
                    MenuDetail menudetail = (MenuDetail)tnode.Tag;
                    Currentmenudetail = menudetail;
                    CurrenttreeNode = tnode;
                    lblMenuID.Text = Currentmenudetail.id.ToString();
                    cmbModule.SelectedValue = Currentmenudetail.FK_ModuleID;
                    txtParentID.Text = Currentmenudetail.Parentid.ToString();
                    txtMenuName.Text = Currentmenudetail.MenuName;
                    txtMenuCaption.Text = Currentmenudetail.MenuCaption;
                    txtDisplayPosition.Text = Currentmenudetail.DisplayPosition.ToString();
                    txtAssemblyName.Text = Currentmenudetail.AssemblyName;
                    txtClassName.Text = Currentmenudetail.ClassName;
                    chkisForm.Checked = Currentmenudetail.isForm.toBool();
                    chkIsDialog.Checked = Currentmenudetail.isDialog.toBool();
                    chkStatus.Checked = Currentmenudetail.status.toBool();
                    
                    
                }
            }
            catch (Exception) { };
        }
        #endregion
        #region Context Menu Events
        void menuItemRefresh_Click(object sender, EventArgs e)
        {
            PopulateEntireTree();
        }
        void menuItemDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure you want to delete this Menu", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            Currentmenudetail = (MenuDetail)RightclickedNode.Tag;
            if (db.MenuDetails.Where(x => x.Parentid == Currentmenudetail.id).Any())
            {
                MessageBox.Show("Permission denied to delete Parent Menus!"); return;
            }
            
            db.DeleteObject(Currentmenudetail);
            db.SaveChanges();
           
           
        }
        void menuItemNew_Click(object sender, EventArgs e)
        {
            Currentmenudetail = (MenuDetail)RightclickedNode.Tag;
            CurrenttreeNode = RightclickedNode;
            if (Currentmenudetail.isForm.toBool() || Currentmenudetail.isDialog.toBool())
            {
                MessageBox.Show("Cannot create menu as a child of Form or Dialog Menu");
                return ;
            }
            pnlMenuDetails.Visible = true;
            ClearMenuDetails();
            txtParentID.Text = Currentmenudetail.id.ToString();
            cmbModule.SelectedValue = Currentmenudetail.FK_ModuleID;
            txtMenuName.Focus();
            NewMenue = true;
            btnSave.Text = "&Save";

            
        }
        void menuItemEdit_Click(object sender, EventArgs e)
        {
            pnlMenuDetails.Visible = true;
            txtMenuName.Focus();
            Currentmenudetail = (MenuDetail)RightclickedNode.Tag;
            cmbModule.SelectedValue = Currentmenudetail.FK_ModuleID;
            lblMenuID.Text = Currentmenudetail.id.ToString();
            txtParentID.Text = Currentmenudetail.Parentid.ToString();
            txtMenuName.Text = Currentmenudetail.MenuName;
            txtMenuCaption.Text = Currentmenudetail.MenuCaption;
            txtDisplayPosition.Text = Currentmenudetail.DisplayPosition.ToString();
            txtAssemblyName.Text = Currentmenudetail.AssemblyName;
            txtClassName.Text = Currentmenudetail.ClassName;
            chkisForm.Checked = Currentmenudetail.isForm.toBool();
            chkIsDialog.Checked = Currentmenudetail.isDialog.toBool();
            chkStatus.Checked = Currentmenudetail.status.toBool();
            CurrenttreeNode = RightclickedNode;
            NewMenue = false;
            btnSave.Text = "&Update";
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            AddorUpdateMenuDetails();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            NewMenue = false;
            pnlMenuDetails.Visible = false;
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            PopulateEntireTree();
        }
        private void txtDisplayPosition_Enter(object sender, EventArgs e)
        {
            txtDisplayPosition.SelectAll();
        }
        #endregion
 #region Private Events
        private void frmDashboard_Load(object sender, EventArgs e)
        {
            try
            {

                PopulateEntireTree();
            #if DEBUG
                populateModuleCombo();
            #endif
                CreateContextMenu();
                PopulateFavourites();
                FillAllMenus();
                int CurrentModuleID = Properties.Settings.Default.CurrentModule;
                if (CurrentModuleID != 0)
                {
                    UICommon.frmMdi.PopulateMenuesByModules(CurrentModuleID);
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        private void menuItemFavorite_Click(object sender, EventArgs e)
        {
            MenuDetail menudetail= (MenuDetail) RightclickedNode.Tag;
            if (!menudetail.isForm.toBool()) { return; }

            foreach (Button btn in pnlFavourite.Controls)
            {
                
                FavouriteItem itm=(FavouriteItem)btn.Tag;
                MenuDetail menuItm = (MenuDetail)itm.menuItem;
                if (menuItm.id == menudetail.id)
                {
                    MessageBox.Show("Menu already exist", MessageKeys.MsgApplicationName);
                    return;
                }
            }
            FavouriteItem favouriteItem=new FavouriteItem();
            favouriteItem.Text = RightclickedNode.Text;
            favouriteItem.menuItem = menudetail;
            favouriteItem.Path = RightclickedNode.FullPath.Replace(" ","");
            AddToFavouriteList(favouriteItem); 
            AddFavouriteDb(favouriteItem.Path, menudetail.id);
        }
        private void trvMenue_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
               
                RightclickedNode = e.Node;
                if (RightclickedNode.Tag is MenuDetail)
                {
                    MenuDetail menudetail = (MenuDetail)RightclickedNode.Tag;
                    contextmenu.Show(trvMenue, e.Location);

                }
               
            }
            else
            {
                #if DEBUG
                    fillCurrentNodeDetails(e.Node);
                #endif
            }
        }
        private void trvMenue_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Node.Tag != null)
                {
                    if (e.Node.Tag is MenuDetail)
                    {
                        int menuid = ((MenuDetail)e.Node.Tag).id;
                        MenuDetail md = m_MenuDetails.Where(x => x.id == menuid).Single();
                        UICommon common = new UICommon();
                        if (md.AssemblyName != "" && md.ClassName != "")
                        {
                            if (md.AssemblyName == "")
                            {
                                this.Cursor = Cursors.WaitCursor;
                                UICommon.fnActivateProcess(md.ClassName, md);
                                this.Cursor = Cursors.Arrow;
                            }
                            else
                            {
                                if (md.isDialog.toBool())
                                {
                                    UICommon.fnActivateDialog(md.AssemblyName, md.ClassName);
                                }
                                else
                                {
                                    this.Cursor = Cursors.WaitCursor;
                                    UICommon.fnActivateForm(md.AssemblyName, md.ClassName);
                                    this.Cursor = Cursors.Arrow;
                                }
                            }

                        }
                        else if(md.ClassName!="")
                        {
                            UICommon.fnActivateProcess(md.ClassName, md);
                        }
                    }
                    else if (e.Node.Tag is Module)
                    {
                        int ModuleID = ((Module)e.Node.Tag).id;
                        UICommon.frmMdi.PopulateMenuesByModules(ModuleID);


                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            bndAllmenus.DataSource = entAllMenuList.Where(x => x.MenuCaption.ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
        }
        private void lstAllmenus_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstAllmenus.SelectedItem != null)
            {
                AllMenuClass allmenuclass= (AllMenuClass)lstAllmenus.SelectedItem;
                MenuDetail menudetail = allmenuclass.Md;
                UICommon common = new UICommon();
                if (menudetail.AssemblyName == "")
                {
                    this.Cursor = Cursors.WaitCursor;
                    UICommon.fnActivateProcess(menudetail.ClassName,menudetail);
                    this.Cursor = Cursors.Arrow;
                }
                else
                {
                    if (menudetail.isDialog.toBool())
                    {
                        UICommon.fnActivateDialog(menudetail.AssemblyName, menudetail.ClassName);
                    }
                    else
                    {
                        this.Cursor = Cursors.WaitCursor;
                        UICommon.fnActivateForm(menudetail.AssemblyName, menudetail.ClassName, menudetail);
                        this.Cursor = Cursors.Arrow;
                    }
                }
            }
        }
        private void txtDisplayPosition_KeyDown(object sender, KeyEventArgs e)
        {
          
        }
        private void trvMenue_AfterSelect(object sender, TreeViewEventArgs e)
        {
            fillCurrentNodeDetails(e.Node);
        }
        
 #endregion

        private void lnkEmployeeName_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(DashboardSingleton.Instance.lnkEmployeeName.Tag==null){return;}
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_Employee).Any())
            {
                MessageBox.Show("You do not have the privilege to open Employee!", MessageKeys.MsgApplicationName);
                return;
            }
            atACCContextEntities db = atContext.CreateContext();
            MenuDetail md = db.MenuDetails.Where(x => x.id == (int)EnContextID.ADM_Employee).FirstOrDefault();
            if (md != null)
            {
                ANIHelper _anihelper = new ANIHelper();
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                frm.Show();
                frm.ReLoadData(DashboardSingleton.Instance.lnkEmployeeName.Tag.ToInt32());
                frm.onPopulate();
               
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

      









    }
}
