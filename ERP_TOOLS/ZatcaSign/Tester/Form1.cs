using Onboarding;

namespace Tester
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            Onboarding.Onboarding.LoadOnboardingDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FrmOnboarding frm = new FrmOnboarding();
            frm.Dock = DockStyle.Fill;
            frm.TopLevel = false;
            Icon = frm.Icon;
            Text = frm.Text;
            frm.FormBorderStyle = FormBorderStyle.None;
            Controls.Add(frm);

            frm.Show();
        }
    }
}
