using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;

namespace atACC.UI.RegistrationFiles
{
    public partial class ClientLinkView : FormBase
    {
        public ClientLinkView()
        {
            InitializeComponent();
            dgRegistrations.AutoGenerateColumns = false;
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

        private void ClientLinkView_Load(object sender, EventArgs e)
        {
            try
            {
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    List<ClientSystem> clientSystems = db.ClientSystems.ToList();
                    int i = 1;
                    foreach (ClientSystem item in clientSystems)
                    {
                        item.id = i++;
                        item.ClientSign = item.ClientSign == null ? "Pending" : "Accepted";
                    }
                    dgRegistrations.DataSource = clientSystems;
                }
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }

        private void btnLink_Click(object sender, EventArgs e)
        {
            try
            {
                AtCryptoGraphy2.AtCryptoGraphy2 _cryptography = new AtCryptoGraphy2.AtCryptoGraphy2();
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ClientSystem item in dgRegistrations.DataSource as List<ClientSystem>)
                    {
                        ClientSystem clientSystem = db.ClientSystems.FirstOrDefault(x => x.id == item.id);
                        if (clientSystem != null)
                        {
                            clientSystem.ModifiedDate = DateTime.Now;
                            clientSystem.ClientSign = _cryptography.GenerateRegNo(item.ClientId, (int)ENEditionKeys.ClientSystem);
                        }
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("Updated Successfully");
                Close();
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
