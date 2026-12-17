namespace PushTransactions
{
    partial class PushTransactionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PushTransactionView));
            this.label10 = new System.Windows.Forms.Label();
            this.txtservername = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSourceDb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDestinationDb = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtto = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dtfrom = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnUpdatePurchase = new System.Windows.Forms.Button();
            this.btnDownloadMasterData = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdateSales = new System.Windows.Forms.Button();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnUpdatePurchaseRet = new System.Windows.Forms.Button();
            this.btnUpdateSalesReturn = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(20, 15);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 18);
            this.label10.TabIndex = 29;
            this.label10.Text = "Server Name";
            // 
            // txtservername
            // 
            this.txtservername.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtservername.Location = new System.Drawing.Point(110, 12);
            this.txtservername.Name = "txtservername";
            this.txtservername.Size = new System.Drawing.Size(292, 25);
            this.txtservername.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(36, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 18);
            this.label1.TabIndex = 31;
            this.label1.Text = "Source Db";
            // 
            // txtSourceDb
            // 
            this.txtSourceDb.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSourceDb.Location = new System.Drawing.Point(110, 43);
            this.txtSourceDb.Name = "txtSourceDb";
            this.txtSourceDb.Size = new System.Drawing.Size(292, 25);
            this.txtSourceDb.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 18);
            this.label2.TabIndex = 33;
            this.label2.Text = "Destination Db";
            // 
            // txtDestinationDb
            // 
            this.txtDestinationDb.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDestinationDb.Location = new System.Drawing.Point(110, 74);
            this.txtDestinationDb.Name = "txtDestinationDb";
            this.txtDestinationDb.Size = new System.Drawing.Size(292, 25);
            this.txtDestinationDb.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtto);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtfrom);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(11, 108);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(394, 100);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Period";
            // 
            // dtto
            // 
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtto.Location = new System.Drawing.Point(58, 59);
            this.dtto.Name = "dtto";
            this.dtto.Size = new System.Drawing.Size(318, 25);
            this.dtto.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "To";
            // 
            // dtfrom
            // 
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtfrom.Location = new System.Drawing.Point(58, 25);
            this.dtfrom.Name = "dtfrom";
            this.dtfrom.Size = new System.Drawing.Size(318, 25);
            this.dtfrom.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 18);
            this.label3.TabIndex = 0;
            this.label3.Text = "From";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnUpdatePurchaseRet);
            this.panel1.Controls.Add(this.btnUpdateSalesReturn);
            this.panel1.Controls.Add(this.btnUpdatePurchase);
            this.panel1.Controls.Add(this.btnDownloadMasterData);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btnUpdateSales);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 214);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(414, 132);
            this.panel1.TabIndex = 4;
            // 
            // btnUpdatePurchase
            // 
            this.btnUpdatePurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdatePurchase.FlatAppearance.BorderSize = 0;
            this.btnUpdatePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePurchase.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePurchase.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePurchase.Location = new System.Drawing.Point(13, 68);
            this.btnUpdatePurchase.Name = "btnUpdatePurchase";
            this.btnUpdatePurchase.Size = new System.Drawing.Size(93, 53);
            this.btnUpdatePurchase.TabIndex = 3;
            this.btnUpdatePurchase.Text = "&Update Purchase";
            this.btnUpdatePurchase.UseVisualStyleBackColor = false;
            this.btnUpdatePurchase.Click += new System.EventHandler(this.btnUpdatePurchase_Click);
            // 
            // btnDownloadMasterData
            // 
            this.btnDownloadMasterData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDownloadMasterData.FlatAppearance.BorderSize = 0;
            this.btnDownloadMasterData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadMasterData.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownloadMasterData.ForeColor = System.Drawing.Color.White;
            this.btnDownloadMasterData.Location = new System.Drawing.Point(112, 9);
            this.btnDownloadMasterData.Name = "btnDownloadMasterData";
            this.btnDownloadMasterData.Size = new System.Drawing.Size(93, 53);
            this.btnDownloadMasterData.TabIndex = 2;
            this.btnDownloadMasterData.Text = "Download Masters";
            this.btnDownloadMasterData.UseVisualStyleBackColor = false;
            this.btnDownloadMasterData.Click += new System.EventHandler(this.btnDownloadMasterData_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(12, 9);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(93, 53);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Save Settings";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdateSales
            // 
            this.btnUpdateSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdateSales.FlatAppearance.BorderSize = 0;
            this.btnUpdateSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSales.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateSales.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSales.Location = new System.Drawing.Point(212, 9);
            this.btnUpdateSales.Name = "btnUpdateSales";
            this.btnUpdateSales.Size = new System.Drawing.Size(93, 53);
            this.btnUpdateSales.TabIndex = 1;
            this.btnUpdateSales.Text = "&Update Sales";
            this.btnUpdateSales.UseVisualStyleBackColor = false;
            this.btnUpdateSales.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // btnUpdatePurchaseRet
            // 
            this.btnUpdatePurchaseRet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdatePurchaseRet.FlatAppearance.BorderSize = 0;
            this.btnUpdatePurchaseRet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePurchaseRet.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePurchaseRet.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePurchaseRet.Location = new System.Drawing.Point(112, 68);
            this.btnUpdatePurchaseRet.Name = "btnUpdatePurchaseRet";
            this.btnUpdatePurchaseRet.Size = new System.Drawing.Size(93, 53);
            this.btnUpdatePurchaseRet.TabIndex = 5;
            this.btnUpdatePurchaseRet.Text = "&Update Purch. Ret.";
            this.btnUpdatePurchaseRet.UseVisualStyleBackColor = false;
            this.btnUpdatePurchaseRet.Click += new System.EventHandler(this.btnUpdatePurchaseRet_Click);
            // 
            // btnUpdateSalesReturn
            // 
            this.btnUpdateSalesReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdateSalesReturn.FlatAppearance.BorderSize = 0;
            this.btnUpdateSalesReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSalesReturn.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateSalesReturn.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSalesReturn.Location = new System.Drawing.Point(312, 9);
            this.btnUpdateSalesReturn.Name = "btnUpdateSalesReturn";
            this.btnUpdateSalesReturn.Size = new System.Drawing.Size(93, 53);
            this.btnUpdateSalesReturn.TabIndex = 4;
            this.btnUpdateSalesReturn.Text = "&Update Sales Ret.";
            this.btnUpdateSalesReturn.UseVisualStyleBackColor = false;
            this.btnUpdateSalesReturn.Click += new System.EventHandler(this.btnUpdateSalesReturn_Click);
            // 
            // PushTransactionView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 346);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDestinationDb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSourceDb);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtservername);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PushTransactionView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Push Transactions";
            this.Load += new System.EventHandler(this.PushTransactionView_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtservername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSourceDb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDestinationDb;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdateSales;
        private System.Windows.Forms.DateTimePicker dtto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtfrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private System.Windows.Forms.Button btnDownloadMasterData;
        private System.Windows.Forms.Button btnUpdatePurchase;
        private System.Windows.Forms.Button btnUpdatePurchaseRet;
        private System.Windows.Forms.Button btnUpdateSalesReturn;
    }
}