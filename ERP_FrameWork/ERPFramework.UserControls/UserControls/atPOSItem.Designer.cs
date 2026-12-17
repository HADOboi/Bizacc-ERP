namespace atACCFramework.UserControls
{
    partial class atPOSItem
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(atPOSItem));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pnlDelete = new atACCFramework.UserControls.atPanel();
            this.lblTotal = new atACCFramework.UserControls.atNumericLabel();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblUnitCap = new System.Windows.Forms.Label();
            this.lblQty = new atACCFramework.UserControls.atNumericLabel();
            this.lblQtyCap = new System.Windows.Forms.Label();
            this.lblRate = new atACCFramework.UserControls.atNumericLabel();
            this.lblRateCap = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.pnlDelete);
            this.pnlMain.Controls.Add(this.lblTotal);
            this.pnlMain.Controls.Add(this.lblUnit);
            this.pnlMain.Controls.Add(this.lblUnitCap);
            this.pnlMain.Controls.Add(this.lblQty);
            this.pnlMain.Controls.Add(this.lblQtyCap);
            this.pnlMain.Controls.Add(this.lblRate);
            this.pnlMain.Controls.Add(this.lblRateCap);
            this.pnlMain.Controls.Add(this.lblProductName);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(308, 41);
            this.pnlMain.TabIndex = 0;
            this.pnlMain.Click += new System.EventHandler(this.pnlMain_Click);
            // 
            // pnlDelete
            // 
            this.pnlDelete.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlDelete.BackgroundImage")));
            this.pnlDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlDelete.Location = new System.Drawing.Point(272, 7);
            this.pnlDelete.Name = "pnlDelete";
            this.pnlDelete.Size = new System.Drawing.Size(25, 29);
            this.pnlDelete.TabIndex = 9;
            this.pnlDelete.Click += new System.EventHandler(this.pnlDelete_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Open Sans SemiBold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Format = "N2";
            this.lblTotal.Location = new System.Drawing.Point(222, 4);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.RequiredField = false;
            this.lblTotal.Size = new System.Drawing.Size(32, 17);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "5.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotal.Value = new decimal(new int[] {
            500,
            0,
            0,
            131072});
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnit.Location = new System.Drawing.Point(241, 20);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(24, 17);
            this.lblUnit.TabIndex = 7;
            this.lblUnit.Text = "KG";
            // 
            // lblUnitCap
            // 
            this.lblUnitCap.AutoSize = true;
            this.lblUnitCap.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnitCap.Location = new System.Drawing.Point(210, 20);
            this.lblUnitCap.Name = "lblUnitCap";
            this.lblUnitCap.Size = new System.Drawing.Size(34, 17);
            this.lblUnitCap.TabIndex = 6;
            this.lblUnitCap.Text = "Unit:";
            this.lblUnitCap.Click += new System.EventHandler(this.lblUnitCap_Click);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQty.Format = "N2";
            this.lblQty.Location = new System.Drawing.Point(175, 20);
            this.lblQty.Name = "lblQty";
            this.lblQty.RequiredField = false;
            this.lblQty.Size = new System.Drawing.Size(32, 17);
            this.lblQty.TabIndex = 5;
            this.lblQty.Text = "5.00";
            this.lblQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblQty.Value = new decimal(new int[] {
            500,
            0,
            0,
            131072});
            this.lblQty.Click += new System.EventHandler(this.lblQty_Click);
            // 
            // lblQtyCap
            // 
            this.lblQtyCap.AutoSize = true;
            this.lblQtyCap.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyCap.Location = new System.Drawing.Point(116, 20);
            this.lblQtyCap.Name = "lblQtyCap";
            this.lblQtyCap.Size = new System.Drawing.Size(58, 17);
            this.lblQtyCap.TabIndex = 4;
            this.lblQtyCap.Text = "Quantity:";
            this.lblQtyCap.Click += new System.EventHandler(this.lblQtyCap_Click);
            // 
            // lblRate
            // 
            this.lblRate.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRate.Format = "N2";
            this.lblRate.Location = new System.Drawing.Point(46, 20);
            this.lblRate.Name = "lblRate";
            this.lblRate.RequiredField = false;
            this.lblRate.Size = new System.Drawing.Size(65, 14);
            this.lblRate.TabIndex = 3;
            this.lblRate.Text = "5.00";
            this.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRate.Value = new decimal(new int[] {
            500,
            0,
            0,
            131072});
            this.lblRate.Click += new System.EventHandler(this.lblRate_Click);
            // 
            // lblRateCap
            // 
            this.lblRateCap.AutoSize = true;
            this.lblRateCap.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRateCap.Location = new System.Drawing.Point(11, 20);
            this.lblRateCap.Name = "lblRateCap";
            this.lblRateCap.Size = new System.Drawing.Size(36, 17);
            this.lblRateCap.TabIndex = 1;
            this.lblRateCap.Text = "Rate:";
            this.lblRateCap.Click += new System.EventHandler(this.lblRateCap_Click);
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(7, 4);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(106, 18);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Sample Product";
            this.lblProductName.Click += new System.EventHandler(this.lblProductName_Click);
            // 
            // atPOSItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "atPOSItem";
            this.Size = new System.Drawing.Size(308, 41);
            this.Enter += new System.EventHandler(this.atPOSItem_Enter);
            this.Leave += new System.EventHandler(this.atPOSItem_Leave);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atPanel pnlMain;
        private atNumericLabel lblTotal;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblUnitCap;
        private atNumericLabel lblQty;
        private System.Windows.Forms.Label lblQtyCap;
        private atNumericLabel lblRate;
        private System.Windows.Forms.Label lblRateCap;
        private System.Windows.Forms.Label lblProductName;
        private atPanel pnlDelete;
    }
}
