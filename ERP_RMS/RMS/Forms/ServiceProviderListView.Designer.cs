
namespace RMS.Forms
{
    partial class ServiceProviderListView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServiceProviderListView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.flowlayoutwaiters = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.touchableFlowLayoutPanel1 = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.flowpages = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlheader.SuspendLayout();
            this.flowlayoutwaiters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Name = "pnlheader";
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.Name = "lbluser";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // flowlayoutwaiters
            // 
            resources.ApplyResources(this.flowlayoutwaiters, "flowlayoutwaiters");
            this.flowlayoutwaiters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowlayoutwaiters.Controls.Add(this.touchableFlowLayoutPanel1);
            this.flowlayoutwaiters.Name = "flowlayoutwaiters";
            // 
            // touchableFlowLayoutPanel1
            // 
            resources.ApplyResources(this.touchableFlowLayoutPanel1, "touchableFlowLayoutPanel1");
            this.touchableFlowLayoutPanel1.Name = "touchableFlowLayoutPanel1";
            // 
            // flowpages
            // 
            resources.ApplyResources(this.flowpages, "flowpages");
            this.flowpages.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowpages.Name = "flowpages";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // ServiceProviderListView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.flowlayoutwaiters);
            this.Controls.Add(this.flowpages);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ServiceProviderListView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            this.flowlayoutwaiters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private Controls.TouchableFlowLayoutPanel flowlayoutwaiters;
        private Controls.TouchableFlowLayoutPanel touchableFlowLayoutPanel1;
        private Controls.TouchableFlowLayoutPanel flowpages;
    }
}