namespace atACC.CRM.Tasks
{
    partial class frmImport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmImport));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pbar = new atACCFramework.UserControls.UserControls.CircularProgressBar();
            this.lblNotification = new atACCFramework.UserControls.atLabel();
            this.dgMapp = new System.Windows.Forms.DataGridView();
            this.colDestination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSource = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lblSourceLocation = new atACCFramework.UserControls.atLabel();
            this.radOpeningWarranty = new System.Windows.Forms.RadioButton();
            this.radParty = new System.Windows.Forms.RadioButton();
            this.btnGetFields = new atACCFramework.UserControls.atButton();
            this.lstTables = new System.Windows.Forms.CheckedListBox();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose1 = new atACCFramework.UserControls.atButton();
            this.btnStart = new atACCFramework.UserControls.atButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.bindMapp = new System.Windows.Forms.BindingSource(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.lblDeleteImportedDate = new System.Windows.Forms.LinkLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMapp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindMapp)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnSeperator0
            // 
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            resources.ApplyResources(this.btnClose, "btnClose");
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblDeleteImportedDate);
            this.pnlMain.Controls.Add(this.pbar);
            this.pnlMain.Controls.Add(this.lblNotification);
            this.pnlMain.Controls.Add(this.dgMapp);
            this.pnlMain.Controls.Add(this.lblSourceLocation);
            this.pnlMain.Controls.Add(this.radOpeningWarranty);
            this.pnlMain.Controls.Add(this.radParty);
            this.pnlMain.Controls.Add(this.btnGetFields);
            this.pnlMain.Controls.Add(this.lstTables);
            this.pnlMain.Controls.Add(this.btnBrowse);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.btnClose1);
            this.pnlMain.Controls.Add(this.btnStart);
            this.pnlMain.Name = "pnlMain";
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.ForeColor = System.Drawing.Color.DimGray;
            this.pbar.LineColor = System.Drawing.Color.Silver;
            this.pbar.Maximum = ((long)(100));
            this.pbar.Name = "pbar";
            this.pbar.ProgressColor1 = System.Drawing.Color.CadetBlue;
            this.pbar.ProgressColor2 = System.Drawing.Color.Orange;
            this.pbar.ProgressShape = atACCFramework.UserControls.UserControls.CircularProgressBar._ProgressShape.Flat;
            this.pbar.Value = ((long)(0));
            // 
            // lblNotification
            // 
            resources.ApplyResources(this.lblNotification, "lblNotification");
            this.lblNotification.ForeColor = System.Drawing.Color.Crimson;
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.RequiredField = false;
            // 
            // dgMapp
            // 
            this.dgMapp.AllowUserToAddRows = false;
            resources.ApplyResources(this.dgMapp, "dgMapp");
            this.dgMapp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMapp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgMapp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgMapp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDestination,
            this.colSource});
            this.dgMapp.EnableHeadersVisualStyles = false;
            this.dgMapp.Name = "dgMapp";
            // 
            // colDestination
            // 
            this.colDestination.DataPropertyName = "Destination";
            resources.ApplyResources(this.colDestination, "colDestination");
            this.colDestination.Name = "colDestination";
            this.colDestination.ReadOnly = true;
            // 
            // colSource
            // 
            this.colSource.DataPropertyName = "Source";
            this.colSource.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colSource.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colSource, "colSource");
            this.colSource.Name = "colSource";
            // 
            // lblSourceLocation
            // 
            resources.ApplyResources(this.lblSourceLocation, "lblSourceLocation");
            this.lblSourceLocation.Name = "lblSourceLocation";
            this.lblSourceLocation.RequiredField = false;
            // 
            // radOpeningWarranty
            // 
            resources.ApplyResources(this.radOpeningWarranty, "radOpeningWarranty");
            this.radOpeningWarranty.Name = "radOpeningWarranty";
            this.radOpeningWarranty.UseVisualStyleBackColor = true;
            // 
            // radParty
            // 
            resources.ApplyResources(this.radParty, "radParty");
            this.radParty.Checked = true;
            this.radParty.Name = "radParty";
            this.radParty.TabStop = true;
            this.radParty.UseVisualStyleBackColor = true;
            // 
            // btnGetFields
            // 
            this.btnGetFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnGetFields.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnGetFields, "btnGetFields");
            this.btnGetFields.ForeColor = System.Drawing.Color.White;
            this.btnGetFields.Name = "btnGetFields";
            this.btnGetFields.UseVisualStyleBackColor = false;
            this.btnGetFields.Click += new System.EventHandler(this.btnGetFields_Click);
            // 
            // lstTables
            // 
            resources.ApplyResources(this.lstTables, "lstTables");
            this.lstTables.FormattingEnabled = true;
            this.lstTables.MultiColumn = true;
            this.lstTables.Name = "lstTables";
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnBrowse, "btnBrowse");
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // btnClose1
            // 
            this.btnClose1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnClose1, "btnClose1");
            this.btnClose1.ForeColor = System.Drawing.Color.White;
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.UseVisualStyleBackColor = false;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnStart.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnStart, "btnStart");
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Name = "btnStart";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // lblDeleteImportedDate
            // 
            resources.ApplyResources(this.lblDeleteImportedDate, "lblDeleteImportedDate");
            this.lblDeleteImportedDate.Name = "lblDeleteImportedDate";
            this.lblDeleteImportedDate.TabStop = true;
            this.lblDeleteImportedDate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblDeleteImportedDate_LinkClicked);
            // 
            // frmImport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmImport";
            this.Load += new System.EventHandler(this.frmImport_Load);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMapp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindMapp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnClose1;
        private atACCFramework.UserControls.atButton btnStart;
        private atACCFramework.UserControls.atButton btnBrowse;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atButton btnGetFields;
        private System.Windows.Forms.CheckedListBox lstTables;
        private System.Windows.Forms.RadioButton radOpeningWarranty;
        private System.Windows.Forms.RadioButton radParty;
        private System.Windows.Forms.DataGridView dgMapp;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.BindingSource bindMapp;
        private System.Windows.Forms.ToolTip toolTip1;
        private atACCFramework.UserControls.atLabel lblSourceLocation;
        private atACCFramework.UserControls.UserControls.CircularProgressBar pbar;
        private atACCFramework.UserControls.atLabel lblNotification;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestination;
        private System.Windows.Forms.DataGridViewComboBoxColumn colSource;
        private System.Windows.Forms.LinkLabel lblDeleteImportedDate;
    }
}