namespace atACC.UI
{
    partial class UpdateProductRatesView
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
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.lblCount = new atACCFramework.UserControls.atLabel();
            this.lblDate = new atACCFramework.UserControls.atLabel();
            this.pbMain = new System.Windows.Forms.ProgressBar();
            this.btnInvenory = new atACCFramework.UserControls.atButton();
            this.btnBarcode = new atACCFramework.UserControls.atButton();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.btnNew = new atACCFramework.UserControls.atButton();
            this.lblMsg = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Editable = false;
            this.lblStatus.Edited = false;
            this.lblStatus.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblStatus.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatus.Location = new System.Drawing.Point(14, 93);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            this.lblStatus.Size = new System.Drawing.Size(46, 18);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCount
            // 
            this.lblCount.Editable = false;
            this.lblCount.Edited = false;
            this.lblCount.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCount.Location = new System.Drawing.Point(265, 93);
            this.lblCount.Name = "lblCount";
            this.lblCount.RequiredField = false;
            this.lblCount.Size = new System.Drawing.Size(96, 18);
            this.lblCount.TabIndex = 6;
            this.lblCount.Text = "0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Editable = false;
            this.lblDate.Edited = false;
            this.lblDate.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblDate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDate.Location = new System.Drawing.Point(12, 49);
            this.lblDate.Name = "lblDate";
            this.lblDate.RequiredField = false;
            this.lblDate.Size = new System.Drawing.Size(42, 18);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Date :";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pbMain
            // 
            this.pbMain.Location = new System.Drawing.Point(12, 67);
            this.pbMain.Name = "pbMain";
            this.pbMain.Size = new System.Drawing.Size(346, 23);
            this.pbMain.TabIndex = 8;
            // 
            // btnInvenory
            // 
            this.btnInvenory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInvenory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnInvenory.FlatAppearance.BorderSize = 0;
            this.btnInvenory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInvenory.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnInvenory.ForeColor = System.Drawing.Color.White;
            this.btnInvenory.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnInvenory.Location = new System.Drawing.Point(12, 162);
            this.btnInvenory.Name = "btnInvenory";
            this.btnInvenory.Size = new System.Drawing.Size(127, 27);
            this.btnInvenory.TabIndex = 144;
            this.btnInvenory.Text = "Update Inventory";
            this.btnInvenory.UseVisualStyleBackColor = false;
            this.btnInvenory.Click += new System.EventHandler(this.btnInvenory_Click);
            // 
            // btnBarcode
            // 
            this.btnBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBarcode.FlatAppearance.BorderSize = 0;
            this.btnBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarcode.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnBarcode.ForeColor = System.Drawing.Color.White;
            this.btnBarcode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnBarcode.Location = new System.Drawing.Point(145, 162);
            this.btnBarcode.Name = "btnBarcode";
            this.btnBarcode.Size = new System.Drawing.Size(150, 27);
            this.btnBarcode.TabIndex = 142;
            this.btnBarcode.Text = "Update Productrates";
            this.btnBarcode.UseVisualStyleBackColor = false;
            this.btnBarcode.Click += new System.EventHandler(this.btnBarcode_Click);
            // 
            // lblHead
            // 
            this.lblHead.AutoSize = true;
            this.lblHead.Editable = false;
            this.lblHead.Edited = false;
            this.lblHead.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHead.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHead.Location = new System.Drawing.Point(12, 9);
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            this.lblHead.Size = new System.Drawing.Size(128, 26);
            this.lblHead.TabIndex = 143;
            this.lblHead.Text = "DB Corrector";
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
            this.btnClose.Location = new System.Drawing.Point(339, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 145;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblPercentage
            // 
            this.lblPercentage.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentage.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPercentage.Location = new System.Drawing.Point(203, 49);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(158, 17);
            this.lblPercentage.TabIndex = 146;
            this.lblPercentage.Text = "0%";
            this.lblPercentage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnNew.Location = new System.Drawing.Point(301, 162);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(60, 27);
            this.btnNew.TabIndex = 147;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Visible = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.Location = new System.Drawing.Point(14, 119);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(41, 16);
            this.lblMsg.TabIndex = 155;
            this.lblMsg.Text = "label1";
            // 
            // UpdateProductRatesView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 201);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.lblPercentage);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnInvenory);
            this.Controls.Add(this.btnBarcode);
            this.Controls.Add(this.lblHead);
            this.Controls.Add(this.pbMain);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblStatus);
            this.Name = "UpdateProductRatesView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Product Rates";
            this.Load += new System.EventHandler(this.UpdateProductRatesView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atLabel lblCount;
        private atACCFramework.UserControls.atLabel lblDate;
        private System.Windows.Forms.ProgressBar pbMain;
        private atACCFramework.UserControls.atButton btnInvenory;
        private atACCFramework.UserControls.atButton btnBarcode;
        private atACCFramework.UserControls.atLabel lblHead;
        private System.Windows.Forms.Button btnClose;
        public System.Windows.Forms.Label lblPercentage;
        private atACCFramework.UserControls.atButton btnNew;
        private System.Windows.Forms.Label lblMsg;
    }
}