using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using LocalORM;
using atACCORM;
using System.Data.SqlClient;
using atACC.CommonExtensions;
using atACCFramework.UserControls;
namespace atACC.Common
{
    public partial class AssignShortCutView : BFormBase
    {
        List<MenuDetail> menuDetails;
        List<ShortCustList> shortCuts;
        atACCContextEntities db;
        
        public AssignShortCutView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            menuDetails = db.MenuDetails.Where(x=>x.isForm==true
            && ( x.AssemblyName=="atACC.ANI.Transactions"
            || x.AssemblyName== "atACC.ADM.Masters")
            ).OrderBy(x => x.id).ToList();
            shortCuts = db.ShortCustLists.OrderBy(x => x.shortcutName).ToList();
            PopulateShortCuts();
            BindGrid();
        }
        private void PopulateShortCuts()
        {
            colShortCut.DataSource = shortCuts;
            colShortCut.DisplayMember = "Description";
            colShortCut.ValueMember = "id";
        }
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = null;
            dgDetails.DataSource = menuDetails;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {

                foreach (MenuDetail md in menuDetails)
                {
                    db.ObjectStateManager.ChangeObjectState(md, EntityState.Modified);
                }
                db.SaveChanges();
                MessageBox.Show("Short cuts assigned!");
                this.DialogResult = DialogResult.OK;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.DialogResult = DialogResult.Cancel;
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
