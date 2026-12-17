using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS
{
    public partial class OpenCompanyView : Form
    {
        #region Constructor
        public OpenCompanyView()
        {
            InitializeComponent();
        }
        #endregion
        #region Public Properties
        public string selectedDatabaseName { get; set; }
        public string selectedServerName { get; set; }
        #endregion
        #region Private Methods
        private void PopulateCompanies()
        {
            try
            {
                
                flwCompanies.Controls.Clear();
                if (txtserver.Text.Trim() == "")
                {
                    return;
                }
                string connectionString = "Data Source=" + txtserver.Text + "; Integrated Security=FALSE;User Id=" + DbHelper.sSqlUserName + ";Password=" + DbHelper.sSqlPassword;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT name from sys.databases order by name asc ", con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                if (isValidCompany(dr[0].ToString())) // isApplicationCompany(dr[0].ToString()) commented bcz slow loading
                                {
                                    Button btn = new Button();
                                    btn.BackColor = Color.FromArgb(61, 77, 125);
                                    btn.FlatAppearance.BorderSize = 0;
                                    btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                                    btn.Font = new System.Drawing.Font("Open Sans", 13F);
                                    btn.ForeColor = Color.FromArgb(254, 245, 188);
                                    btn.Image = Properties.Resources.Company;
                                    btn.ImageAlign = ContentAlignment.MiddleLeft;
                                    btn.ImeMode = System.Windows.Forms.ImeMode.NoControl;
                                    btn.Name = "btn_" + dr[0].ToString();
                                    btn.Size = new System.Drawing.Size(400, 54);
                                    btn.TabIndex = 3;
                                    btn.Text = dr[0].ToString();
                                    btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                                    btn.UseVisualStyleBackColor = false;
                                    btn.Click += (snd, ee) =>
                                    {
                                        selectedServerName = txtserver.Text;
                                        selectedDatabaseName = btn.Text;
                                        Properties.Settings.Default.LastOpenedServer = txtserver.Text;
                                        Properties.Settings.Default.Save();
                                        this.DialogResult = DialogResult.OK;
                                    };
                                    flwCompanies.Controls.Add(btn);
                                    
                                }
                            }
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                AnimatedMsgBox.Show(ex.Message, Common.sApplicationName);
                this.Cursor = Cursors.Arrow;
            }
        }
        private bool isValidCompany(string sCompanyName)
        {
            switch (sCompanyName)
            {
                case "master":
                    return false;
                case "tempdb":
                    return false;
                case "model":
                    return false;
                case "msdb":
                    return false;
                default:
                    return true;
            }

        }
        private bool isApplicationCompany(string sCompanyName)
        {
            string connectionString = @"Server=" + txtserver.Text + ";Integrated Security=False;User ID=" + DbHelper.sSqlUserName + ";Password=" + DbHelper.sSqlPassword + ";database=" + sCompanyName + ";";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch { }
                try
                {

                    using (SqlCommand cmd = new SqlCommand("select name from sys.tables where  type='U' and name='TB_ADM_Company'", conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                return true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }

            return false;
        }
        #endregion
        #region Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void OpenCompanyView_Load(object sender, EventArgs e)
        {
            txtserver.Text = Properties.Settings.Default.LastOpenedServer;
            PopulateCompanies();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateCompanies();
        }
        #endregion

        private void flwCompanies_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
