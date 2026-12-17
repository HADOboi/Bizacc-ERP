using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.HTL.ORM;
using atACCFramework.BaseClasses;

namespace atACC.HTL.UI
{
    public partial class RoomHistoryView : FormBase
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public RoomHistoryView()
        {
            InitializeComponent();
            dg.AutoGenerateColumns = false;
            
        }
        private void LoadData()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataSet ds = sqlHelper.ExecuteProcedure("SPHTL_RoomHistory", new List<System.Data.SqlClient.SqlParameter>
            {
                new System.Data.SqlClient.SqlParameter("roomID", RoomId)
            });
            dg.DataSource = ds.Tables[0];
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void RoomHistoryView_Load(object sender, EventArgs e)
        {
            lblRoomNo.Text = RoomName;
            LoadData();
        }

        private void RoomHistoryView_Shown(object sender, EventArgs e)
        {
            dg.ClearSelection();
        }
    }
}
