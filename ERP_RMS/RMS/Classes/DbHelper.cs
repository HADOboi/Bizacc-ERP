using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace RMS
{
    public class DbHelper
    {
        public static string sConnectionstring { get; set; }
        public static string sSqlUserName  = "atuser";
        public static string sSqlPassword  = "at123";
        public static int ExecuteNonQuery(string sql)
        {
            using(SqlConnection conn=new SqlConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand command = new SqlCommand(sql);
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 0;
                    command.Connection = conn;
                    return command.ExecuteNonQuery();
                }
                catch(Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public static int ExecuteNonQuery(string Sql, SqlTransaction Tr,List<SqlParameter> _parameters)
        {
            try
            {
                SqlCommand Cmd = new SqlCommand(Sql, Tr.Connection, Tr);
                Cmd.CommandTimeout = 0;
                foreach(SqlParameter _para in _parameters)
                {
                    Cmd.Parameters.Add(_para);
                }
                return Cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int ExecuteNonQuery(string Sql, SqlTransaction Tr)
        {
            try
            {
                SqlCommand Cmd = new SqlCommand(Sql, Tr.Connection, Tr);
                Cmd.CommandTimeout = 0;
                return Cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static SqlDataReader ExecuteReader(string Sql)
        {
            using (SqlConnection conn = new SqlConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand Cmd = new SqlCommand(Sql, conn);
                    Cmd.CommandTimeout = 0;
                    return Cmd.ExecuteReader();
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
        public static SqlDataReader ExecuteReader(string Sql, SqlTransaction Tr)
        {
            try
            {
                SqlCommand Cmd = new SqlCommand(Sql, Tr.Connection, Tr);
                Cmd.CommandTimeout = 0;
                return Cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string ExecuteScalar2(string Sql)
        {
            object obj = ExecuteScalar(Sql);
            if (obj != null)
            {
                return obj.ToString();
            }
            else
            {
                return "";
            }
        }
        public static string ExecuteScalar2(string Sql,SqlTransaction _trans)
        {
            object obj = ExecuteScalar(Sql,_trans);
            if (obj != null)
            {
                return obj.ToString();
            }
            else
            {
                return "";
            }
        }
       
        public static object ExecuteScalar(string Sql)
        {
            using (SqlConnection conn = new SqlConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand Cmd = new SqlCommand(Sql, conn);
                    Cmd.CommandTimeout = 0;
                    return Cmd.ExecuteScalar();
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
        public static object ExecuteScalar(string Sql, SqlTransaction Tr)
        {
            try
            {
                SqlCommand Cmd = new SqlCommand(Sql, Tr.Connection, Tr);
                Cmd.CommandTimeout = 0;
                return Cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      
        public static DataTable FillData(string Sql)
        {
            using (SqlConnection conn = new SqlConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    DataTable dtRet = new DataTable();
                    SqlCommand Cmd = new SqlCommand(Sql, conn);
                    Cmd.CommandTimeout = 0;
                    SqlDataAdapter dad = new SqlDataAdapter(Cmd);
                    dad.Fill(dtRet);
                    return dtRet;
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
        public static DataTable FillData(string Sql, SqlTransaction Tr)
        {
            try
            {
                DataTable dtRet = new DataTable();
                SqlCommand Cmd = new SqlCommand(Sql, Tr.Connection, Tr);
                Cmd.CommandTimeout = 0;
                SqlDataAdapter dad = new SqlDataAdapter(Cmd);
                dad.Fill(dtRet);
                return dtRet;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable FillData(string Sql, SqlConnection conn)
        {
            try
            {
                DataTable dtRet = new DataTable();
                SqlCommand Cmd = new SqlCommand(Sql, conn);
                Cmd.CommandTimeout = 0;
                SqlDataAdapter dad = new SqlDataAdapter(Cmd);
                dad.Fill(dtRet);
                return dtRet;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static  int ExecuteProcedure(string spName,List<SqlParameter> _sqlParameters,SqlTransaction _trans)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = spName;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 0;
            cmd.Transaction = _trans;
            foreach (SqlParameter _param in _sqlParameters)
            {
                cmd.Parameters.Add(_param);
            }
            cmd.Connection = _trans.Connection;
           return cmd.ExecuteNonQuery();
        }
        public static DataSet FillDataDs(string spName, List<SqlParameter> _sqlParameters)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = spName;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    foreach (SqlParameter _param in _sqlParameters)
                    {
                        cmd.Parameters.Add(_param);
                    }
                    cmd.Connection = conn;
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(ds);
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
            return ds;
        }
        public static DataTable FillData(string spName, List<SqlParameter> _sqlParameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = spName;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    foreach (SqlParameter _param in _sqlParameters)
                    {
                        cmd.Parameters.Add(_param);
                    }
                    cmd.Connection = conn;
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(dt);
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
            return dt;
        }
        public static DataTable FillData(string spName, List<SqlParameter> _sqlParameters, SqlTransaction _trans)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = spName;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 0;
            foreach (SqlParameter _param in _sqlParameters)
            {
                cmd.Parameters.Add(_param);
            }
            cmd.Connection = _trans.Connection;
            cmd.Transaction = _trans;
            SqlDataAdapter dad = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dad.Fill(dt);
            return dt;
        }

    }
}
