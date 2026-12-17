using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEaseOnboard
{
    public class DBManager
    {
        public static string ConnString = "";

        public int ExecuteUpdate(string sql)
        {
            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                conn.Open();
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
                finally
                {
                    conn.Close();
                }
            }
        }
        public string ExecuteScalar(string sql)
        {
            string sResult = "";
            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                conn.Open();
                try
                {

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

        public DataTable ExecuteSelection(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                conn.Open();
                try
                {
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

        public static bool CheckConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnString))
                {
                    conn.Open();
                    conn.Close();
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

    }
}
