using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.CRM.UI.Graphs
{
    public partial class atDealWinEmployee : UserControl
    {
        #region Constructor
        public atDealWinEmployee()
        {
            InitializeComponent();
        }
        #endregion

        #region Public Properties
        public int EmployeeID { set; get; }
        public new string EmployeeName { set { lblEmployeeName.Text = value; } get { return lblEmployeeName.Text; } }
        public new string WinDealCount { set { lblNoOfDeal.Text = value; } get { return lblNoOfDeal.Text; } }
        public Image EmployeeImage { set { picEmployeeImage.BackgroundImage = value; } } 
        public event EventHandler fnClick;
        #endregion
    }
}
