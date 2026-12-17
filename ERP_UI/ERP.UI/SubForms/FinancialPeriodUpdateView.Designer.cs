namespace atACC.UI.SubForms
{
    partial class FinancialPeriodUpdateView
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
            this.btnClose = new System.Windows.Forms.Button();
            this.lblLogin = new atACCFramework.UserControls.atLabel();
            this.btnSepearator1 = new System.Windows.Forms.Button();
            this.cmbFinancialPeriod = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.dtFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.dtTo = new atACCFramework.UserControls.atDateTimePicker();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.btnUpdate = new atACCFramework.UserControls.atButton();
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblSql = new System.Windows.Forms.Label();
            this.pnlProgress.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(491, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 166;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Editable = false;
            this.lblLogin.Edited = false;
            this.lblLogin.Font = new System.Drawing.Font("Open Sans SemiBold", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblLogin.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblLogin.Location = new System.Drawing.Point(12, 7);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.RequiredField = false;
            this.lblLogin.Size = new System.Drawing.Size(251, 28);
            this.lblLogin.TabIndex = 169;
            this.lblLogin.Text = "Financial Period Update";
            // 
            // btnSepearator1
            // 
            this.btnSepearator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderSize = 0;
            this.btnSepearator1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepearator1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSepearator1.Location = new System.Drawing.Point(17, 38);
            this.btnSepearator1.Name = "btnSepearator1";
            this.btnSepearator1.Size = new System.Drawing.Size(319, 1);
            this.btnSepearator1.TabIndex = 170;
            this.btnSepearator1.UseVisualStyleBackColor = false;
            // 
            // cmbFinancialPeriod
            // 
            this.cmbFinancialPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFinancialPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFinancialPeriod.DropDownHeight = 300;
            this.cmbFinancialPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFinancialPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFinancialPeriod.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbFinancialPeriod.FormattingEnabled = true;
            this.cmbFinancialPeriod.IntegralHeight = false;
            this.cmbFinancialPeriod.Location = new System.Drawing.Point(139, 60);
            this.cmbFinancialPeriod.Name = "cmbFinancialPeriod";
            this.cmbFinancialPeriod.Size = new System.Drawing.Size(360, 26);
            this.cmbFinancialPeriod.TabIndex = 171;
            this.cmbFinancialPeriod.SelectedValueChanged += new System.EventHandler(this.cmbFinancialPeriod_SelectedValueChanged);
            // 
            // atLabel3
            // 
            this.atLabel3.AutoSize = true;
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel3.Location = new System.Drawing.Point(24, 69);
            this.atLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(108, 18);
            this.atLabel3.TabIndex = 172;
            this.atLabel3.Text = "Financial Period :";
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(24, 109);
            this.atLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(77, 18);
            this.atLabel1.TabIndex = 173;
            this.atLabel1.Text = "From Date :";
            // 
            // dtFrom
            // 
            this.dtFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtFrom.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFrom.Checked = true;
            this.dtFrom.CustomFormat = null;
            this.dtFrom.DisableCheckingFinancialPeriod = false;
            this.dtFrom.DisbaleDateTimeFormat = false;
            this.dtFrom.DisbaleShortDateTimeFormat = false;
            this.dtFrom.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(139, 100);
            this.dtFrom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(135, 27);
            this.dtFrom.TabIndex = 174;
            this.dtFrom.Value = new System.DateTime(2019, 6, 26, 7, 4, 56, 657);
            // 
            // dtTo
            // 
            this.dtTo.BackColor = System.Drawing.Color.Transparent;
            this.dtTo.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTo.Checked = true;
            this.dtTo.CustomFormat = null;
            this.dtTo.DisableCheckingFinancialPeriod = false;
            this.dtTo.DisbaleDateTimeFormat = false;
            this.dtTo.DisbaleShortDateTimeFormat = false;
            this.dtTo.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(364, 100);
            this.dtTo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(135, 27);
            this.dtTo.TabIndex = 176;
            this.dtTo.Value = new System.DateTime(2019, 6, 26, 7, 4, 56, 657);
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(281, 109);
            this.atLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(60, 18);
            this.atLabel2.TabIndex = 175;
            this.atLabel2.Text = "To Date :";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnUpdate.Location = new System.Drawing.Point(374, 151);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(125, 35);
            this.btnUpdate.TabIndex = 177;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // pnlProgress
            // 
            this.pnlProgress.Controls.Add(this.lblSql);
            this.pnlProgress.Controls.Add(this.progressBar);
            this.pnlProgress.Location = new System.Drawing.Point(12, 192);
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Size = new System.Drawing.Size(497, 173);
            this.pnlProgress.TabIndex = 178;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(5, 143);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(489, 23);
            this.progressBar.TabIndex = 0;
            // 
            // lblSql
            // 
            this.lblSql.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSql.Location = new System.Drawing.Point(5, 9);
            this.lblSql.Name = "lblSql";
            this.lblSql.Size = new System.Drawing.Size(489, 131);
            this.lblSql.TabIndex = 1;
            // 
            // FinancialPeriodUpdateView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(521, 377);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.cmbFinancialPeriod);
            this.Controls.Add(this.atLabel3);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.btnSepearator1);
            this.Controls.Add(this.btnClose);
            this.Name = "FinancialPeriodUpdateView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Financial Period Update";
            this.pnlProgress.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblLogin;
        private System.Windows.Forms.Button btnSepearator1;
        private atACCFramework.UserControls.ComboBoxExt cmbFinancialPeriod;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atDateTimePicker dtFrom;
        private atACCFramework.UserControls.atDateTimePicker dtTo;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atButton btnUpdate;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.Label lblSql;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}