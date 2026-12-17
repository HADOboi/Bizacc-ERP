using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;

using System.Net.NetworkInformation;
using System.Web.Http;

namespace ERPWebAPI.Controllers
{
    public class RegisterController : ApiController
    {
        public string sRegistrationConnectionString = "server=208.91.199.11;User Id=useratreport;Password=atreport123#$#;database=atreport;max pool size=250";
        AtCryptoGraphy2.AtCryptoGraphy2 _cryptography;
        public RegResult Post(RegData regData)
        {
            RegResult regResult = new RegResult();
            if ((regData.CustName ?? "") == "")
            {
                regResult.Status = "Customer Name is required.";
                return regResult;
            }
            if ((regData.City ?? "") == "")
            {
                regResult.Status = "City is required.";
                return regResult;
            }
            if ((regData.Country ?? "") == "")
            {
                regResult.Status = "Country is required.";
                return regResult;
            }
            using (MySqlConnection conn = new MySqlConnection(sRegistrationConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = @"SELECT License,ifnull(PartyName,'') as PartyName,prd.ProductName,prd.Tag,cdk.ProductMID,NoofDays  FROM regcdkeytoproduct cdk
                                INNER JOIN regproductmaster prd ON cdk.ProductMID=prd.ProductMID ";
                    sql += " WHERE CDKey='" + regData.CDKey + "' AND `Status`='Y' and isSubScription=0 and prd.Tag='Mobile'";
                    DataTable dtCDKeyToProduct = GetData(sql, conn);
                    if (dtCDKeyToProduct.Rows.Count > 0)
                    {
                        string sLicense = dtCDKeyToProduct.Rows[0]["License"].ToString();
                        string sEditionTag = dtCDKeyToProduct.Rows[0]["Tag"].ToString();
                        int iNoofDays = Convert.ToInt32(dtCDKeyToProduct.Rows[0]["NoofDays"].ToString());
                        int iProductMID = Convert.ToInt32(dtCDKeyToProduct.Rows[0]["ProductMID"].ToString());
                        
                        if (Convert.ToInt32(sLicense) <= 0)
                        {
                            regResult.Status = "Licence Limit Exceeded!";
                        }
                        else
                        {
                            sql = "SELECT DATE(IFNULL(MAX(SubscriptionEndDate),DATE_ADD(NOW(), INTERVAL -1 DAY))) FROM regnoregister WHERE ProductID = '" + regData.DeviceID + "'";
                            DataTable dtPrevReg = GetData(sql, conn);
                            DateTime dtCurrentSubscriptionEndDate = Convert.ToDateTime(dtPrevReg.Rows[0][0]);
                            if (dtCurrentSubscriptionEndDate < DateTime.Now.Date)
                                dtCurrentSubscriptionEndDate = DateTime.Now.Date;
                            DateTime dtSubscriptionEndDate = dtCurrentSubscriptionEndDate.AddDays(iNoofDays);
                            _cryptography = new AtCryptoGraphy2.AtCryptoGraphy2();
                            string sRegNo = _cryptography.GenerateRegNo(regData.DeviceID , 5);

                            MySqlTransaction _trans = conn.BeginTransaction();
                            try
                            {
                                string sqlInsert = @"INSERT INTO regnoregister(RDate,ProductMID,CDKey,ProductID,CustName,CustAddress,Phone,RegNumber,Business,Email,country,City,Mobile,
                        BussinessType,state,CustID,Warranty,ExtWarranty,isSubscription,SubscriptionEndDate,RandomPassword)";
                                sqlInsert += " VALUES('" + DateTime.Now.ToString("yyyyMMdd") + "','" + iProductMID.ToString() + "','" + regData.CDKey + "','" + regData.DeviceID + "','" + regData.CustName + "','" + "" + "','','" + sRegNo + "'";
                                sqlInsert += ",'Head Office','','','" + regData.City + "',''";
                                sqlInsert += ",'','','" + regData.DeviceID + "',6,0,1,'" + dtSubscriptionEndDate.ToString("yyyyMMdd") + "','')";
                                ExecuteNonQuery(sqlInsert, _trans);

                                string sUpdate = "UPDATE regcdkeytoproduct SET License=License-1 WHERE CDKey='" + regData.CDKey + "'";
                                ExecuteNonQuery(sUpdate, _trans);

                                _trans.Commit();
                            }
                            catch (Exception ex)
                            {
                                _trans.Rollback();
                                throw ex;

                            }
                            regResult.Status = "Registration Success!";
                            regResult.ExpiryDate = dtSubscriptionEndDate;
                        }
                    }
                    else
                    {
                        regResult.Status = "Invalid CD Key";
                    }
                }
                catch (Exception ex)
                {
                    regResult.Status = ex.Message;
                }
                finally
                {
                    conn.Close();
                }
            }
            return regResult;
        }
        [Route("api/Reregister")]
        public RegResult PostReregister(RegData regData)
        {
            RegResult regResult = new RegResult();
            using (MySqlConnection conn = new MySqlConnection(sRegistrationConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = " SELECT SubscriptionEndDate FROM regnoregister  WHERE ProductID = '" + regData.DeviceID + "' ORDER BY SubscriptionEndDate DESC LIMIT 1";
                    DataTable dtPrevReg = GetData(sql, conn);
                    if (dtPrevReg.Rows.Count > 0)
                    {
                        DateTime dtSubscriptionEndDate = Convert.ToDateTime(dtPrevReg.Rows[0][0]);
                        regResult.Status = "Registration Success!";
                        regResult.ExpiryDate = dtSubscriptionEndDate;
                    }
                    else
                    {
                        regResult.Status = "Registration Not Found!";
                    }
                }
                catch (Exception ex)
                {
                    regResult.Status = ex.Message;
                }
                finally
                {
                    conn.Close();
                }
            }
            return regResult;
        }
        public DataTable GetData(string sql, MySqlConnection conn)
        {
            try
            {
                DataTable dt = new DataTable();
                MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                dad.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int ExecuteNonQuery(string sql, MySqlTransaction trans)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandTimeout = 0;
                cmd.Transaction = trans;
                cmd.Connection = trans.Connection;
                cmd.CommandText = sql;
                cmd.CommandType = System.Data.CommandType.Text;

                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
    }
    public class RegData
    {
        public string CDKey { get; set; }
        public string DeviceID { get; set; }
        public string CustName { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }
    public class RegRMSData
    {
        public string CdKey { get; set; }
        public string ProductID { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string Country { get; set; }
        public string RegNumber { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
    public class RegResult
    {
        public string Status { get; set; }
        public DateTime ExpiryDate { get; set; }
        
    }
    public class RegRMSResult
    {
        public string status { get; set; }
        public string regno { get; set; }

    }
}