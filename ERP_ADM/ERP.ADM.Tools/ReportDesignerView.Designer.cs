namespace atACC.ADM.Tools
{
    partial class ReportDesignerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportDesignerView));
            this.lstReports = new System.Windows.Forms.ListBox();
            this.cmbModules = new atACCFramework.UserControls.ComboBoxExt();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.atPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstReports
            // 
            resources.ApplyResources(this.lstReports, "lstReports");
            this.lstReports.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lstReports.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstReports.ForeColor = System.Drawing.Color.Blue;
            this.lstReports.FormattingEnabled = true;
            this.lstReports.Name = "lstReports";
            this.lstReports.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstReports_MouseDoubleClick);
            // 
            // cmbModules
            // 
            resources.ApplyResources(this.cmbModules, "cmbModules");
            this.cmbModules.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbModules.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbModules.DropDownHeight = 300;
            this.cmbModules.FormattingEnabled = true;
            this.cmbModules.Name = "cmbModules";
            this.cmbModules.SelectedIndexChanged += new System.EventHandler(this.cmbModules_SelectedIndexChanged);
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.cmbModules);
            this.atPanel1.Controls.Add(this.lstReports);
            this.atPanel1.Name = "atPanel1";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // ReportDesignerView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atLabel6);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.atPanel1);
            this.Name = "ReportDesignerView";
            this.Load += new System.EventHandler(this.ReportDesignerView_Load);
            this.atPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstReports;
        private atACCFramework.UserControls.ComboBoxExt cmbModules;
        private atACCFramework.UserControls.atPanel atPanel1;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel atLabel6;
    }
}