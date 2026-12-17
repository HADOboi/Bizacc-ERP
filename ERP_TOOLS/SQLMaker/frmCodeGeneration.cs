using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace atACC.Tools
{
    public partial class frmCodeGeneration : Form
    {
        public const string Const_id = "id";
        public const string Const_iVersion = "iVersion";
        public const string Const_cAction = "cAction";
        public const string Const_CreatedDate = "CreatedDate";
        public const string Const_ModifiedDate = "ModifiedDate";
        public const string Const_ContextID = "ContextID";
        public const string Const_LoginUserID = "LoginUserID";
        public const string Const_LocationID = "LocationID";
        public const string Const_TransactionID = "TransactionID";
        public StringBuilder FinalQry;
        public frmCodeGeneration()
        {
            InitializeComponent();
            sConnectionString = @"Data Source= HP\SQLEXPRESS_2014;Initial Catalog=Development;Persist Security Info=True;User ID=atuser;Password=at123";
        }
        string sConnectionString = "";
        #region Private Variable
        DataTable dt_Columns;
        private string m_LogTableName;
        #endregion
        #region Private Methods
       
        public void BindToGrid()
        {
            dgTableColumns.AutoGenerateColumns = false;
            bindData.DataSource = null;
            dgTableColumns.DataSource = null;
            bindData.DataSource = dt_Columns;
            dgTableColumns.DataSource = bindData;
        }
        public void FillAllTables()
        {
            DataTable dt=new DataTable();
			string sTbl;
            using (SqlConnection connection = new SqlConnection(sConnectionString))
            {
                connection.Open();
                dt = connection.GetSchema("Tables");
            }
			dt.DefaultView.Sort = "TABLE_NAME";

			for ( int i = 0 ; i < dt.Rows.Count ; i++ )
			{
				sTbl = dt.Rows[i]["TABLE_NAME"].ToString();	
				if ( !chkShowLog.Checked && sTbl.Substring( sTbl.Length - 4 ) == "_Log"  )
				{
					dt.Rows.RemoveAt( i );
					i--;
				}
				else if(txtSearch.Text.Trim() != "" && !sTbl.ToUpper().Contains(txtSearch.Text.ToUpper()))
				{
					dt.Rows.RemoveAt(i);
					i--;
				}
				else if ( sTbl.Substring( 0,2 ) != "TB" )
				{
					dt.Rows.RemoveAt( i );
					i--;
				}
			}
			dt.AcceptChanges();

            cbTableName.DataSource = dt;
            cbTableName.DisplayMember = "TABLE_NAME";
            cbTableName.ValueMember = "TABLE_NAME";
			lblTableCount.Text = "Table Count:  " + cbTableName.Items.Count.ToString();
			
        }
        private void fillTableDetails(string TableName)
        {
            var arTab = TableName.Split('_');
            if (arTab.Length > 2) { txtEntityName.Text = arTab[2].ToString(); }
            using (SqlConnection connection = new SqlConnection(sConnectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "spGetTableDesign";
                    command.CommandTimeout = 0;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlParameter parameter = new SqlParameter("TableName", SqlDbType.VarChar);
                    parameter.Value = TableName;
                    command.Parameters.Add(parameter);
                    SqlDataAdapter dad = new SqlDataAdapter(command);
                    dt_Columns = new DataTable();
                    dad.Fill(dt_Columns);
                }
            }
            BindToGrid();


        }
        public bool isNotFwkColumn(string ColumnName)
        {
            if (ColumnName == Const_id) { return false; }
            if (ColumnName == Const_iVersion) { return false; }
            if (ColumnName == Const_cAction) { return false; }
            if (ColumnName == Const_ContextID) { return false; }
            if (ColumnName == Const_CreatedDate) { return false; }
            if (ColumnName == Const_ModifiedDate) { return false; }
            if (ColumnName == Const_LoginUserID) { return false; }
            if (ColumnName == Const_LocationID) { return false; }
            if (ColumnName == Const_TransactionID) { return false; }
            return true;
        }
        public void CreateLogTable()
        {
            m_LogTableName = cbTableName.SelectedValue.ToString() + "_Log";
            StringBuilder sql = new StringBuilder();
            sql.Length = 0;
            //sql.Append(" IF EXISTS (SELECT * FROM sys.objects WHERE  name = '" + m_LogTableName + "')" + Environment.NewLine);
            //sql.Append(" DROP TABLE " + m_LogTableName + Environment.NewLine);
            //sql.Append(" GO " + Environment.NewLine);

            //sql.Append(" IF  NOT EXISTS (SELECT * FROM sys.objects ");
            //sql.Append(" WHERE object_id = OBJECT_ID(N'" + m_LogTableName + "') AND type in (N'U'))");
            //sql.Append(Environment.NewLine);
            //sql.Append(" BEGIN ");
            sql.Append(Environment.NewLine);
            sql.Append("Create Table " + m_LogTableName + Environment.NewLine);
            sql.Append("(" + Environment.NewLine);
            sql.Append(Const_id + " int IDENTITY(1,1) NOT NULL primary key ,\n");
            sql.Append(Const_TransactionID + " int NULL," + Environment.NewLine);
            sql.Append(Const_iVersion + " int NULL," + Environment.NewLine);
            sql.Append(Const_cAction + " char(10) NULL," + Environment.NewLine);
            sql.Append(Const_CreatedDate + " datetime NULL," + Environment.NewLine);
            sql.Append(Const_ModifiedDate + " datetime NULL," + Environment.NewLine);
            sql.Append(Const_ContextID + " int NULL," + Environment.NewLine);
            sql.Append(Const_LoginUserID + " int NULL," + Environment.NewLine);
            sql.Append(Const_LocationID + " int NULL," + Environment.NewLine);
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append(dr["ColumnName"].ToString() + " " + dr["DataType"].ToString() + " NULL");
                sql.Append("," + Environment.NewLine);
            }
            sql.Remove(sql.Length - 3,1);
            sql.Append(")");
            sql.Append(Environment.NewLine);
            //sql.Append(" END " + Environment.NewLine);
            sql.Append(" GO " + Environment.NewLine);   
            FinalQry.Append(sql.ToString());
        }
        public void CreateInsertSP()
        {
            string spName = "spInsert" + txtEntityName.Text;
            string sTableName=cbTableName.SelectedValue.ToString();
            m_LogTableName = cbTableName.SelectedValue.ToString() + "_Log";

            StringBuilder sql = new StringBuilder();
            sql.Length = 0;
            sql.Append(" IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '" + spName + "')" + Environment.NewLine);
            sql.Append(" DROP PROCEDURE " + spName + Environment.NewLine);
            sql.Append(" GO " + Environment.NewLine);
            sql.Append("Create Procedure " + spName + Environment.NewLine);
            sql.Append("(" +Environment.NewLine);
            sql.Append("@" + Const_ContextID + " int," + Environment.NewLine);
            sql.Append("@" + Const_LoginUserID + " int," + Environment.NewLine);
            sql.Append("@" + Const_LocationID + " int" + Environment.NewLine);
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append(",@" + dr["ColumnName"].ToString() + " " + dr["DataType"].ToString());
                sql.Append(Environment.NewLine);
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" AS " + Environment.NewLine);
            sql.Append(" BEGIN " + Environment.NewLine);
            sql.Append(" " + Environment.NewLine);
            sql.Append(" insert into " + sTableName);
            sql.Append("(");
            sql.Append("iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append("," + dr["ColumnName"].ToString());
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" values(");
            sql.Append("1,'A',GETDATE(),GETDATE(),@ContextID,@LoginUserID,@LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append(",@" + dr["ColumnName"].ToString());
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" declare @id int " + Environment.NewLine);
            sql.Append(" select @id=id from " + sTableName);
            sql.Append(" where @@rowcount > 0 and id=SCOPE_IDENTITY() ");
            sql.Append(Environment.NewLine);
            sql.Append(" select id from " + sTableName + " where @@ROWCOUNT>0 and id=@id ");
            sql.Append(Environment.NewLine);
            // Insert Hystory
            sql.Append(" insert into " + m_LogTableName);
            sql.Append("(");
            sql.Append("TransactionID,iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append("," + dr["ColumnName"].ToString());
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" values(@id,1,'A',GETDATE(),GETDATE(),@ContextID,@LoginUserID,@LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append(",@" + dr["ColumnName"].ToString());
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" " + Environment.NewLine);
            sql.Append(" END " + Environment.NewLine);
            sql.Append(" GO ");
            sql.Append(Environment.NewLine);
            FinalQry.Append(sql.ToString());

        }
        public void CreateUpdateSP()
        {
            string spName = "spUpdate" + txtEntityName.Text;
            string sTableName = cbTableName.SelectedValue.ToString();
            
            StringBuilder sql = new StringBuilder();
            sql.Length = 0;
            sql.Append(" IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '" + spName + "')" + Environment.NewLine);
            sql.Append(" DROP PROCEDURE " + spName + Environment.NewLine);
            sql.Append(" GO " + Environment.NewLine);
            sql.Append("Create Procedure " + spName + Environment.NewLine);
            sql.Append("(" + Environment.NewLine);
            sql.Append("@" + Const_id + " int," + Environment.NewLine);
            sql.Append("@" + Const_ContextID + " int," + Environment.NewLine);
            sql.Append("@" + Const_LoginUserID + " int," + Environment.NewLine);
            sql.Append("@" + Const_LocationID + " int" + Environment.NewLine);
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append(",@" + dr["ColumnName"].ToString() + " " + dr["DataType"].ToString());
                sql.Append(Environment.NewLine);
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" AS " + Environment.NewLine);
            sql.Append(" BEGIN " + Environment.NewLine);
            sql.Append(" " + Environment.NewLine);
            sql.Append(" declare @newVersion int " + Environment.NewLine);
            sql.Append(" select @newVersion=iVersion+1 from " + sTableName + " where id=@id " + Environment.NewLine);
            sql.Append(" update " + sTableName + " set ");
            sql.Append(" iVersion=@newVersion,cAction='U',ModifiedDate=GETDATE(),ContextID=@ContextID,LoginUserID=@LoginUserID,LocationID=@LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append("," + dr["ColumnName"].ToString() + "=@" + dr["ColumnName"].ToString());
                sql.Append(Environment.NewLine);
            }
            sql.Append(" where id=@id ");
            sql.Append(Environment.NewLine);
            // Insert Hystory
            sql.Append(" insert into " + m_LogTableName);
            sql.Append("(");
            sql.Append("TransactionID,iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append("," + dr["ColumnName"].ToString());
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" values(@id,@newVersion,'U',GETDATE(),GETDATE(),@ContextID,@LoginUserID,@LocationID");
            foreach (DataRow dr in dt_Columns.Rows)
            {
                sql.Append(",@" + dr["ColumnName"].ToString());
            }
            sql.Append(")" + Environment.NewLine);
            sql.Append(" END " + Environment.NewLine);
            sql.Append(" GO ");
            sql.Append(Environment.NewLine);
            FinalQry.Append(sql.ToString());
        }
        public void CreateDeleteSP()
        {
            string spName = "spDelete" + txtEntityName.Text;
            string sTableName = cbTableName.SelectedValue.ToString();

            StringBuilder sql = new StringBuilder();
            sql.Length = 0;
            sql.Append(" IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '" + spName + "')" + Environment.NewLine);
            sql.Append(" DROP PROCEDURE " + spName + Environment.NewLine);
            sql.Append(" GO " + Environment.NewLine);
            sql.Append(" Create procedure " + spName + Environment.NewLine);
            sql.Append("(" + Environment.NewLine);
            sql.Append("@id int" + Environment.NewLine);
            sql.Append(")");
            sql.Append(" as " + Environment.NewLine);
            sql.Append(" Begin " + Environment.NewLine);
            sql.Append(" declare @newVersion int " + Environment.NewLine);
            sql.Append(" select @newVersion=iVersion from  " + sTableName + " where id=@id " + Environment.NewLine);
            sql.Append(" delete from " + sTableName + " where id=@id " + Environment.NewLine);
            sql.Append(" UPDATE " + m_LogTableName + " SET cAction='D' where TransactionID=@id and iVersion=@newVersion " + Environment.NewLine);
            sql.Append(" END " + Environment.NewLine);
            FinalQry.Append(sql.ToString());

        }
        public string getFormattedDataType(string DataType, string Length)
        {
            string sFormattedType = "";
            switch (DataType)
            {
                case "System.String":
                    sFormattedType = "varchar(" + Length + ")";
                    break;
                case "System.Int32":
                    sFormattedType = "int";
                    break;
                case "System.Boolean":
                    sFormattedType = "bit";
                        break;
                case "System.Decimal":
                        sFormattedType = "decimal(24,8)";
                        break;
                case "System.Int16":
                        sFormattedType = "smallint";
                        break;
                case "System.DateTime":
                        sFormattedType = "datetime";
                        break;
                
                
            }
            return sFormattedType;
        }
        public void GenerateSPsQry()
        {
            FinalQry = new StringBuilder();
            FinalQry.Length = 0;
            CreateInsertSP();
            CreateUpdateSP();
            CreateDeleteSP();
            frmGeneratedQry frm = new frmGeneratedQry();
            frm.rchGeneratedQry.Text = FinalQry.ToString();
            frm.Show();
        }
        public void GenerateLogQry()
        {
            FinalQry = new StringBuilder();
            FinalQry.Length = 0;
            CreateLogTable();
            frmGeneratedQry frm = new frmGeneratedQry();
            frm.rchGeneratedQry.Text = FinalQry.ToString();
            frm.Show();
        }
        #endregion
        private void frmCodeGeneration_Load(object sender, EventArgs e)
        {
            FillAllTables();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {

            GenerateSPsQry();
        }

        private void cbTableName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if(cbTableName.SelectedValue != null)
                    fillTableDetails(cbTableName.SelectedValue.ToString());
            }
            catch (Exception) { }
        }

       

		private void chkShowLog_CheckedChanged(object sender, EventArgs e)
		{
			cbTableName.DataSource = null;
			cbTableName.Items.Clear();
			FillAllTables();
			
			
		}

        private void cbTableName_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void cbTableName_KeyDown_1(object sender, KeyEventArgs e)
        {

        }

		private void txtSearch_Leave(object sender, EventArgs e)
		{
			cbTableName.DataSource = null;
			cbTableName.Items.Clear();
			FillAllTables();
		}

        private void btnGenerateLog_Click(object sender, EventArgs e)
        {
            GenerateLogQry();
        }
    }
}
