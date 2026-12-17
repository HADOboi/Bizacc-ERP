namespace atACC.ANI.Transactions
{
    partial class NewBatchView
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
            this.lblProduct = new System.Windows.Forms.Label();
            this.txtExpDate = new atACCFramework.UserControls.TextBoxExt();
            this.lblExpDate = new atACCFramework.UserControls.atLabel();
            this.txtManfDate = new atACCFramework.UserControls.TextBoxExt();
            this.lblManfDate = new atACCFramework.UserControls.atLabel();
            this.txtBatch = new atACCFramework.UserControls.TextBoxExt();
            this.lblBatch = new atACCFramework.UserControls.atLabel();
            this.CmbProduct = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblProduct.Location = new System.Drawing.Point(29, 16);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(44, 13);
            this.lblProduct.TabIndex = 32;
            this.lblProduct.Text = "Product";
            // 
            // txtExpDate
            // 
            this.txtExpDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExpDate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExpDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtExpDate.isNumeric = false;
            this.txtExpDate.Location = new System.Drawing.Point(79, 75);
            this.txtExpDate.Name = "txtExpDate";
            this.txtExpDate.Size = new System.Drawing.Size(316, 20);
            this.txtExpDate.TabIndex = 31;
            // 
            // lblExpDate
            // 
            this.lblExpDate.AutoSize = true;
            this.lblExpDate.Location = new System.Drawing.Point(22, 77);
            this.lblExpDate.Name = "lblExpDate";
            this.lblExpDate.RequiredField = false;
            this.lblExpDate.Size = new System.Drawing.Size(51, 13);
            this.lblExpDate.TabIndex = 35;
            this.lblExpDate.Text = "Exp.Date";
            // 
            // txtManfDate
            // 
            this.txtManfDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtManfDate.BackColor = System.Drawing.SystemColors.Window;
            this.txtManfDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtManfDate.isNumeric = false;
            this.txtManfDate.Location = new System.Drawing.Point(79, 55);
            this.txtManfDate.Name = "txtManfDate";
            this.txtManfDate.Size = new System.Drawing.Size(316, 20);
            this.txtManfDate.TabIndex = 30;
            // 
            // lblManfDate
            // 
            this.lblManfDate.AutoSize = true;
            this.lblManfDate.Location = new System.Drawing.Point(13, 57);
            this.lblManfDate.Name = "lblManfDate";
            this.lblManfDate.RequiredField = false;
            this.lblManfDate.Size = new System.Drawing.Size(60, 13);
            this.lblManfDate.TabIndex = 34;
            this.lblManfDate.Text = "Manf. Date";
            // 
            // txtBatch
            // 
            this.txtBatch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBatch.BackColor = System.Drawing.SystemColors.Window;
            this.txtBatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBatch.isNumeric = false;
            this.txtBatch.Location = new System.Drawing.Point(79, 35);
            this.txtBatch.Name = "txtBatch";
            this.txtBatch.Size = new System.Drawing.Size(316, 20);
            this.txtBatch.TabIndex = 29;
            // 
            // lblBatch
            // 
            this.lblBatch.AutoSize = true;
            this.lblBatch.Location = new System.Drawing.Point(38, 37);
            this.lblBatch.Name = "lblBatch";
            this.lblBatch.RequiredField = false;
            this.lblBatch.Size = new System.Drawing.Size(35, 13);
            this.lblBatch.TabIndex = 33;
            this.lblBatch.Text = "Batch";
            // 
            // CmbProduct
            // 
            this.CmbProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.CmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProduct.FormattingEnabled = true;
            this.CmbProduct.Location = new System.Drawing.Point(79, 13);
            this.CmbProduct.Name = "CmbProduct";
            this.CmbProduct.Size = new System.Drawing.Size(316, 21);
            this.CmbProduct.TabIndex = 28;
            // 
            // NewBatchView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(413, 166);
            this.Controls.Add(this.txtExpDate);
            this.Controls.Add(this.lblExpDate);
            this.Controls.Add(this.txtManfDate);
            this.Controls.Add(this.lblManfDate);
            this.Controls.Add(this.txtBatch);
            this.Controls.Add(this.lblBatch);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.CmbProduct);
            this.Name = "NewBatchView";
            this.NewRecord = true;
            this.Text = "NewBatchView";
            
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.NewBatchView_atValidate);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.NewBatchView_atInitialise);
            this.Controls.SetChildIndex(this.CmbProduct, 0);
            this.Controls.SetChildIndex(this.lblProduct, 0);
            this.Controls.SetChildIndex(this.lblBatch, 0);
            this.Controls.SetChildIndex(this.txtBatch, 0);
            this.Controls.SetChildIndex(this.lblManfDate, 0);
            this.Controls.SetChildIndex(this.txtManfDate, 0);
            this.Controls.SetChildIndex(this.lblExpDate, 0);
            this.Controls.SetChildIndex(this.txtExpDate, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtExpDate;
        private atACCFramework.UserControls.atLabel lblExpDate;
        private atACCFramework.UserControls.TextBoxExt txtManfDate;
        private atACCFramework.UserControls.atLabel lblManfDate;
        private atACCFramework.UserControls.TextBoxExt txtBatch;
        private atACCFramework.UserControls.atLabel lblBatch;
        private System.Windows.Forms.Label lblProduct;
        private atACCFramework.UserControls.ComboBoxExt CmbProduct;
    }
}