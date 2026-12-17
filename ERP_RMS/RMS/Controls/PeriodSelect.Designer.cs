namespace RMS.Controls
{
    partial class PeriodSelect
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PeriodSelect));
            this.lblDaily = new System.Windows.Forms.Label();
            this.lblMonthly = new System.Windows.Forms.Label();
            this.lblYearly = new System.Windows.Forms.Label();
            this.lblFinPeriod = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblDaily
            // 
            resources.ApplyResources(this.lblDaily, "lblDaily");
            this.lblDaily.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.lblDaily.ForeColor = System.Drawing.Color.White;
            this.lblDaily.Name = "lblDaily";
            this.lblDaily.Click += new System.EventHandler(this.lblDaily_Click);
            // 
            // lblMonthly
            // 
            resources.ApplyResources(this.lblMonthly, "lblMonthly");
            this.lblMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.lblMonthly.ForeColor = System.Drawing.Color.White;
            this.lblMonthly.Name = "lblMonthly";
            this.lblMonthly.Click += new System.EventHandler(this.lblMonthly_Click);
            // 
            // lblYearly
            // 
            resources.ApplyResources(this.lblYearly, "lblYearly");
            this.lblYearly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.lblYearly.ForeColor = System.Drawing.Color.White;
            this.lblYearly.Name = "lblYearly";
            this.lblYearly.Click += new System.EventHandler(this.lblYearly_Click);
            // 
            // lblFinPeriod
            // 
            resources.ApplyResources(this.lblFinPeriod, "lblFinPeriod");
            this.lblFinPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.lblFinPeriod.ForeColor = System.Drawing.Color.White;
            this.lblFinPeriod.Name = "lblFinPeriod";
            this.lblFinPeriod.Click += new System.EventHandler(this.lblFinPeriod_Click);
            // 
            // PeriodSelect
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblFinPeriod);
            this.Controls.Add(this.lblYearly);
            this.Controls.Add(this.lblMonthly);
            this.Controls.Add(this.lblDaily);
            this.Name = "PeriodSelect";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblDaily;
        private System.Windows.Forms.Label lblMonthly;
        private System.Windows.Forms.Label lblYearly;
        private System.Windows.Forms.Label lblFinPeriod;
    }
}
