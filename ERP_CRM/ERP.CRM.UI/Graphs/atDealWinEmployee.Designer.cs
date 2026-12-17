namespace atACC.CRM.UI.Graphs
{
    partial class atDealWinEmployee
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(atDealWinEmployee));
            this.lblEmployeeName = new atACCFramework.UserControls.atLabel();
            this.lblNoOfDeal = new atACCFramework.UserControls.atLabel();
            this.picEmployeeImage = new atACC.CRM.UI.User_Controls.atRoundedPictureBox();
            this.SuspendLayout();
            // 
            // lblEmployeeName
            // 
            this.lblEmployeeName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeName.Location = new System.Drawing.Point(50, 12);
            this.lblEmployeeName.Name = "lblEmployeeName";
            this.lblEmployeeName.RequiredField = false;
            this.lblEmployeeName.Size = new System.Drawing.Size(204, 21);
            this.lblEmployeeName.TabIndex = 177;
            this.lblEmployeeName.Text = "Name";
            // 
            // lblNoOfDeal
            // 
            this.lblNoOfDeal.AutoSize = true;
            this.lblNoOfDeal.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfDeal.Location = new System.Drawing.Point(264, 12);
            this.lblNoOfDeal.Name = "lblNoOfDeal";
            this.lblNoOfDeal.RequiredField = false;
            this.lblNoOfDeal.Size = new System.Drawing.Size(19, 22);
            this.lblNoOfDeal.TabIndex = 178;
            this.lblNoOfDeal.Text = "0";
            // 
            // picEmployeeImage
            // 
            this.picEmployeeImage.BackColor = System.Drawing.Color.White;
            this.picEmployeeImage.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picEmployeeImage.BackgroundImage")));
            this.picEmployeeImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picEmployeeImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picEmployeeImage.FlatAppearance.BorderSize = 0;
            this.picEmployeeImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.picEmployeeImage.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.picEmployeeImage.Location = new System.Drawing.Point(4, 2);
            this.picEmployeeImage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.picEmployeeImage.Name = "picEmployeeImage";
            this.picEmployeeImage.Size = new System.Drawing.Size(39, 39);
            this.picEmployeeImage.TabIndex = 176;
            this.picEmployeeImage.UseVisualStyleBackColor = false;
            // 
            // atDealWinEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.Controls.Add(this.lblNoOfDeal);
            this.Controls.Add(this.lblEmployeeName);
            this.Controls.Add(this.picEmployeeImage);
            this.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.Name = "atDealWinEmployee";
            this.Size = new System.Drawing.Size(293, 43);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private User_Controls.atRoundedPictureBox picEmployeeImage;
        private atACCFramework.UserControls.atLabel lblEmployeeName;
        private atACCFramework.UserControls.atLabel lblNoOfDeal;
    }
}
