namespace RMS.Forms
{
    partial class ProductNotFoundInfo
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
            this.lblProductNotFound = new atACCFramework.UserControls.atLabel();
            this.lblPressESC = new atACCFramework.UserControls.atLabel();
            this.btnESC = new atACCFramework.UserControls.atButton();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Size = new System.Drawing.Size(400, 41);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.Location = new System.Drawing.Point(368, 2);
            // 
            // btnMaximize
            // 
            this.btnMaximize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMaximize.Location = new System.Drawing.Point(334, 2);
            // 
            // btnMinimize
            // 
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.Location = new System.Drawing.Point(300, 2);
            // 
            // lblProductNotFound
            // 
            this.lblProductNotFound.AutoSize = true;
            this.lblProductNotFound.Font = new System.Drawing.Font("Open Sans", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductNotFound.ForeColor = System.Drawing.Color.Crimson;
            this.lblProductNotFound.Location = new System.Drawing.Point(69, 44);
            this.lblProductNotFound.Name = "lblProductNotFound";
            this.lblProductNotFound.RequiredField = false;
            this.lblProductNotFound.Size = new System.Drawing.Size(246, 33);
            this.lblProductNotFound.TabIndex = 0;
            this.lblProductNotFound.Text = "Product not found !";
            // 
            // lblPressESC
            // 
            this.lblPressESC.AutoSize = true;
            this.lblPressESC.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPressESC.Location = new System.Drawing.Point(120, 80);
            this.lblPressESC.Name = "lblPressESC";
            this.lblPressESC.RequiredField = false;
            this.lblPressESC.Size = new System.Drawing.Size(162, 20);
            this.lblPressESC.TabIndex = 1;
            this.lblPressESC.Text = "Press key \"ESC\" to exit\r\n";
            // 
            // btnESC
            // 
            this.btnESC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnESC.FlatAppearance.BorderSize = 0;
            this.btnESC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnESC.Font = new System.Drawing.Font("Open Sans SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnESC.ForeColor = System.Drawing.Color.White;
            this.btnESC.Location = new System.Drawing.Point(144, 122);
            this.btnESC.Name = "btnESC";
            this.btnESC.Size = new System.Drawing.Size(109, 40);
            this.btnESC.TabIndex = 0;
            this.btnESC.TabStop = false;
            this.btnESC.Text = "ESC";
            this.btnESC.UseVisualStyleBackColor = false;
            this.btnESC.Click += new System.EventHandler(this.btnESC_Click);
            // 
            // ProductNotFoundInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 185);
            this.Controls.Add(this.btnESC);
            this.Controls.Add(this.lblPressESC);
            this.Controls.Add(this.lblProductNotFound);
            this.Name = "ProductNotFoundInfo";
            this.Text = "ProductNotFoundInfo";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ProductNotFoundInfo_KeyDown);
            this.Controls.SetChildIndex(this.lblProductNotFound, 0);
            this.Controls.SetChildIndex(this.lblPressESC, 0);
            this.Controls.SetChildIndex(this.btnESC, 0);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblProductNotFound;
        private atACCFramework.UserControls.atLabel lblPressESC;
        private atACCFramework.UserControls.atButton btnESC;
    }
}