using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;

namespace atACC.ANI.Transactions
{
    public partial class NewBatchView : DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        Product entProduct;
        List<Product> entProducts;
        #endregion

        public NewBatchView()
        {
            InitializeComponent();
            
        }
        #region private Methods
        public virtual void InitialiseEntSets()
        {
            entProducts = db.Products.ToList();
        }
        #endregion
        public void PopulateProduct()
        {
            CmbProduct.DataSource = db.Products.ToList();
            CmbProduct.DisplayMember = "Name";
            CmbProduct.ValueMember = "id";
        }

        private void NewBatchView_atInitialise()
        {
            db = new atACCContextEntities();
            entProduct = new Product();
        }

        private bool NewBatchView_atValidate(object source)
        {
            if (CmbProduct.Text == "") { errProvider.SetError(CmbProduct, MessageKeys.MsgChooseProductGroup.GetMsg()); return false; }
            if (txtBatch.Text == "") { errProvider.SetError(txtBatch, MessageKeys.MsgChooseProductGroup.GetMsg()); return false; }
            if (txtManfDate.Text == "") { errProvider.SetError(txtManfDate, MessageKeys.MsgChooseProductGroup.GetMsg()); return false; }
            if (txtExpDate.Text == "") { errProvider.SetError(txtExpDate, MessageKeys.MsgChooseProductGroup.GetMsg()); return false; }
            return true;
        }

        






    }
}
