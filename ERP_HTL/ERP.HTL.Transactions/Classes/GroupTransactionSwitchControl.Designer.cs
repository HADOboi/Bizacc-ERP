namespace atACC.HTL.Transactions.Classes
{
    partial class GroupTransactionSwitchControl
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
            this.lnkAttach = new System.Windows.Forms.LinkLabel();
            this.lnkShowGroup = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // lnkAttach
            // 
            this.lnkAttach.AutoSize = true;
            this.lnkAttach.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkAttach.Location = new System.Drawing.Point(5, 6);
            this.lnkAttach.Name = "lnkAttach";
            this.lnkAttach.Size = new System.Drawing.Size(158, 18);
            this.lnkAttach.TabIndex = 0;
            this.lnkAttach.TabStop = true;
            this.lnkAttach.Text = "Attach to Group Check In";
            this.lnkAttach.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkAttach_LinkClicked);
            // 
            // lnkShowGroup
            // 
            this.lnkShowGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkShowGroup.AutoSize = true;
            this.lnkShowGroup.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkShowGroup.Location = new System.Drawing.Point(306, 6);
            this.lnkShowGroup.Name = "lnkShowGroup";
            this.lnkShowGroup.Size = new System.Drawing.Size(82, 18);
            this.lnkShowGroup.TabIndex = 1;
            this.lnkShowGroup.TabStop = true;
            this.lnkShowGroup.Text = "Show Group";
            this.lnkShowGroup.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkShowGroup_LinkClicked);
            // 
            // GroupTransactionSwitchControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lnkShowGroup);
            this.Controls.Add(this.lnkAttach);
            this.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "GroupTransactionSwitchControl";
            this.Size = new System.Drawing.Size(398, 31);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel lnkAttach;
        private System.Windows.Forms.LinkLabel lnkShowGroup;
    }
}
