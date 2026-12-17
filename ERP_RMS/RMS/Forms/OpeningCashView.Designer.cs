
namespace RMS
{
    partial class OpeningCashView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OpeningCashView));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblhead = new RMS.Controls.SkyLabel();
            this.numKeyBoardPOS1 = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.lblamount = new System.Windows.Forms.Label();
            this.txtopening = new atACCFramework.UserControls.TextBoxExt();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.panel1.Controls.Add(this.btnOK);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Name = "panel1";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblhead
            // 
            resources.ApplyResources(this.lblhead, "lblhead");
            this.lblhead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblhead.ForeColor = System.Drawing.Color.White;
            this.lblhead.Name = "lblhead";
            // 
            // numKeyBoardPOS1
            // 
            resources.ApplyResources(this.numKeyBoardPOS1, "numKeyBoardPOS1");
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            // 
            // lblamount
            // 
            resources.ApplyResources(this.lblamount, "lblamount");
            this.lblamount.ForeColor = System.Drawing.Color.Black;
            this.lblamount.Name = "lblamount";
            // 
            // txtopening
            // 
            resources.ApplyResources(this.txtopening, "txtopening");
            this.txtopening.BackColor = System.Drawing.SystemColors.Window;
            this.txtopening.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtopening.Format = null;
            this.txtopening.isAllowNegative = false;
            this.txtopening.isAllowSpecialChar = false;
            this.txtopening.isNumbersOnly = false;
            this.txtopening.isNumeric = true;
            this.txtopening.isTouchable = false;
            this.txtopening.Name = "txtopening";
            this.txtopening.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // OpeningCashView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblamount);
            this.Controls.Add(this.txtopening);
            this.Controls.Add(this.numKeyBoardPOS1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblhead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OpeningCashView";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Controls.SkyLabel lblhead;
        private atACCFramework.UserControls.NumKeyBoardPOS numKeyBoardPOS1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblamount;
        private atACCFramework.UserControls.TextBoxExt txtopening;
    }
}