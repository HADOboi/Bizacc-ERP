using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class MastersView : Form
    {
        public MastersView()
        {
            InitializeComponent();
        }

        private void btnFloorCreation_Click(object sender, EventArgs e)
        {
            FloorView frm = new FloorView();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnTable_Click(object sender, EventArgs e)
        {
            TableView frm = new TableView();
            frm.ShowDialog();
        }

        private void flowpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnWaiter_Click(object sender, EventArgs e)
        {
            WaiterView frm = new WaiterView();
            frm.ShowDialog();
        }

        private void btnDeliveryman_Click(object sender, EventArgs e)
        {
            DeliveryManView frm = new DeliveryManView();
            frm.ShowDialog();
        }

        private void btnModifiers_Click(object sender, EventArgs e)
        {
            ProductModifierView frm = new ProductModifierView();
            frm.ShowDialog();
        }
    }
}
