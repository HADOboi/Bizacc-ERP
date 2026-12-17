namespace PDTUpdate
{
    partial class PDTUpdateView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PDTUpdateView));
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.lblCaption = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtservername = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtdatabasename = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtconnectionid = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnReadings = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnReplace = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblstatus = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.chkautoupdateStock = new atACCFramework.UserControls.atCheckBox();
            this.cmbFinancialPeriod = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbLoginBranch = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rdoAsStockAdjustment = new System.Windows.Forms.RadioButton();
            this.rdoAsOpeningStock = new System.Windows.Forms.RadioButton();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(482, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 36);
            this.btnClose.TabIndex = 21;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("Verdana", 18F);
            this.btnMinimize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMinimize.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnMinimize.Location = new System.Drawing.Point(448, 3);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(30, 36);
            this.btnMinimize.TabIndex = 20;
            this.btnMinimize.TabStop = false;
            this.btnMinimize.Text = "-";
            this.btnMinimize.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // lblCaption
            // 
            this.lblCaption.AutoSize = true;
            this.lblCaption.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaption.Location = new System.Drawing.Point(10, 5);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(120, 26);
            this.lblCaption.TabIndex = 19;
            this.lblCaption.Text = "PDT Update";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(51, 54);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 18);
            this.label10.TabIndex = 27;
            this.label10.Text = "Server Name";
            // 
            // txtservername
            // 
            this.txtservername.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtservername.Location = new System.Drawing.Point(142, 51);
            this.txtservername.Name = "txtservername";
            this.txtservername.Size = new System.Drawing.Size(324, 25);
            this.txtservername.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 18);
            this.label1.TabIndex = 29;
            this.label1.Text = "Database Name";
            // 
            // txtdatabasename
            // 
            this.txtdatabasename.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdatabasename.Location = new System.Drawing.Point(141, 81);
            this.txtdatabasename.Name = "txtdatabasename";
            this.txtdatabasename.Size = new System.Drawing.Size(324, 25);
            this.txtdatabasename.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(42, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 18);
            this.label2.TabIndex = 31;
            this.label2.Text = "Connection ID";
            // 
            // txtconnectionid
            // 
            this.txtconnectionid.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtconnectionid.Location = new System.Drawing.Point(141, 111);
            this.txtconnectionid.Name = "txtconnectionid";
            this.txtconnectionid.Size = new System.Drawing.Size(324, 25);
            this.txtconnectionid.TabIndex = 2;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.btnReadings);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnReplace);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnUpdate);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 303);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(514, 96);
            this.pnlFooter.TabIndex = 33;
            // 
            // btnReadings
            // 
            this.btnReadings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnReadings.FlatAppearance.BorderSize = 0;
            this.btnReadings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadings.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReadings.ForeColor = System.Drawing.Color.White;
            this.btnReadings.Location = new System.Drawing.Point(272, 49);
            this.btnReadings.Name = "btnReadings";
            this.btnReadings.Size = new System.Drawing.Size(236, 43);
            this.btnReadings.TabIndex = 41;
            this.btnReadings.Text = "Readings";
            this.btnReadings.UseVisualStyleBackColor = false;
            this.btnReadings.Click += new System.EventHandler(this.btnReadings_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(5, 49);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(118, 43);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "&Clear Data";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnReplace
            // 
            this.btnReplace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnReplace.FlatAppearance.BorderSize = 0;
            this.btnReplace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReplace.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReplace.ForeColor = System.Drawing.Color.White;
            this.btnReplace.Location = new System.Drawing.Point(129, 3);
            this.btnReplace.Name = "btnReplace";
            this.btnReplace.Size = new System.Drawing.Size(137, 43);
            this.btnReplace.TabIndex = 3;
            this.btnReplace.Text = "Replace Char";
            this.btnReplace.UseVisualStyleBackColor = false;
            this.btnReplace.Click += new System.EventHandler(this.btnReplace_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(5, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(118, 43);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(272, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(236, 43);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lblstatus
            // 
            this.lblstatus.AutoSize = true;
            this.lblstatus.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatus.Location = new System.Drawing.Point(2, 268);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(16, 18);
            this.lblstatus.TabIndex = 34;
            this.lblstatus.Text = "--";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // chkautoupdateStock
            // 
            this.chkautoupdateStock.AutoSize = true;
            this.chkautoupdateStock.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.chkautoupdateStock.Location = new System.Drawing.Point(142, 208);
            this.chkautoupdateStock.Name = "chkautoupdateStock";
            this.chkautoupdateStock.Size = new System.Drawing.Size(243, 22);
            this.chkautoupdateStock.TabIndex = 35;
            this.chkautoupdateStock.Text = "Auto update stock while reading pdt";
            this.chkautoupdateStock.UseVisualStyleBackColor = true;
            this.chkautoupdateStock.CheckedChanged += new System.EventHandler(this.chkautoupdateStock_CheckedChanged);
            // 
            // cmbFinancialPeriod
            // 
            this.cmbFinancialPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFinancialPeriod.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbFinancialPeriod.FormattingEnabled = true;
            this.cmbFinancialPeriod.Location = new System.Drawing.Point(142, 172);
            this.cmbFinancialPeriod.Name = "cmbFinancialPeriod";
            this.cmbFinancialPeriod.Size = new System.Drawing.Size(324, 26);
            this.cmbFinancialPeriod.TabIndex = 37;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.label6.Location = new System.Drawing.Point(34, 178);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 18);
            this.label6.TabIndex = 39;
            this.label6.Text = "Financial Period";
            // 
            // cmbLoginBranch
            // 
            this.cmbLoginBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoginBranch.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbLoginBranch.FormattingEnabled = true;
            this.cmbLoginBranch.Location = new System.Drawing.Point(142, 141);
            this.cmbLoginBranch.Name = "cmbLoginBranch";
            this.cmbLoginBranch.Size = new System.Drawing.Size(324, 26);
            this.cmbLoginBranch.TabIndex = 36;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.label5.Location = new System.Drawing.Point(50, 147);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 18);
            this.label5.TabIndex = 38;
            this.label5.Text = "Login Branch";
            // 
            // rdoAsStockAdjustment
            // 
            this.rdoAsStockAdjustment.AutoSize = true;
            this.rdoAsStockAdjustment.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAsStockAdjustment.Location = new System.Drawing.Point(141, 239);
            this.rdoAsStockAdjustment.Name = "rdoAsStockAdjustment";
            this.rdoAsStockAdjustment.Size = new System.Drawing.Size(149, 22);
            this.rdoAsStockAdjustment.TabIndex = 41;
            this.rdoAsStockAdjustment.TabStop = true;
            this.rdoAsStockAdjustment.Text = "As Stock Adjustment";
            this.rdoAsStockAdjustment.UseVisualStyleBackColor = true;
            // 
            // rdoAsOpeningStock
            // 
            this.rdoAsOpeningStock.AutoSize = true;
            this.rdoAsOpeningStock.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAsOpeningStock.Location = new System.Drawing.Point(306, 239);
            this.rdoAsOpeningStock.Name = "rdoAsOpeningStock";
            this.rdoAsOpeningStock.Size = new System.Drawing.Size(130, 22);
            this.rdoAsOpeningStock.TabIndex = 42;
            this.rdoAsOpeningStock.TabStop = true;
            this.rdoAsOpeningStock.Text = "As Opening Stock";
            this.rdoAsOpeningStock.UseVisualStyleBackColor = true;
            // 
            // PDTUpdateView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 399);
            this.Controls.Add(this.rdoAsOpeningStock);
            this.Controls.Add(this.rdoAsStockAdjustment);
            this.Controls.Add(this.cmbFinancialPeriod);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbLoginBranch);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chkautoupdateStock);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtconnectionid);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtdatabasename);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtservername);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnMinimize);
            this.Controls.Add(this.lblCaption);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PDTUpdateView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PDT Update";
            this.Load += new System.EventHandler(this.PDTUpdateView_Load);
            this.Shown += new System.EventHandler(this.PDTUpdateView_Shown);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtservername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtdatabasename;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtconnectionid;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private atACCFramework.UserControls.atCheckBox chkautoupdateStock;
        private System.Windows.Forms.ComboBox cmbFinancialPeriod;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbLoginBranch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnReplace;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnReadings;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.RadioButton rdoAsStockAdjustment;
        private System.Windows.Forms.RadioButton rdoAsOpeningStock;
    }
}

