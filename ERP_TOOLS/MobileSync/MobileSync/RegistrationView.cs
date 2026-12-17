using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.CommonExtensions;
using LocalORM;
using atACCORM;
using System.Data.Entity;
using MySql.Data.MySqlClient;
namespace MobileSync
{
    public partial class RegistrationView : Form
    {
        DataTable dtCDKeyToProduct;
        string sEditionTag;
        int iProductMID;
        int iNoofDays;
        public  string sRegistrationConnectionString = "server=208.91.199.11;User Id=useratreport;Password=atreport123#$#;database=atreport;max pool size=250";
        AtCryptoGraphy2.AtCryptoGraphy2 _cryptography;
        string sRandomPassword;
        public Point downPoint = Point.Empty;
        public RegistrationView()
        {
            InitializeComponent();
            _cryptography = new AtCryptoGraphy2.AtCryptoGraphy2();
        }
      
        public string CreateRandomPassword(int PasswordLength)
        {
            string _allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
            Random randNum = new Random();
            char[] chars = new char[PasswordLength];
            int allowedCharCount = _allowedChars.Length;
            for (int i = 0; i < PasswordLength; i++)
            {
                chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
            }
            return new string(chars);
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
        private bool ValidateCDKey()
        {
            using (MySqlConnection conn = new MySqlConnection(sRegistrationConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = @"SELECT License,ifnull(PartyName,'') as PartyName,prd.ProductName,prd.Tag,cdk.ProductMID,NoofDays  FROM regcdkeytoproduct cdk
                                INNER JOIN regproductmaster prd ON cdk.ProductMID=prd.ProductMID ";
                    sql += " WHERE CDKey='" + txtCDKey.Text + "' AND `Status`='Y' and isSubScription=0 and prd.Tag='Mobile'";
                    dtCDKeyToProduct = new DataTable();
                    dtCDKeyToProduct = GetData(sql, conn);
                    if (dtCDKeyToProduct.Rows.Count > 0)
                    {
                        txtUsers.Text = dtCDKeyToProduct.Rows[0]["License"].ToString();
                        sEditionTag = dtCDKeyToProduct.Rows[0]["Tag"].ToString();
                        iNoofDays = dtCDKeyToProduct.Rows[0]["NoofDays"].ToString().ToInt32();
                        txtNoofDays.Text = iNoofDays.ToString();
                        iProductMID= dtCDKeyToProduct.Rows[0]["ProductMID"].ToString().ToInt32();
                        if (txtUsers.Text.ToInt32() <= 0)
                        {
                            txtCDKey.Focus();
                            throw new Exception("Licence Limit Exceeded!");
                        }
                    }
                    else
                    {
                        txtCDKey.Focus();
                        throw new Exception("Invalid CD Key!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return false;
                }
                finally
                {
                    conn.Close();
                    this.Cursor = Cursors.Arrow;
                }
            }
            return true;
        }
        private void RegistrationView_Load(object sender, EventArgs e)
        {
            txtProductID.Text = FireHelper.GetUUID();
        }

        private void btnGetRegNo_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            errPrvdr.Clear();
            if (txtCDKey.Text.Trim() == "") { errPrvdr.SetError(txtCDKey, "CD Key Must be Entered!"); txtCDKey.Focus(); return; }
            if (!ValidateCDKey()) { return; }

          sRandomPassword = CreateRandomPassword(9);
          txtRegNo.Text = _cryptography.GenerateRegNo(txtProductID.Text + sRandomPassword,5);
            this.Cursor = Cursors.Arrow;
        }
        private int getMaxID()
        {
            int iMaxID;
            SettingsDbEntities sdb = new SettingsDbEntities();
            if (sdb.MobileRegistrations.ToList().Count <= 0)
            {
                iMaxID = 1;
            }
            else
            {
                iMaxID = sdb.MobileRegistrations.Sum(x => x.id) + 1;
            }
            return iMaxID;
        }
        public int ExecuteNonQuery(string sql, MySqlConnection conn)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandTimeout = 0;
                cmd.Connection = conn;
                cmd.CommandText = sql;
                cmd.CommandType = System.Data.CommandType.Text;

                return cmd.ExecuteNonQuery();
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
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtCDKey.Text.Trim() == "") { errPrvdr.SetError(txtCDKey, "CD Key Must be Entered!"); txtCDKey.Focus(); return; }
            if (!ValidateCDKey()) { return; }
            if (txtRegNo.Text.Trim() == "") { errPrvdr.SetError(txtRegNo, "Reg No Must be Entered!"); txtRegNo.Focus(); return; }
            if(txtCustomerName.Text.Trim()=="") { errPrvdr.SetError(txtCustomerName, "Customer Name Must be Entered!"); txtCustomerName.Focus(); return; }
            if (txtAddress.Text.Trim() == "") { errPrvdr.SetError(txtAddress, "Address Must be Entered!"); txtAddress.Focus(); return; }
            if (txtMobile.Text.Trim() == "") { errPrvdr.SetError(txtMobile, "Mobile No Must be Entered!"); txtMobile.Focus(); return; }
            DateTime dtPreviousSubscriptionEndDate = DateTime.Now.Date;
            this.Cursor = Cursors.WaitCursor;
            if (txtRegNo.Text !=_cryptography.GenerateRegNo(txtProductID.Text + sRandomPassword, 5))
            {
                MessageBox.Show("Invalid Registration No!");
                this.Cursor = Cursors.Arrow;
                return;
            }
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                if (sdb.MobileRegistrations.Any())
                {
                    MobileRegistration OldRegistration = sdb.MobileRegistrations.Where(x =>
                         x.CDKey != txtCDKey.Text).OrderByDescending(x => x.SubscriptionEndDays).FirstOrDefault();
                    if (OldRegistration != null)
                    {
                        dtPreviousSubscriptionEndDate = OldRegistration.SubscriptionEndDays.ToDateTime().AddDays(1);
                    }   
                }
                else // First Registration
                {
                    using(atACCContextEntities db=atContext.CreateContext())
                    {
                        Company _company = db.Companies.SingleOrDefault();
                        if(_company!=null &&  (_company.FirebaseCompany== null || _company.FirebaseCompany==""))
                        {
                            _company.FirebaseCompany = txtProductID.Text.Substring(1,15);
                        }
                        db.ObjectStateManager.ChangeObjectState(_company, System.Data.EntityState.Modified);
                        db.SaveChanges();
                    }
                }
                MobileRegistration reg = new MobileRegistration();
                reg.id = getMaxID();
                reg.CDKey = txtCDKey.Text;
                reg.Productid = txtProductID.Text;
                reg.SubscriptionStartDate = DateTime.Now;
                reg.RegistrationNo = txtRegNo.Text;
                reg.NoofUsers = 10;
                reg.SubscriptionDays = iNoofDays;
                reg.SubscriptionEndDays = dtPreviousSubscriptionEndDate.AddDays(reg.SubscriptionDays.toInt32() - 1);
                reg.RandomPassword = sRandomPassword;
                sdb.MobileRegistrations.AddObject(reg);
                using (MySqlConnection conn = new MySqlConnection(sRegistrationConnectionString))
                {
                    conn.Open();
                    MySqlTransaction _trans = conn.BeginTransaction();
                    try
                    {
                        string sqlInsert = @"INSERT INTO regnoregister(RDate,ProductMID,CDKey,ProductID,CustName,CustAddress,Phone,RegNumber,Business,Email,country,City,Mobile,
                        BussinessType,state,CustID,Warranty,ExtWarranty,isSubscription,SubscriptionEndDate,RandomPassword)";
                        sqlInsert += " VALUES('" + DateTime.Now.ToString("yyyyMMdd") + "','" + iProductMID.ToString() + "','" + txtCDKey.Text + "','" + txtProductID.Text + "','" + txtCustomerName.Text + "','" + txtAddress.Text + "','','" + txtRegNo.Text + "'";
                        sqlInsert += ",'Atlanta Head Office','" + txtEmail.Text + "','','" + txtCity.Text + "','" + txtMobile.Text + "'";
                        sqlInsert += ",'','" + txtState.Text + "','" + txtProductID.Text + "',6,0,1,'" + reg.SubscriptionEndDays.Value.ToString("yyyyMMdd") + "','" + sRandomPassword + "')";
                        ExecuteNonQuery(sqlInsert, _trans);

                        string sUpdate = "UPDATE regcdkeytoproduct SET License=License-1 WHERE CDKey='" + txtCDKey.Text + "'";
                        ExecuteNonQuery(sUpdate, _trans);

                        _trans.Commit();
                        sdb.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        _trans.Rollback();
                        this.Cursor = Cursors.Arrow;
                        throw ex;
                        
                    }
                    finally
                    {
                        conn.Close();
                    }

                }

            }
            MessageBox.Show("Registration Success!");
            this.Cursor = Cursors.Arrow;
            this.DialogResult = DialogResult.OK;
        }

        private void txtCDKey_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtCustomerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtCity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtState_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtState_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtMobile_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SendKeys.Send("{Tab}"); }
        }

        private void txtRegNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { btnRegister_Click(sender,e); }
        }

        private void txtRegNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnShowRegDetails_Click(object sender, EventArgs e)
        {
            RegistrationDetailsView frm = new RegistrationDetailsView();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void pnlMain_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }

        private void pnlMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }

        private void pnlMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
    }
}
