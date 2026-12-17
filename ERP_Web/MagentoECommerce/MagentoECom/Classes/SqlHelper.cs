using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;


namespace MagentoECom
{
    public class SqlHelper : IDisposable
    {
        SqlTransaction _Transaction;
        public List<SqlParameter> SqlParameters { get; set; }
        public string SPName { get; set; }
        SqlConnection _conn;
        public SqlHelper()
        {


        }
        public void BeginTrans()
        {
            _conn = new SqlConnection(getConnectionString());
            _conn.Open();
            _Transaction = _conn.BeginTransaction();
        }
        public void CommitTrans()
        {
            if(_Transaction != null)
            {
                _Transaction.Commit();
                if (_conn != null && _conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }
        public void RollbackTrans()
        {
            if (_Transaction != null)
            {
                _Transaction.Rollback();
                if (_conn != null && _conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }
        public DataSet ExecuteProcedure()
        {
            try
            {
                return ExecuteProcedure(SPName, SqlParameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet ExecuteProcedure(string _spName)
        {
            try
            {
                return ExecuteProcedure(_spName, SqlParameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet ExecuteProcedure(List<SqlParameter> _sqlParameters)
        {
            try
            {
                return ExecuteProcedure(SPName, _sqlParameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string getConnectionString()
        {
            try
            {
                return System.Configuration.ConfigurationManager.ConnectionStrings["ERPDb"].ConnectionString; ;
            }
            catch (Exception)
            {
                return "";
            }
        }
        
        public int ExecuteNonQuery(string sql)
        {
            using (SqlConnection conn = new SqlConnection(getConnectionString()))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text; cmd.CommandTimeout = 0;
                    return cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public int ExecuteNonQuery(string sql, SqlConnection conn)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.Text; cmd.CommandTimeout = 0;
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int ExecuteNonQuery(string sql, SqlTransaction _trans)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, _trans.Connection);
                cmd.CommandType = CommandType.Text; cmd.CommandTimeout = 0;
                cmd.Transaction = _trans;
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FillData(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(getConnectionString()))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text; cmd.CommandTimeout = 0;
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(dt);
                    return dt;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public string ExecuteScalar(string sql)
        {
            string sResult = "";
            using (SqlConnection conn = new SqlConnection(getConnectionString()))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text; cmd.CommandTimeout = 0;
                    object objResult = cmd.ExecuteScalar();
                    if (objResult != null)
                    {
                        sResult = objResult.ToString();
                    }
                    return sResult;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public DataSet ExecuteProcedure(string _spName, List<SqlParameter> _sqlParameters)
        {
            SPName = _spName;
            SqlParameters = _sqlParameters;
            DataSet ds = new DataSet();
            try
            {
                if (SPName == "") { throw new Exception("Stored Procedure Name Must be Supplied"); }
                if (_Transaction == null)
                {
                    using (SqlConnection conn = new SqlConnection(getConnectionString()))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = SPName;
                        if (SqlParameters != null)
                        {
                            foreach (SqlParameter par in SqlParameters)
                            {
                                cmd.Parameters.Add(par);
                            }
                        }
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(ds);
                        conn.Close();
                    }
                }
                else
                {
                    SqlCommand cmd = new SqlCommand
                    {
                        Connection = _Transaction.Connection,
                        Transaction = _Transaction,
                        CommandTimeout = 0,
                        CommandType = CommandType.StoredProcedure,
                        CommandText = SPName
                    };
                    if (SqlParameters != null)
                    {
                        foreach (SqlParameter par in SqlParameters)
                        {
                            cmd.Parameters.Add(par);
                        }
                    }
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(ds);
                }
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Dispose()
        {
            if(_Transaction != null)
            {
                if (_Transaction.Connection != null)
                {
                    if (_Transaction.Connection.State == ConnectionState.Open)
                        _Transaction.Connection.Close();
                    _Transaction.Connection.Dispose();
                }
                _Transaction.Dispose();
            }
            if (_conn != null)
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
                _conn.Dispose();
            }
        }
    }
}
