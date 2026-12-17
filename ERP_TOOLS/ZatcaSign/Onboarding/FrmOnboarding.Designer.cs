namespace Onboarding
{
    partial class FrmOnboarding
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOnboarding));
            panel1 = new Panel();
            cmbEnv = new ComboBox();
            label13 = new Label();
            btnExecute = new Button();
            btnFinalyze = new Button();
            txtOTP = new TextBox();
            label12 = new Label();
            chkSimplified = new CheckBox();
            chkStandard = new CheckBox();
            txtInvoiceType = new TextBox();
            label11 = new Label();
            txtSerialNumber = new TextBox();
            label10 = new Label();
            txtModel = new TextBox();
            label9 = new Label();
            txtSolutionName = new TextBox();
            label8 = new Label();
            txtUID = new TextBox();
            label7 = new Label();
            txtRegAddress = new TextBox();
            label6 = new Label();
            txtBusinessCategory = new TextBox();
            label5 = new Label();
            txtCountry = new TextBox();
            label4 = new Label();
            txtCN = new TextBox();
            label3 = new Label();
            txtOUN = new TextBox();
            label2 = new Label();
            txtON = new TextBox();
            label1 = new Label();
            CToolTip = new ToolTip(components);
            rtConsole = new RichTextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(cmbEnv);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(btnExecute);
            panel1.Controls.Add(btnFinalyze);
            panel1.Controls.Add(txtOTP);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(chkSimplified);
            panel1.Controls.Add(chkStandard);
            panel1.Controls.Add(txtInvoiceType);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(txtSerialNumber);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(txtModel);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtSolutionName);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtUID);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtRegAddress);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtBusinessCategory);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtCountry);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtCN);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtOUN);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtON);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(262, 694);
            panel1.TabIndex = 0;
            // 
            // cmbEnv
            // 
            cmbEnv.Dock = DockStyle.Top;
            cmbEnv.FormattingEnabled = true;
            cmbEnv.Items.AddRange(new object[] { "Production", "Simulation", "NonProduction" });
            cmbEnv.Location = new Point(10, 573);
            cmbEnv.Name = "cmbEnv";
            cmbEnv.Size = new Size(242, 23);
            cmbEnv.TabIndex = 28;
            // 
            // label13
            // 
            label13.Dock = DockStyle.Top;
            label13.Location = new Point(10, 554);
            label13.Name = "label13";
            label13.Size = new Size(242, 19);
            label13.TabIndex = 27;
            label13.Text = "Environment";
            label13.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnExecute
            // 
            btnExecute.Dock = DockStyle.Bottom;
            btnExecute.Location = new Point(10, 619);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(242, 33);
            btnExecute.TabIndex = 24;
            btnExecute.Text = "Execute";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // btnFinalyze
            // 
            btnFinalyze.Dock = DockStyle.Bottom;
            btnFinalyze.Location = new Point(10, 652);
            btnFinalyze.Name = "btnFinalyze";
            btnFinalyze.Size = new Size(242, 32);
            btnFinalyze.TabIndex = 26;
            btnFinalyze.Text = "Finalyze";
            btnFinalyze.UseVisualStyleBackColor = true;
            btnFinalyze.Click += btnFinalyze_Click;
            // 
            // txtOTP
            // 
            txtOTP.Dock = DockStyle.Top;
            txtOTP.Location = new Point(10, 531);
            txtOTP.Name = "txtOTP";
            txtOTP.Size = new Size(242, 23);
            txtOTP.TabIndex = 23;
            // 
            // label12
            // 
            label12.Dock = DockStyle.Top;
            label12.Location = new Point(10, 507);
            label12.Name = "label12";
            label12.Size = new Size(242, 24);
            label12.TabIndex = 22;
            label12.Text = "OTP From Zatca";
            label12.TextAlign = ContentAlignment.BottomLeft;
            // 
            // chkSimplified
            // 
            chkSimplified.AutoSize = true;
            chkSimplified.Checked = true;
            chkSimplified.CheckState = CheckState.Checked;
            chkSimplified.Dock = DockStyle.Top;
            chkSimplified.Location = new Point(10, 488);
            chkSimplified.Name = "chkSimplified";
            chkSimplified.Size = new Size(242, 19);
            chkSimplified.TabIndex = 25;
            chkSimplified.Text = "Enable Simplified";
            chkSimplified.UseVisualStyleBackColor = true;
            chkSimplified.CheckedChanged += chkSimplified_CheckedChanged;
            // 
            // chkStandard
            // 
            chkStandard.AutoSize = true;
            chkStandard.Checked = true;
            chkStandard.CheckState = CheckState.Checked;
            chkStandard.Dock = DockStyle.Top;
            chkStandard.Location = new Point(10, 469);
            chkStandard.Name = "chkStandard";
            chkStandard.Size = new Size(242, 19);
            chkStandard.TabIndex = 25;
            chkStandard.Text = "Enable Standard";
            chkStandard.UseVisualStyleBackColor = true;
            chkStandard.CheckedChanged += chkStandard_CheckedChanged;
            // 
            // txtInvoiceType
            // 
            txtInvoiceType.Dock = DockStyle.Top;
            txtInvoiceType.Enabled = false;
            txtInvoiceType.Location = new Point(10, 446);
            txtInvoiceType.Name = "txtInvoiceType";
            txtInvoiceType.Size = new Size(242, 23);
            txtInvoiceType.TabIndex = 21;
            txtInvoiceType.Text = "1100";
            CToolTip.SetToolTip(txtInvoiceType, resources.GetString("txtInvoiceType.ToolTip"));
            // 
            // label11
            // 
            label11.Dock = DockStyle.Top;
            label11.Location = new Point(10, 390);
            label11.Name = "label11";
            label11.Size = new Size(242, 56);
            label11.TabIndex = 20;
            label11.Text = "Invoice Type (TSCZ)(1 = supported, 0 not supported) (Tax, Simplified, future use, future use)";
            // 
            // txtSerialNumber
            // 
            txtSerialNumber.Dock = DockStyle.Top;
            txtSerialNumber.Location = new Point(10, 367);
            txtSerialNumber.Name = "txtSerialNumber";
            txtSerialNumber.Size = new Size(242, 23);
            txtSerialNumber.TabIndex = 19;
            txtSerialNumber.Text = "EGS1";
            // 
            // label10
            // 
            label10.Dock = DockStyle.Top;
            label10.Location = new Point(10, 352);
            label10.Name = "label10";
            label10.Size = new Size(242, 15);
            label10.TabIndex = 18;
            label10.Text = "EGS Serial Number";
            // 
            // txtModel
            // 
            txtModel.Dock = DockStyle.Top;
            txtModel.Location = new Point(10, 329);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(242, 23);
            txtModel.TabIndex = 17;
            txtModel.Text = "V2";
            // 
            // label9
            // 
            label9.Dock = DockStyle.Top;
            label9.Location = new Point(10, 314);
            label9.Name = "label9";
            label9.Size = new Size(242, 15);
            label9.TabIndex = 16;
            label9.Text = "Model";
            // 
            // txtSolutionName
            // 
            txtSolutionName.Dock = DockStyle.Top;
            txtSolutionName.Location = new Point(10, 291);
            txtSolutionName.Name = "txtSolutionName";
            txtSolutionName.Size = new Size(242, 23);
            txtSolutionName.TabIndex = 15;
            txtSolutionName.Text = "BIZACC ERP";
            // 
            // label8
            // 
            label8.Dock = DockStyle.Top;
            label8.Location = new Point(10, 276);
            label8.Name = "label8";
            label8.Size = new Size(242, 15);
            label8.TabIndex = 14;
            label8.Text = "Solution Name";
            // 
            // txtUID
            // 
            txtUID.Dock = DockStyle.Top;
            txtUID.Location = new Point(10, 253);
            txtUID.Name = "txtUID";
            txtUID.Size = new Size(242, 23);
            txtUID.TabIndex = 13;
            txtUID.Text = "311202801800003";
            txtUID.TextChanged += txtUID_TextChanged;
            // 
            // label7
            // 
            label7.Dock = DockStyle.Top;
            label7.Location = new Point(10, 238);
            label7.Name = "label7";
            label7.Size = new Size(242, 15);
            label7.TabIndex = 12;
            label7.Text = "VAT NO";
            // 
            // txtRegAddress
            // 
            txtRegAddress.Dock = DockStyle.Top;
            txtRegAddress.Location = new Point(10, 215);
            txtRegAddress.Name = "txtRegAddress";
            txtRegAddress.Size = new Size(242, 23);
            txtRegAddress.TabIndex = 11;
            txtRegAddress.Text = "Dammam";
            // 
            // label6
            // 
            label6.Dock = DockStyle.Top;
            label6.Location = new Point(10, 200);
            label6.Name = "label6";
            label6.Size = new Size(242, 15);
            label6.TabIndex = 10;
            label6.Text = "Registered Address (Branch Location)";
            // 
            // txtBusinessCategory
            // 
            txtBusinessCategory.Dock = DockStyle.Top;
            txtBusinessCategory.Location = new Point(10, 177);
            txtBusinessCategory.Name = "txtBusinessCategory";
            txtBusinessCategory.Size = new Size(242, 23);
            txtBusinessCategory.TabIndex = 9;
            txtBusinessCategory.Text = "Trading";
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Location = new Point(10, 162);
            label5.Name = "label5";
            label5.Size = new Size(242, 15);
            label5.TabIndex = 8;
            label5.Text = "Business Category (Industry Sector Name)";
            // 
            // txtCountry
            // 
            txtCountry.Dock = DockStyle.Top;
            txtCountry.Location = new Point(10, 139);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(242, 23);
            txtCountry.TabIndex = 7;
            txtCountry.Text = "SA";
            CToolTip.SetToolTip(txtCountry, "Name Of The Country");
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Location = new Point(10, 124);
            label4.Name = "label4";
            label4.Size = new Size(242, 15);
            label4.TabIndex = 6;
            label4.Text = "Country Name";
            // 
            // txtCN
            // 
            txtCN.Dock = DockStyle.Top;
            txtCN.Location = new Point(10, 101);
            txtCN.Name = "txtCN";
            txtCN.Size = new Size(242, 23);
            txtCN.TabIndex = 5;
            txtCN.Text = "3112028018";
            CToolTip.SetToolTip(txtCN, "Provided by the\r\nTaxpayer for each\r\nSolution unit: Unique\r\nName or Asset\r\nTracking Number of\r\nthe Solution Unit\r\n");
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(10, 86);
            label3.Name = "label3";
            label3.Size = new Size(242, 15);
            label3.TabIndex = 4;
            label3.Text = "CR No";
            // 
            // txtOUN
            // 
            txtOUN.Dock = DockStyle.Top;
            txtOUN.Location = new Point(10, 63);
            txtOUN.Name = "txtOUN";
            txtOUN.Size = new Size(242, 23);
            txtOUN.TabIndex = 3;
            txtOUN.Text = "Dammam Branch";
            CToolTip.SetToolTip(txtOUN, "The branch name\r\nfor Taxpayers. In\r\ncase of VAT Groups\r\nthis field should\r\ncontain the 10-digit\r\nTIN number of the\r\nindividual group\r\nmember whose EGS\r\nUnit is being onboarded");
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Location = new Point(10, 48);
            label2.Name = "label2";
            label2.Size = new Size(242, 15);
            label2.TabIndex = 2;
            label2.Text = "Organizational Unit Name (Branch name)";
            // 
            // txtON
            // 
            txtON.Dock = DockStyle.Top;
            txtON.Location = new Point(10, 25);
            txtON.Name = "txtON";
            txtON.Size = new Size(242, 23);
            txtON.TabIndex = 1;
            txtON.Text = "MAS EXCELLENCE LLC";
            CToolTip.SetToolTip(txtON, "Organization/Taxpayer Name");
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(242, 15);
            label1.TabIndex = 0;
            label1.Text = "Organization Name (Tax Payer Name)";
            // 
            // CToolTip
            // 
            CToolTip.IsBalloon = true;
            CToolTip.OwnerDraw = true;
            CToolTip.ShowAlways = true;
            CToolTip.ToolTipIcon = ToolTipIcon.Info;
            CToolTip.ToolTipTitle = "Information";
            // 
            // rtConsole
            // 
            rtConsole.BackColor = Color.FromArgb(176, 200, 226);
            rtConsole.BorderStyle = BorderStyle.None;
            rtConsole.Dock = DockStyle.Fill;
            rtConsole.Enabled = false;
            rtConsole.Font = new Font("Courier New", 12F, FontStyle.Bold, GraphicsUnit.Point);
            rtConsole.Location = new Point(262, 0);
            rtConsole.Name = "rtConsole";
            rtConsole.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
            rtConsole.Size = new Size(796, 694);
            rtConsole.TabIndex = 2;
            rtConsole.Text = "";
            // 
            // FrmOnboarding
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(176, 200, 226);
            ClientSize = new Size(1058, 694);
            Controls.Add(rtConsole);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmOnboarding";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Zatca EGS Onboarding Tool V2 [PRODUCTION]";
            Load += FrmOnboarding_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtCN;
        private Label label3;
        private TextBox txtOUN;
        private Label label2;
        private TextBox txtON;
        private Label label1;
        private Label label11;
        private TextBox txtSerialNumber;
        private Label label10;
        private TextBox txtModel;
        private Label label9;
        private TextBox txtSolutionName;
        private Label label8;
        private TextBox txtUID;
        private Label label7;
        private TextBox txtRegAddress;
        private Label label6;
        private TextBox txtBusinessCategory;
        private Label label5;
        private TextBox txtCountry;
        private Label label4;
        private TextBox txtOTP;
        private Label label12;
        private TextBox txtInvoiceType;
        private ToolTip CToolTip;
        private RichTextBox rtConsole;
        private Button btnExecute;
        private CheckBox chkSimplified;
        private CheckBox chkStandard;
        private Button btnFinalyze;
        private Label label13;
        private ComboBox cmbEnv;
    }
}