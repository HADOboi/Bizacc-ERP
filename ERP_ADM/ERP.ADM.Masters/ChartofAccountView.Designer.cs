namespace atACC.ADM.Masters
{
    partial class ChartofAccountView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChartofAccountView));
            this.tabAccount = new System.Windows.Forms.TabControl();
            this.tabAccountGroup = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtInactive1 = new System.Windows.Forms.RadioButton();
            this.rbtActive1 = new System.Windows.Forms.RadioButton();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.cmbGroupAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.txtGroupName = new atACCFramework.UserControls.TextBoxExt();
            this.txtGroupCode = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.tabAccountLedger = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtInactive2 = new System.Windows.Forms.RadioButton();
            this.rbtActive2 = new System.Windows.Forms.RadioButton();
            this.atLabel8 = new atACCFramework.UserControls.atLabel();
            this.cmbLedAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.txtLedName = new atACCFramework.UserControls.TextBoxExt();
            this.txtLedCode = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.tabAccount.SuspendLayout();
            this.tabAccountGroup.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabAccountLedger.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabAccount
            // 
            this.tabAccount.Controls.Add(this.tabAccountGroup);
            this.tabAccount.Controls.Add(this.tabAccountLedger);
            this.tabAccount.Location = new System.Drawing.Point(0, 0);
            this.tabAccount.Name = "tabAccount";
            this.tabAccount.SelectedIndex = 0;
            this.tabAccount.ShowToolTips = true;
            this.tabAccount.Size = new System.Drawing.Size(546, 165);
            this.tabAccount.TabIndex = 2;
            // 
            // tabAccountGroup
            // 
            this.tabAccountGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabAccountGroup.Controls.Add(this.panel2);
            this.tabAccountGroup.Controls.Add(this.cmbGroupAccount);
            this.tabAccountGroup.Controls.Add(this.txtGroupName);
            this.tabAccountGroup.Controls.Add(this.txtGroupCode);
            this.tabAccountGroup.Controls.Add(this.atLabel3);
            this.tabAccountGroup.Controls.Add(this.atLabel2);
            this.tabAccountGroup.Controls.Add(this.atLabel1);
            this.tabAccountGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabAccountGroup.Location = new System.Drawing.Point(4, 22);
            this.tabAccountGroup.Name = "tabAccountGroup";
            this.tabAccountGroup.Padding = new System.Windows.Forms.Padding(3);
            this.tabAccountGroup.Size = new System.Drawing.Size(538, 139);
            this.tabAccountGroup.TabIndex = 0;
            this.tabAccountGroup.Text = "Account Group";
            this.tabAccountGroup.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.rbtInactive1);
            this.panel2.Controls.Add(this.rbtActive1);
            this.panel2.Controls.Add(this.atLabel4);
            this.panel2.Location = new System.Drawing.Point(40, 92);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(202, 34);
            this.panel2.TabIndex = 9;
            // 
            // rbtInactive1
            // 
            this.rbtInactive1.AutoSize = true;
            this.rbtInactive1.Location = new System.Drawing.Point(126, 7);
            this.rbtInactive1.Name = "rbtInactive1";
            this.rbtInactive1.Size = new System.Drawing.Size(63, 17);
            this.rbtInactive1.TabIndex = 4;
            this.rbtInactive1.Text = "Inactive";
            this.rbtInactive1.UseVisualStyleBackColor = true;
            // 
            // rbtActive1
            // 
            this.rbtActive1.AutoSize = true;
            this.rbtActive1.Location = new System.Drawing.Point(55, 7);
            this.rbtActive1.Name = "rbtActive1";
            this.rbtActive1.Size = new System.Drawing.Size(55, 17);
            this.rbtActive1.TabIndex = 3;
            this.rbtActive1.TabStop = true;
            this.rbtActive1.Text = "Active";
            this.rbtActive1.UseVisualStyleBackColor = true;
            this.rbtActive1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtActive1_KeyDown);
            // 
            // atLabel4
            // 
            this.atLabel4.AutoSize = true;
            this.atLabel4.Location = new System.Drawing.Point(6, 9);
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.Size = new System.Drawing.Size(43, 13);
            this.atLabel4.TabIndex = 3;
            this.atLabel4.Text = "Status :";
            // 
            // cmbGroupAccount
            // 
            this.cmbGroupAccount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbGroupAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroupAccount.FormattingEnabled = true;
            this.cmbGroupAccount.Location = new System.Drawing.Point(96, 57);
            this.cmbGroupAccount.Name = "cmbGroupAccount";
            this.cmbGroupAccount.Size = new System.Drawing.Size(434, 21);
            this.cmbGroupAccount.TabIndex = 2;
            // 
            // txtGroupName
            // 
            this.txtGroupName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupName.isNumeric = false;
            this.txtGroupName.Location = new System.Drawing.Point(96, 38);
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Size = new System.Drawing.Size(434, 20);
            this.txtGroupName.TabIndex = 1;
            // 
            // txtGroupCode
            // 
            this.txtGroupCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGroupCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupCode.isNumeric = false;
            this.txtGroupCode.Location = new System.Drawing.Point(96, 19);
            this.txtGroupCode.Name = "txtGroupCode";
            this.txtGroupCode.Size = new System.Drawing.Size(434, 20);
            this.txtGroupCode.TabIndex = 0;
            // 
            // atLabel3
            // 
            this.atLabel3.AutoSize = true;
            this.atLabel3.Location = new System.Drawing.Point(20, 21);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.Size = new System.Drawing.Size(70, 13);
            this.atLabel3.TabIndex = 2;
            this.atLabel3.Text = "Group Code :";
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Location = new System.Drawing.Point(37, 60);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.Size = new System.Drawing.Size(53, 13);
            this.atLabel2.TabIndex = 1;
            this.atLabel2.Text = "Account :";
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Location = new System.Drawing.Point(17, 40);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.Size = new System.Drawing.Size(73, 13);
            this.atLabel1.TabIndex = 0;
            this.atLabel1.Text = "Group Name :";
            // 
            // tabAccountLedger
            // 
            this.tabAccountLedger.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabAccountLedger.Controls.Add(this.panel3);
            this.tabAccountLedger.Controls.Add(this.cmbLedAccount);
            this.tabAccountLedger.Controls.Add(this.txtLedName);
            this.tabAccountLedger.Controls.Add(this.txtLedCode);
            this.tabAccountLedger.Controls.Add(this.atLabel7);
            this.tabAccountLedger.Controls.Add(this.atLabel6);
            this.tabAccountLedger.Controls.Add(this.atLabel5);
            this.tabAccountLedger.Location = new System.Drawing.Point(4, 22);
            this.tabAccountLedger.Name = "tabAccountLedger";
            this.tabAccountLedger.Padding = new System.Windows.Forms.Padding(3);
            this.tabAccountLedger.Size = new System.Drawing.Size(538, 139);
            this.tabAccountLedger.TabIndex = 1;
            this.tabAccountLedger.Text = "Account Ledger";
            this.tabAccountLedger.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtInactive2);
            this.panel3.Controls.Add(this.rbtActive2);
            this.panel3.Controls.Add(this.atLabel8);
            this.panel3.Location = new System.Drawing.Point(40, 92);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(202, 34);
            this.panel3.TabIndex = 9;
            // 
            // rbtInactive2
            // 
            this.rbtInactive2.AutoSize = true;
            this.rbtInactive2.Location = new System.Drawing.Point(126, 7);
            this.rbtInactive2.Name = "rbtInactive2";
            this.rbtInactive2.Size = new System.Drawing.Size(63, 17);
            this.rbtInactive2.TabIndex = 9;
            this.rbtInactive2.Text = "Inactive";
            this.rbtInactive2.UseVisualStyleBackColor = true;
            // 
            // rbtActive2
            // 
            this.rbtActive2.AutoSize = true;
            this.rbtActive2.Location = new System.Drawing.Point(55, 7);
            this.rbtActive2.Name = "rbtActive2";
            this.rbtActive2.Size = new System.Drawing.Size(55, 17);
            this.rbtActive2.TabIndex = 8;
            this.rbtActive2.TabStop = true;
            this.rbtActive2.Text = "Active";
            this.rbtActive2.UseVisualStyleBackColor = true;
            this.rbtActive2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtActive2_KeyDown);
            // 
            // atLabel8
            // 
            this.atLabel8.AutoSize = true;
            this.atLabel8.Location = new System.Drawing.Point(6, 9);
            this.atLabel8.Name = "atLabel8";
            this.atLabel8.Size = new System.Drawing.Size(43, 13);
            this.atLabel8.TabIndex = 3;
            this.atLabel8.Text = "Status :";
            // 
            // cmbLedAccount
            // 
            this.cmbLedAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLedAccount.FormattingEnabled = true;
            this.cmbLedAccount.Location = new System.Drawing.Point(96, 57);
            this.cmbLedAccount.Name = "cmbLedAccount";
            this.cmbLedAccount.Size = new System.Drawing.Size(434, 21);
            this.cmbLedAccount.TabIndex = 7;
            // 
            // txtLedName
            // 
            this.txtLedName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLedName.isNumeric = false;
            this.txtLedName.Location = new System.Drawing.Point(96, 38);
            this.txtLedName.Name = "txtLedName";
            this.txtLedName.Size = new System.Drawing.Size(434, 20);
            this.txtLedName.TabIndex = 6;
            // 
            // txtLedCode
            // 
            this.txtLedCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLedCode.isNumeric = false;
            this.txtLedCode.Location = new System.Drawing.Point(96, 19);
            this.txtLedCode.Name = "txtLedCode";
            this.txtLedCode.Size = new System.Drawing.Size(434, 20);
            this.txtLedCode.TabIndex = 5;
            // 
            // atLabel7
            // 
            this.atLabel7.AutoSize = true;
            this.atLabel7.Location = new System.Drawing.Point(37, 60);
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.Size = new System.Drawing.Size(53, 13);
            this.atLabel7.TabIndex = 2;
            this.atLabel7.Text = "Account :";
            // 
            // atLabel6
            // 
            this.atLabel6.AutoSize = true;
            this.atLabel6.Location = new System.Drawing.Point(13, 40);
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.Size = new System.Drawing.Size(77, 13);
            this.atLabel6.TabIndex = 1;
            this.atLabel6.Text = "Ledger Name :";
            // 
            // atLabel5
            // 
            this.atLabel5.AutoSize = true;
            this.atLabel5.Location = new System.Drawing.Point(16, 21);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.Size = new System.Drawing.Size(74, 13);
            this.atLabel5.TabIndex = 0;
            this.atLabel5.Text = "Ledger Code :";
            // 
            // ChartofAccountView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(547, 214);
            this.Controls.Add(this.tabAccount);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ChartofAccountView";
            this.NewRecord = true;
            this.Text = "Chart Of Account View";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ChartofAccountView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ChartofAccountView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ChartofAccountView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ChartofAccountView_atNewClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ChartofAccountView_atDelete);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ChartofAccountView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ChartofAccountView_atBeforeSearch);
            this.Load += new System.EventHandler(this.ChartofAccountView_Load);
            this.Controls.SetChildIndex(this.tabAccount, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.tabAccount.ResumeLayout(false);
            this.tabAccountGroup.ResumeLayout(false);
            this.tabAccountGroup.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabAccountLedger.ResumeLayout(false);
            this.tabAccountLedger.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabAccount;
        private System.Windows.Forms.TabPage tabAccountGroup;
        private System.Windows.Forms.TabPage tabAccountLedger;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtInactive1;
        private System.Windows.Forms.RadioButton rbtActive1;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.ComboBoxExt cmbGroupAccount;
        private atACCFramework.UserControls.TextBoxExt txtGroupName;
        private atACCFramework.UserControls.TextBoxExt txtGroupCode;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtInactive2;
        private System.Windows.Forms.RadioButton rbtActive2;
        private atACCFramework.UserControls.atLabel atLabel8;
        private atACCFramework.UserControls.ComboBoxExt cmbLedAccount;
        private atACCFramework.UserControls.TextBoxExt txtLedName;
        private atACCFramework.UserControls.TextBoxExt txtLedCode;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.atLabel atLabel5;
    }
}