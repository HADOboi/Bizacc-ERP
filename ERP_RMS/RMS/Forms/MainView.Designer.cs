namespace RMS
{
    partial class MainView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainView));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblCap = new System.Windows.Forms.Label();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblusername = new RMS.Controls.LabelEx();
            this.flowpanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTableList = new System.Windows.Forms.Button();
            this.btnMasters = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnStockList = new System.Windows.Forms.Button();
            this.btnCloseCash = new System.Windows.Forms.Button();
            this.btnLogIn = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnOpenCompany = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.flowpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlHeader.Controls.Add(this.lblCap);
            this.pnlHeader.Controls.Add(this.btnMinimize);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(712, 66);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblCap
            // 
            this.lblCap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCap.Font = new System.Drawing.Font("Open Sans", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblCap.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCap.Location = new System.Drawing.Point(5, 12);
            this.lblCap.Name = "lblCap";
            this.lblCap.Size = new System.Drawing.Size(551, 43);
            this.lblCap.TabIndex = 130;
            this.lblCap.Text = "    RMS";
            this.lblCap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("Verdana", 21.75F);
            this.btnMinimize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMinimize.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnMinimize.Location = new System.Drawing.Point(573, 3);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(64, 65);
            this.btnMinimize.TabIndex = 115;
            this.btnMinimize.TabStop = false;
            this.btnMinimize.Text = "-";
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Open Sans SemiBold", 15F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(643, 3);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(64, 65);
            this.btnClose.TabIndex = 114;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.lblusername);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 484);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(712, 66);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblusername
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.ForeColor = System.Drawing.Color.Silver;
            this.lblusername.Location = new System.Drawing.Point(12, 39);
            this.lblusername.Name = "lblusername";
            this.lblusername.Size = new System.Drawing.Size(16, 18);
            this.lblusername.TabIndex = 0;
            this.lblusername.Text = "--";
            // 
            // flowpanel
            // 
            this.flowpanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.flowpanel.Controls.Add(this.btnTableList);
            this.flowpanel.Controls.Add(this.btnMasters);
            this.flowpanel.Controls.Add(this.btnSales);
            this.flowpanel.Controls.Add(this.btnStockList);
            this.flowpanel.Controls.Add(this.btnCloseCash);
            this.flowpanel.Controls.Add(this.btnLogIn);
            this.flowpanel.Controls.Add(this.btnSettings);
            this.flowpanel.Controls.Add(this.btnOpenCompany);
            this.flowpanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowpanel.Location = new System.Drawing.Point(247, 68);
            this.flowpanel.Name = "flowpanel";
            this.flowpanel.Size = new System.Drawing.Size(213, 411);
            this.flowpanel.TabIndex = 3;
            // 
            // btnTableList
            // 
            this.btnTableList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTableList.Enabled = false;
            this.btnTableList.FlatAppearance.BorderSize = 0;
            this.btnTableList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTableList.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnTableList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnTableList.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnTableList.Location = new System.Drawing.Point(3, 3);
            this.btnTableList.Name = "btnTableList";
            this.btnTableList.Size = new System.Drawing.Size(206, 42);
            this.btnTableList.TabIndex = 4;
            this.btnTableList.Text = "&Table List";
            this.btnTableList.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTableList.UseVisualStyleBackColor = false;
            this.btnTableList.Click += new System.EventHandler(this.btnTableList_Click);
            // 
            // btnMasters
            // 
            this.btnMasters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnMasters.Enabled = false;
            this.btnMasters.FlatAppearance.BorderSize = 0;
            this.btnMasters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasters.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnMasters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnMasters.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnMasters.Location = new System.Drawing.Point(3, 51);
            this.btnMasters.Name = "btnMasters";
            this.btnMasters.Size = new System.Drawing.Size(206, 42);
            this.btnMasters.TabIndex = 5;
            this.btnMasters.Text = "&Masters";
            this.btnMasters.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMasters.UseVisualStyleBackColor = false;
            this.btnMasters.Click += new System.EventHandler(this.btnMasters_Click);
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSales.Enabled = false;
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSales.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSales.Location = new System.Drawing.Point(3, 99);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(206, 42);
            this.btnSales.TabIndex = 6;
            this.btnSales.Text = "&Sales";
            this.btnSales.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnStockList
            // 
            this.btnStockList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnStockList.Enabled = false;
            this.btnStockList.FlatAppearance.BorderSize = 0;
            this.btnStockList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockList.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnStockList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnStockList.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnStockList.Location = new System.Drawing.Point(3, 147);
            this.btnStockList.Name = "btnStockList";
            this.btnStockList.Size = new System.Drawing.Size(206, 42);
            this.btnStockList.TabIndex = 7;
            this.btnStockList.Text = "Stock &List";
            this.btnStockList.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStockList.UseVisualStyleBackColor = false;
            // 
            // btnCloseCash
            // 
            this.btnCloseCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCloseCash.Enabled = false;
            this.btnCloseCash.FlatAppearance.BorderSize = 0;
            this.btnCloseCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseCash.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnCloseCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCloseCash.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCloseCash.Location = new System.Drawing.Point(3, 195);
            this.btnCloseCash.Name = "btnCloseCash";
            this.btnCloseCash.Size = new System.Drawing.Size(206, 42);
            this.btnCloseCash.TabIndex = 8;
            this.btnCloseCash.Text = "&Close Cash Report";
            this.btnCloseCash.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCloseCash.UseVisualStyleBackColor = false;
            this.btnCloseCash.Click += new System.EventHandler(this.btnCloseCash_Click);
            // 
            // btnLogIn
            // 
            this.btnLogIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnLogIn.FlatAppearance.BorderSize = 0;
            this.btnLogIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogIn.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnLogIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnLogIn.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnLogIn.Location = new System.Drawing.Point(3, 243);
            this.btnLogIn.Name = "btnLogIn";
            this.btnLogIn.Size = new System.Drawing.Size(206, 42);
            this.btnLogIn.TabIndex = 10;
            this.btnLogIn.Text = "Log In";
            this.btnLogIn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogIn.UseVisualStyleBackColor = false;
            this.btnLogIn.Click += new System.EventHandler(this.btnLogIn_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSettings.Enabled = false;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSettings.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSettings.Location = new System.Drawing.Point(3, 291);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(206, 42);
            this.btnSettings.TabIndex = 9;
            this.btnSettings.Text = "Settings";
            this.btnSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnOpenCompany
            // 
            this.btnOpenCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOpenCompany.FlatAppearance.BorderSize = 0;
            this.btnOpenCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenCompany.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnOpenCompany.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOpenCompany.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOpenCompany.Location = new System.Drawing.Point(3, 339);
            this.btnOpenCompany.Name = "btnOpenCompany";
            this.btnOpenCompany.Size = new System.Drawing.Size(206, 42);
            this.btnOpenCompany.TabIndex = 11;
            this.btnOpenCompany.Text = "Open Company";
            this.btnOpenCompany.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOpenCompany.UseVisualStyleBackColor = false;
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(712, 550);
            this.Controls.Add(this.flowpanel);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MainView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainView_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.flowpanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.FlowLayoutPanel flowpanel;
        private System.Windows.Forms.Button btnTableList;
        private System.Windows.Forms.Button btnMasters;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnStockList;
        private System.Windows.Forms.Button btnCloseCash;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Label lblCap;
        private System.Windows.Forms.Button btnLogIn;
        private System.Windows.Forms.Button btnOpenCompany;
        private Controls.LabelEx lblusername;
    }
}