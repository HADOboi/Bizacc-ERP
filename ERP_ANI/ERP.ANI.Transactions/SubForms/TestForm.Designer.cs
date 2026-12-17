namespace atACC.ANI.Transactions
{
    partial class TestForm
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
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBoxExt1 = new atACCFramework.UserControls.TextBoxExt();
            this.textBoxExt2 = new atACCFramework.UserControls.TextBoxExt();
            this.textBoxExt3 = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(127, 76);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(65, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "OK";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(198, 76);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(65, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "Cancel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBoxExt1
            // 
            this.textBoxExt1.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxExt1.isNumeric = false;
            this.textBoxExt1.Location = new System.Drawing.Point(60, 12);
            this.textBoxExt1.Name = "textBoxExt1";
            this.textBoxExt1.Size = new System.Drawing.Size(203, 20);
            this.textBoxExt1.TabIndex = 0;
            // 
            // textBoxExt2
            // 
            this.textBoxExt2.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxExt2.isNumeric = false;
            this.textBoxExt2.Location = new System.Drawing.Point(60, 31);
            this.textBoxExt2.Name = "textBoxExt2";
            this.textBoxExt2.Size = new System.Drawing.Size(203, 20);
            this.textBoxExt2.TabIndex = 1;
            // 
            // textBoxExt3
            // 
            this.textBoxExt3.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxExt3.isNumeric = false;
            this.textBoxExt3.Location = new System.Drawing.Point(60, 50);
            this.textBoxExt3.Name = "textBoxExt3";
            this.textBoxExt3.Size = new System.Drawing.Size(203, 20);
            this.textBoxExt3.TabIndex = 2;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Location = new System.Drawing.Point(6, 15);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(48, 13);
            this.atLabel1.TabIndex = 5;
            this.atLabel1.Text = "atLabel1";
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Location = new System.Drawing.Point(6, 34);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(48, 13);
            this.atLabel2.TabIndex = 6;
            this.atLabel2.Text = "atLabel2";
            // 
            // atLabel3
            // 
            this.atLabel3.AutoSize = true;
            this.atLabel3.Location = new System.Drawing.Point(6, 53);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(48, 13);
            this.atLabel3.TabIndex = 7;
            this.atLabel3.Text = "atLabel3";
            // 
            // TestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(272, 104);
            this.Controls.Add(this.atLabel3);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.textBoxExt3);
            this.Controls.Add(this.textBoxExt2);
            this.Controls.Add(this.textBoxExt1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "TestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TestForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.TextBoxExt textBoxExt1;
        private atACCFramework.UserControls.TextBoxExt textBoxExt2;
        private atACCFramework.UserControls.TextBoxExt textBoxExt3;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel3;
    }
}