namespace atACCFramework.UserControls
{
    partial class atUpDown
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
            this.btnLock = new System.Windows.Forms.Button();
            this.atupdown1 = new atACCFramework.UserControls.atUpDownInherited();
            this.SuspendLayout();
            // 
            // btnLock
            // 
            this.btnLock.AutoSize = true;
            this.btnLock.BackColor = System.Drawing.Color.Transparent;
            this.btnLock.BackgroundImage = global::atACCFramework.UserControls.Properties.Resources.Lock;
            this.btnLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnLock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLock.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnLock.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLock.FlatAppearance.BorderSize = 0;
            this.btnLock.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnLock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLock.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLock.ForeColor = System.Drawing.Color.Transparent;
            this.btnLock.Location = new System.Drawing.Point(130, 0);
            this.btnLock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLock.Name = "btnLock";
            this.btnLock.Size = new System.Drawing.Size(20, 25);
            this.btnLock.TabIndex = 1;
            this.btnLock.TabStop = false;
            this.btnLock.UseVisualStyleBackColor = false;
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);
            // 
            // atupdown1
            // 
            this.atupdown1.AutoSize = true;
            this.atupdown1.BackColor = System.Drawing.Color.White;
            this.atupdown1.DataSource = null;
            this.atupdown1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.atupdown1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atupdown1.Location = new System.Drawing.Point(0, 0);
            this.atupdown1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.atupdown1.Name = "atupdown1";
            this.atupdown1.Size = new System.Drawing.Size(130, 25);
            this.atupdown1.TabIndex = 0;
            this.atupdown1.UpClick += new atACCFramework.UserControls.AtUpDownEventHandler(this.atupdown1_UpClick);
            this.atupdown1.DownClick += new atACCFramework.UserControls.AtUpDownEventHandler(this.atupdown1_DownClick);
            this.atupdown1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.atupdown1_KeyDown);
            // 
            // atUpDown
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.atupdown1);
            this.Controls.Add(this.btnLock);
            this.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "atUpDown";
            this.Size = new System.Drawing.Size(150, 25);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atUpDownInherited atupdown1;
        private System.Windows.Forms.Button btnLock;
    }
}
