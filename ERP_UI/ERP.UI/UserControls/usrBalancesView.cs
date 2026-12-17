using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework;
using atACCFramework.Common;
using atACCORM;
using System.Data.SqlClient;
using atACC.CommonExtensions;
using System.Drawing.Drawing2D;

namespace atACC.UI.UserControls
{
    public partial class usrBalancesView : UserControl
    {
        public string spName { get; set; }
        public string m_NumberFormat;
        public usrBalancesView()
        {
            DoubleBuffered = true;
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            colBalance.DefaultCellStyle.Format = m_NumberFormat;
            lbltotal.Format = m_NumberFormat;
            dgDetails.Columns[colName.Name].HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
            dgDetails.Columns[colBalance.Name].HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
        }
        public void fnPopulateBalances(string _spName)
        {
            spName = _spName;
            fnPopulateBalances();
        }
        public void fnPopulateBalances()
        {
            if (spName == "") { return; }
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            ds = _sqlhelper.ExecuteProcedure(spName, sqlParameters);
            
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
            lbltotal.Value = ds.Tables[0].Compute("sum(Balance)", "").ToString().ToDecimal();

        }
        private void lblERPCap_Click(object sender, EventArgs e)
        {

        }
        
        protected override void OnPaint(PaintEventArgs e)
        {
            //base.OnPaint(e);
            //int iCurve = 20;
            //Rectangle Rect = new Rectangle(0, 0, this.Width, this.Height);
            //GraphicsPath GraphPath = new GraphicsPath();
            //GraphPath.AddArc(Rect.X, Rect.Y, iCurve, iCurve, 180, 90);
            //GraphPath.AddArc(Rect.X + Rect.Width - iCurve, Rect.Y, iCurve, iCurve, 270, 90);
            //GraphPath.AddArc(Rect.X + Rect.Width - iCurve, Rect.Y + Rect.Height - iCurve, iCurve, iCurve, 0, 90);
            //GraphPath.AddArc(Rect.X, Rect.Y + Rect.Height - iCurve, iCurve, iCurve, 90, 90);
            //this.Region = new Region(GraphPath);
        }
        private void usrBalancesView_Paint(object sender, PaintEventArgs e)
        {
            //Graphics graphics = e.Graphics;

            //Rectangle gradientRectangle = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

            //Brush b = new LinearGradientBrush(gradientRectangle, Color.DarkSlateBlue, Color.MediumPurple, 0.0f);

            //graphics.SmoothingMode = SmoothingMode.HighQuality;
            //graphics.FillRoundedRectangle(b, gradientRectangle, 35);
        }
        
        protected override void InitLayout()
        {
            base.InitLayout();
            dgDetails.CurrentCell = null;
        }
    }
}
