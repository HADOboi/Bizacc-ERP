namespace atACC.ADM.Tools
{
    partial class UserBranchMappingView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserBranchMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCaption = new atACCFramework.UserControls.atLabel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.dgUserBranch = new atACCFramework.UserControls.atGridView();
            this.colBranchCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBranchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colsel = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.cmbuser = new atACCFramework.UserControls.ComboBoxExt();
            this.lblUser = new atACCFramework.UserControls.atLabel();
            this.chkall = new System.Windows.Forms.CheckBox();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgUserBranch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.RequiredField = false;
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dgUserBranch
            // 
            this.dgUserBranch.AllowUserToAddRows = false;
            this.dgUserBranch.AllowUserToDeleteRows = false;
            this.dgUserBranch.AllowUserToResizeColumns = false;
            this.dgUserBranch.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgUserBranch.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.dgUserBranch, "dgUserBranch");
            this.dgUserBranch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgUserBranch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgUserBranch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgUserBranch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBranchCode,
            this.colBranchName,
            this.colsel});
            this.dgUserBranch.EnableHeadersVisualStyles = false;
            this.dgUserBranch.EnterKeyNavigation = false;
            this.dgUserBranch.LastKey = System.Windows.Forms.Keys.None;
            this.dgUserBranch.Name = "dgUserBranch";
            // 
            // colBranchCode
            // 
            this.colBranchCode.DataPropertyName = "Code";
            this.colBranchCode.FillWeight = 60.9137F;
            resources.ApplyResources(this.colBranchCode, "colBranchCode");
            this.colBranchCode.Name = "colBranchCode";
            this.colBranchCode.ReadOnly = true;
            // 
            // colBranchName
            // 
            this.colBranchName.DataPropertyName = "Name";
            this.colBranchName.FillWeight = 199.2246F;
            resources.ApplyResources(this.colBranchName, "colBranchName");
            this.colBranchName.Name = "colBranchName";
            this.colBranchName.ReadOnly = true;
            // 
            // colsel
            // 
            this.colsel.DataPropertyName = "sel";
            this.colsel.FillWeight = 39.8617F;
            resources.ApplyResources(this.colsel, "colsel");
            this.colsel.Name = "colsel";
            // 
            // cmbuser
            // 
            this.cmbuser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbuser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbuser.BackColor = System.Drawing.Color.White;
            this.cmbuser.DropDownHeight = 300;
            this.cmbuser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbuser, "cmbuser");
            this.cmbuser.FormattingEnabled = true;
            this.cmbuser.Name = "cmbuser";
            this.cmbuser.SelectedIndexChanged += new System.EventHandler(this.cmbuser_SelectedIndexChanged);
            // 
            // lblUser
            // 
            resources.ApplyResources(this.lblUser, "lblUser");
            this.lblUser.Name = "lblUser";
            this.lblUser.RequiredField = false;
            // 
            // chkall
            // 
            resources.ApplyResources(this.chkall, "chkall");
            this.chkall.Name = "chkall";
            this.chkall.UseVisualStyleBackColor = true;
            this.chkall.CheckedChanged += new System.EventHandler(this.chkall_CheckedChanged);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.chkall);
            this.pnlMain.Controls.Add(this.cmbuser);
            this.pnlMain.Controls.Add(this.dgUserBranch);
            this.pnlMain.Controls.Add(this.lblUser);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // UserBranchMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.pnlMain);
            this.Name = "UserBranchMappingView";
            this.Load += new System.EventHandler(this.UserBranchMappingView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgUserBranch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblCaption;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atGridView dgUserBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbuser;
        private atACCFramework.UserControls.atLabel lblUser;
        private System.Windows.Forms.CheckBox chkall;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBranchCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBranchName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colsel;
    }
}