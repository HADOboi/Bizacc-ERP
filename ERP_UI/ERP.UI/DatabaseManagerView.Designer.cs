namespace atACC.UI
{
    partial class DatabaseManagerView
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
            this.txtSql = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnDeleteTrans = new System.Windows.Forms.Button();
            this.lblCompany = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDegrade = new System.Windows.Forms.Button();
            this.btnLocalDegrade = new System.Windows.Forms.Button();
            this.btnUpdateFY = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSql
            // 
            this.txtSql.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSql.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtSql.Location = new System.Drawing.Point(9, 35);
            this.txtSql.Multiline = true;
            this.txtSql.Name = "txtSql";
            this.txtSql.Size = new System.Drawing.Size(437, 168);
            this.txtSql.TabIndex = 0;
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRun.ForeColor = System.Drawing.SystemColors.Window;
            this.btnRun.Location = new System.Drawing.Point(9, 205);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(200, 33);
            this.btnRun.TabIndex = 1;
            this.btnRun.Text = "Run";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnDeleteTrans
            // 
            this.btnDeleteTrans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteTrans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTrans.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteTrans.ForeColor = System.Drawing.SystemColors.Window;
            this.btnDeleteTrans.Location = new System.Drawing.Point(246, 305);
            this.btnDeleteTrans.Name = "btnDeleteTrans";
            this.btnDeleteTrans.Size = new System.Drawing.Size(200, 33);
            this.btnDeleteTrans.TabIndex = 2;
            this.btnDeleteTrans.Text = "Delete All Transactions";
            this.btnDeleteTrans.UseVisualStyleBackColor = false;
            this.btnDeleteTrans.Click += new System.EventHandler(this.btnDeleteTrans_Click);
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompany.Location = new System.Drawing.Point(93, 6);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(47, 18);
            this.lblCompany.TabIndex = 3;
            this.lblCompany.Text = "label1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 18);
            this.label1.TabIndex = 4;
            this.label1.Text = "Company : ";
            // 
            // btnDegrade
            // 
            this.btnDegrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDegrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDegrade.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDegrade.ForeColor = System.Drawing.SystemColors.Window;
            this.btnDegrade.Location = new System.Drawing.Point(246, 205);
            this.btnDegrade.Name = "btnDegrade";
            this.btnDegrade.Size = new System.Drawing.Size(200, 33);
            this.btnDegrade.TabIndex = 5;
            this.btnDegrade.Text = "Degrade Server";
            this.btnDegrade.UseVisualStyleBackColor = false;
            this.btnDegrade.Click += new System.EventHandler(this.btnDegrade_Click);
            // 
            // btnLocalDegrade
            // 
            this.btnLocalDegrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnLocalDegrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocalDegrade.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLocalDegrade.ForeColor = System.Drawing.SystemColors.Window;
            this.btnLocalDegrade.Location = new System.Drawing.Point(246, 239);
            this.btnLocalDegrade.Name = "btnLocalDegrade";
            this.btnLocalDegrade.Size = new System.Drawing.Size(200, 33);
            this.btnLocalDegrade.TabIndex = 6;
            this.btnLocalDegrade.Text = "Degrade Client";
            this.btnLocalDegrade.UseVisualStyleBackColor = false;
            this.btnLocalDegrade.Click += new System.EventHandler(this.btnLocalDegrade_Click);
            // 
            // btnUpdateFY
            // 
            this.btnUpdateFY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdateFY.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateFY.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateFY.ForeColor = System.Drawing.SystemColors.Window;
            this.btnUpdateFY.Location = new System.Drawing.Point(9, 239);
            this.btnUpdateFY.Name = "btnUpdateFY";
            this.btnUpdateFY.Size = new System.Drawing.Size(200, 33);
            this.btnUpdateFY.TabIndex = 7;
            this.btnUpdateFY.Text = "Update FY";
            this.btnUpdateFY.UseVisualStyleBackColor = false;
            this.btnUpdateFY.Click += new System.EventHandler(this.btnUpdateFY_Click);
            // 
            // DatabaseManagerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(459, 350);
            this.Controls.Add(this.btnUpdateFY);
            this.Controls.Add(this.btnLocalDegrade);
            this.Controls.Add(this.btnDegrade);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCompany);
            this.Controls.Add(this.btnDeleteTrans);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.txtSql);
            this.KeyPreview = true;
            this.Name = "DatabaseManagerView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Database Manager";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSql;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnDeleteTrans;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDegrade;
        private System.Windows.Forms.Button btnLocalDegrade;
        private System.Windows.Forms.Button btnUpdateFY;
    }
}