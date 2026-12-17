using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
    public partial class atPOSItem : UserControl
    {
        public event POSItemClickEventHandler POSItemClick;
        public event POSItemRemoveEventHandler POSRemoveItem;
        private string _NumberFormat;
#region Public Properties

        public string NumberFormat {
            get
            {
                return _NumberFormat;
            }
            set
            {
               _NumberFormat=value;
               lblQty.Format = _NumberFormat;
               lblRate.Format = _NumberFormat;
               lblTotal.Format = _NumberFormat;
            }
        }
        public POSDTL posdtl { get; set; }
#endregion
#region Constructor
        public atPOSItem()
        {
            InitializeComponent();
            POSItemClick += new POSItemClickEventHandler(atPOSItem_POSItemClick);
            POSRemoveItem += new POSItemRemoveEventHandler(atPOSItem_POSRemoveItem);
           
            
        }

        void atPOSItem_POSRemoveItem(object source, POSRemoveItemEventArgs e)
        {
            
        }

        void atPOSItem_POSItemClick(object source, POSItemClickEventArgs e)
        {
            
        }
#endregion
        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        #endregion
        #region public Methods
        public void BindItem()
        {
            lblProductName.Text = posdtl.ProductName;
            lblQty.Value = posdtl.Qty.ToDecimal();
            if (posdtl.FK_UnitID==null)
            {
                lblUnit.Visible = false;
                lblUnitCap.Visible = false;
            }
            else
            {
               
                lblUnit.Visible = true;
                lblUnitCap.Visible = true;
                lblUnit.Text = posdtl.UnitName;
            }
            lblRate.Value = posdtl.Rate.ToDecimal();
            lblTotal.Value = posdtl.NetAmount.ToDecimal();
        }
        public void BindItem(POSDTL _posdtl)
        {
            posdtl = _posdtl;
            BindItem();
        }
        #endregion
        private void pnlMain_Click(object sender, EventArgs e)
        {
            POSItemClickEventArgs posItemClickArgs = new POSItemClickEventArgs();
            posItemClickArgs.CurrentItemClass = posdtl;
            posItemClickArgs.CurrentItem = this;
            POSItemClick(sender, posItemClickArgs);
        }
        private void pnlDelete_Click(object sender, EventArgs e)
        {
            POSRemoveItemEventArgs posRemoveArgs = new POSRemoveItemEventArgs();
            posRemoveArgs.Currentposdtl = posdtl;
            posRemoveArgs.CurrentItem = this;
            POSRemoveItem(sender, posRemoveArgs);
        }

        private void lblProductName_Click(object sender, EventArgs e)
        {
            pnlMain_Click(sender, e);
        }

        private void lblRateCap_Click(object sender, EventArgs e)
        {
            pnlMain_Click(sender, e);
        }

        private void lblRate_Click(object sender, EventArgs e)
        {
            pnlMain_Click(sender, e);
        }

        private void lblQtyCap_Click(object sender, EventArgs e)
        {
            pnlMain_Click(sender, e);
        }

        private void lblQty_Click(object sender, EventArgs e)
        {
            pnlMain_Click(sender, e);
        }

        private void lblUnitCap_Click(object sender, EventArgs e)
        {
            pnlMain_Click(sender, e);
        }

        private void atPOSItem_Enter(object sender, EventArgs e)
        {
            
        }

        private void atPOSItem_Leave(object sender, EventArgs e)
        {
            
        }
    }
}
