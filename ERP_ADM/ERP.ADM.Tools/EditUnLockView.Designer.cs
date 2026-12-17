namespace atACC.ADM.Tools
{
    partial class EditUnLockView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditUnLockView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.dgEditLocks = new atACCFramework.UserControls.atGridView();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbTransactions = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new atACCFramework.UserControls.atLabel();
            this.cmbLoginUser = new atACCFramework.UserControls.ComboBoxExt();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.btnApply = new atACCFramework.UserControls.atButton();
            this.pnlHeading = new System.Windows.Forms.Panel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose2 = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnSearch = new System.Windows.Forms.Button();
            this.bindEditUnLocks = new System.Windows.Forms.BindingSource(this.components);
            this.col_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TransactionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NoofEdit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEditLocks)).BeginInit();
            this.atPanel2.SuspendLayout();
            this.pnlHeading.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindEditUnLocks)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atLabel2);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.dgEditLocks);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.cmbTransactions);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.cmbLoginUser);
            this.errorProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errorProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errorProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errorProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // dgEditLocks
            // 
            resources.ApplyResources(this.dgEditLocks, "dgEditLocks");
            this.dgEditLocks.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgEditLocks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgEditLocks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgEditLocks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgEditLocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgEditLocks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_ID,
            this.col_TransactionID,
            this.col_VoucherNo,
            this.col_NoofEdit});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgEditLocks.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgEditLocks.EnableHeadersVisualStyles = false;
            this.dgEditLocks.EnterKeyNavigation = false;
            this.errorProvider.SetError(this.dgEditLocks, resources.GetString("dgEditLocks.Error"));
            this.errorProvider.SetIconAlignment(this.dgEditLocks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgEditLocks.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.dgEditLocks, ((int)(resources.GetObject("dgEditLocks.IconPadding"))));
            this.dgEditLocks.LastKey = System.Windows.Forms.Keys.None;
            this.dgEditLocks.Name = "dgEditLocks";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgEditLocks.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgEditLocks.sGridID = null;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errorProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errorProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbTransactions
            // 
            resources.ApplyResources(this.cmbTransactions, "cmbTransactions");
            this.cmbTransactions.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransactions.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransactions.DropDownHeight = 300;
            this.cmbTransactions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errorProvider.SetError(this.cmbTransactions, resources.GetString("cmbTransactions.Error"));
            this.cmbTransactions.FormattingEnabled = true;
            this.errorProvider.SetIconAlignment(this.cmbTransactions, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbTransactions.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.cmbTransactions, ((int)(resources.GetObject("cmbTransactions.IconPadding"))));
            this.cmbTransactions.Name = "cmbTransactions";
            this.cmbTransactions.SelectedValueChanged += new System.EventHandler(this.cmbTransactions_SelectedValueChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errorProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.errorProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            this.label1.RequiredField = false;
            // 
            // cmbLoginUser
            // 
            resources.ApplyResources(this.cmbLoginUser, "cmbLoginUser");
            this.cmbLoginUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLoginUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLoginUser.DropDownHeight = 300;
            this.cmbLoginUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errorProvider.SetError(this.cmbLoginUser, resources.GetString("cmbLoginUser.Error"));
            this.cmbLoginUser.FormattingEnabled = true;
            this.errorProvider.SetIconAlignment(this.cmbLoginUser, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLoginUser.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.cmbLoginUser, ((int)(resources.GetObject("cmbLoginUser.IconPadding"))));
            this.cmbLoginUser.Name = "cmbLoginUser";
            this.cmbLoginUser.SelectedValueChanged += new System.EventHandler(this.cmbLoginUser_SelectedValueChanged);
            // 
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.btnClose);
            this.atPanel2.Controls.Add(this.btnApply);
            this.errorProvider.SetError(this.atPanel2, resources.GetString("atPanel2.Error"));
            this.errorProvider.SetIconAlignment(this.atPanel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel2.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.atPanel2, ((int)(resources.GetObject("atPanel2.IconPadding"))));
            this.atPanel2.Name = "atPanel2";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorProvider.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.errorProvider.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnApply
            // 
            resources.ApplyResources(this.btnApply, "btnApply");
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorProvider.SetError(this.btnApply, resources.GetString("btnApply.Error"));
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.errorProvider.SetIconAlignment(this.btnApply, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnApply.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.btnApply, ((int)(resources.GetObject("btnApply.IconPadding"))));
            this.btnApply.Name = "btnApply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // pnlHeading
            // 
            resources.ApplyResources(this.pnlHeading, "pnlHeading");
            this.pnlHeading.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeading.Controls.Add(this.lblHeading);
            this.errorProvider.SetError(this.pnlHeading, resources.GetString("pnlHeading.Error"));
            this.errorProvider.SetIconAlignment(this.pnlHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeading.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.pnlHeading, ((int)(resources.GetObject("pnlHeading.IconPadding"))));
            this.pnlHeading.Name = "pnlHeading";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errorProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errorProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose2
            // 
            resources.ApplyResources(this.btnClose2, "btnClose2");
            this.errorProvider.SetError(this.btnClose2, resources.GetString("btnClose2.Error"));
            this.btnClose2.FlatAppearance.BorderSize = 0;
            this.btnClose2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose2.ForeColor = System.Drawing.Color.DarkGray;
            this.errorProvider.SetIconAlignment(this.btnClose2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose2.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.btnClose2, ((int)(resources.GetObject("btnClose2.IconPadding"))));
            this.btnClose2.Name = "btnClose2";
            this.btnClose2.UseVisualStyleBackColor = true;
            this.btnClose2.Click += new System.EventHandler(this.btnClose2_Click);
            this.btnClose2.MouseEnter += new System.EventHandler(this.btnClose2_MouseEnter);
            this.btnClose2.MouseLeave += new System.EventHandler(this.btnClose2_MouseLeave);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            resources.ApplyResources(this.errorProvider, "errorProvider");
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Default;
            this.errorProvider.SetError(this.btnSearch, resources.GetString("btnSearch.Error"));
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.errorProvider.SetIconAlignment(this.btnSearch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSearch.IconAlignment"))));
            this.errorProvider.SetIconPadding(this.btnSearch, ((int)(resources.GetObject("btnSearch.IconPadding"))));
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // col_ID
            // 
            this.col_ID.DataPropertyName = "ID";
            resources.ApplyResources(this.col_ID, "col_ID");
            this.col_ID.Name = "col_ID";
            // 
            // col_TransactionID
            // 
            this.col_TransactionID.DataPropertyName = "TransactionID";
            resources.ApplyResources(this.col_TransactionID, "col_TransactionID");
            this.col_TransactionID.Name = "col_TransactionID";
            // 
            // col_VoucherNo
            // 
            this.col_VoucherNo.DataPropertyName = "VoucherNo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.col_VoucherNo.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            this.col_VoucherNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_NoofEdit
            // 
            this.col_NoofEdit.DataPropertyName = "NoofEdit";
            resources.ApplyResources(this.col_NoofEdit, "col_NoofEdit");
            this.col_NoofEdit.Name = "col_NoofEdit";
            // 
            // EditUnLockView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose2);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeading);
            this.Controls.Add(this.atPanel2);
            this.Name = "EditUnLockView";
            this.Load += new System.EventHandler(this.EditUnLockView_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEditLocks)).EndInit();
            this.atPanel2.ResumeLayout(false);
            this.pnlHeading.ResumeLayout(false);
            this.pnlHeading.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindEditUnLocks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel label1;
        private atACCFramework.UserControls.ComboBoxExt cmbLoginUser;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atButton btnApply;
        private System.Windows.Forms.Panel pnlHeading;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbTransactions;
        private System.Windows.Forms.Button btnClose2;
        private atACCFramework.UserControls.atGridView dgEditLocks;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.BindingSource bindEditUnLocks;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TransactionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NoofEdit;
    }
}