namespace atACC.UI
{
    partial class atMDI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(atMDI));
            this.menuStripAcc = new System.Windows.Forms.MenuStrip();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblloadTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl = new System.Windows.Forms.ToolStripStatusLabel();
            this.notify = new System.Windows.Forms.NotifyIcon(this.components);
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripAcc
            // 
            this.menuStripAcc.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuBar;
            this.menuStripAcc.Location = new System.Drawing.Point(0, 0);
            this.menuStripAcc.Name = "menuStripAcc";
            this.menuStripAcc.Size = new System.Drawing.Size(861, 24);
            this.menuStripAcc.TabIndex = 1;
            this.menuStripAcc.Text = "menuStrip1";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblloadTime,
            this.lbl});
            this.statusStrip.Location = new System.Drawing.Point(0, 435);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(861, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip1";
            // 
            // lblloadTime
            // 
            this.lblloadTime.Name = "lblloadTime";
            this.lblloadTime.Size = new System.Drawing.Size(22, 17);
            this.lblloadTime.Text = "---";
            // 
            // lbl
            // 
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(0, 17);
            // 
            // notify
            // 
            this.notify.Text = "notifyIcon1";
            this.notify.Visible = true;
            // 
            // atMDI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(861, 457);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStripAcc);
            this.DoubleBuffered = true;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripAcc;
            this.Name = "atMDI";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.atMDI_FormClosing);
            this.Load += new System.EventHandler(this.atMDI_Load);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.atMDI_MouseDoubleClick);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripAcc;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.NotifyIcon notify;
        private System.Windows.Forms.ToolStripStatusLabel lblloadTime;
        private System.Windows.Forms.ToolStripStatusLabel lbl;
    }
}

