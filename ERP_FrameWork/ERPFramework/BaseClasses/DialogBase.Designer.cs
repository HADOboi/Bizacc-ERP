namespace atACCFramework.BaseClasses
{
    partial class DialogBase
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DialogBase));
			this.panel1 = new System.Windows.Forms.Panel();
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsOK = new System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.tsCancel = new System.Windows.Forms.ToolStripButton();
			this.tsSep6 = new System.Windows.Forms.ToolStripSeparator();
			this.tsMenu = new System.Windows.Forms.ToolStripDropDownButton();
			this.designFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tsSep7 = new System.Windows.Forms.ToolStripSeparator();
			this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
			this.panel1.SuspendLayout();
			this.toolStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.toolStrip1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new System.Drawing.Point(0, 268);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(171, 58);
			this.panel1.TabIndex = 0;
			// 
			// toolStrip1
			// 
			this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsOK,
            this.toolStripSeparator1,
            this.tsCancel,
            this.tsSep6,
            this.tsMenu,
            this.tsSep7});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(171, 54);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsOK
			// 
			this.tsOK.Image = ((System.Drawing.Image)(resources.GetObject("tsOK.Image")));
			this.tsOK.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.tsOK.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsOK.Name = "tsOK";
			this.tsOK.Size = new System.Drawing.Size(36, 51);
			this.tsOK.Text = "&OK";
			this.tsOK.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.tsOK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tsOK.Click += new System.EventHandler(this.tsOK_Click);
			// 
			// toolStripSeparator1
			// 
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(6, 54);
			// 
			// tsCancel
			// 
			this.tsCancel.Image = ((System.Drawing.Image)(resources.GetObject("tsCancel.Image")));
			this.tsCancel.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.tsCancel.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsCancel.Name = "tsCancel";
			this.tsCancel.Size = new System.Drawing.Size(47, 51);
			this.tsCancel.Text = "Cancel";
			this.tsCancel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.tsCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			this.tsCancel.Click += new System.EventHandler(this.tsCancel_Click);
			// 
			// tsSep6
			// 
			this.tsSep6.Name = "tsSep6";
			this.tsSep6.Size = new System.Drawing.Size(6, 54);
			// 
			// tsMenu
			// 
			this.tsMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.designFormToolStripMenuItem});
			this.tsMenu.Image = ((System.Drawing.Image)(resources.GetObject("tsMenu.Image")));
			this.tsMenu.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsMenu.Name = "tsMenu";
			this.tsMenu.Size = new System.Drawing.Size(51, 51);
			this.tsMenu.Text = "Menu";
			this.tsMenu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
			// 
			// designFormToolStripMenuItem
			// 
			this.designFormToolStripMenuItem.Name = "designFormToolStripMenuItem";
			this.designFormToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
			this.designFormToolStripMenuItem.Text = "Design Form";
			// 
			// tsSep7
			// 
			this.tsSep7.Name = "tsSep7";
			this.tsSep7.Size = new System.Drawing.Size(6, 54);
			// 
			// errProvider
			// 
			this.errProvider.ContainerControl = this;
			// 
			// DialogBase
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(171, 326);
			this.Controls.Add(this.panel1);
			this.Name = "DialogBase";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "DialogBase";
			this.Load += new System.EventHandler(this.DialogBase_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsOK;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsCancel;
        private System.Windows.Forms.ToolStripSeparator tsSep6;
        private System.Windows.Forms.ToolStripDropDownButton tsMenu;
        private System.Windows.Forms.ToolStripMenuItem designFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator tsSep7;
    }
}