using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace ApplyIcons
{
    public partial class frmApplyIcons : Form
    {
        TreeNode CurrentTreeNode;
        atACCNetProjectEntities db;
        List<MenuDetails> m_MenuDetails;
        List<Modules> m_Modules;
        public frmApplyIcons()
        {
            InitializeComponent();
            db = new atACCNetProjectEntities();
        }
        public void fnPopulateModules()
        {
            try
            {
                m_Modules = db.Modules.ToList();
                trvMenue.Nodes.Clear();
                foreach (Modules module in m_Modules.ToList())
                {
                    TreeNode tnode = new TreeNode();
                    tnode.Tag = module;
                    tnode.Expand();
                    Font f = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                    tnode.NodeFont = f;
                    string lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                    tnode.Text = lineAlignedLeft;
                    trvMenue.Nodes.Add(tnode);
                    fnPopulateMenus(tnode, module.id);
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
                foreach (MenuDetails menu in m_MenuDetails.Where(x => x.FK_ModuleID == ModuleID && x.Parentid == 0).OrderBy(x => x.DisplayPosition).ToList())
                {
                    TreeNode tnode = new TreeNode(menu.MenuName);
                    tnode.Text = menu.MenuCaption;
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
            catch (Exception)
            {

                throw;
            }

        }
        public void fnAddChildTree(TreeNode tParent, int MenueID)
        {
            try
            {
                foreach (MenuDetails menu in m_MenuDetails.Where(x => x.Parentid == MenueID).OrderBy(x => x.DisplayPosition).ToList())
                {
                    TreeNode tnode = new TreeNode(menu.MenuName);
                    tnode.Text = menu.MenuCaption;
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
            catch (Exception)
            {
                throw;
            }
        }
        public byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }

        public Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }
        private void frmApplyIcons_Load(object sender, EventArgs e)
        {
            m_MenuDetails = db.MenuDetails.ToList();
            m_Modules = db.Modules.ToList();
            AddImages();
            fnPopulateModules();
            
        }
        private void AddImages()
        {
            imageList.Images.Clear();
            foreach(MenuDetails md in m_MenuDetails.OrderBy(x=>x.id).ToList())
            {
                if(md.Icon!=null)
                {
                    imageList.Images.Add(md.id.ToString(), byteArrayToImage(md.Icon));
                }
            }
            trvMenue.ImageList = imageList;
        }
        private void cmdBrowse_Click(object sender, EventArgs e)
        {
            
            if (opnDilg.ShowDialog() == DialogResult.OK)
            {
                picIcons.ImageLocation = opnDilg.FileName;
            }
        }

        private void trvMenue_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is MenuDetails)
            {
                CurrentTreeNode = e.Node;
                MenuDetails menudet = (MenuDetails)CurrentTreeNode.Tag;
                lblPath.Text = CurrentTreeNode.FullPath.Replace(" ","");
                if (menudet.Icon != null)
                {
                    picIcons.Image = byteArrayToImage(menudet.Icon);
                }
                else
                {
                    picIcons.Image = null;
                }
            }
        }

        private void cmdApply_Click(object sender, EventArgs e)
        {
            if (CurrentTreeNode == null) { return; }
            if (CurrentTreeNode.Tag is MenuDetails)
            {
                MenuDetails menudet = (MenuDetails)CurrentTreeNode.Tag;
                if (picIcons.Image != null)
                {
                    menudet.Icon = imageToByteArray(picIcons.Image);
                    imageList.Images.Add(menudet.id.ToString(), picIcons.Image);
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (MenuDetails md in m_MenuDetails)
                {
                    db.ObjectStateManager.ChangeObjectState(md, EntityState.Modified);
                }
                db.SaveChanges();
                MessageBox.Show("Settings Applied...");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            AddImages();
            fnPopulateModules();
        }
    }
}
