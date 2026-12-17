namespace atACC.ANI.Transactions
{
    partial class ProductNotFoundView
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
            this.btnClose = new System.Windows.Forms.Button();
            this.lblMsg = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(389, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 16;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.Editable = false;
            this.lblMsg.Edited = false;
            this.lblMsg.Font = new System.Drawing.Font("Open Sans", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.Color.Red;
            this.lblMsg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblMsg.Location = new System.Drawing.Point(48, 102);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.RequiredField = false;
            this.lblMsg.Size = new System.Drawing.Size(321, 43);
            this.lblMsg.TabIndex = 17;
            this.lblMsg.Text = "Product Not Found";
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(133, 165);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(132, 22);
            this.atLabel1.TabIndex = 18;
            this.atLabel1.Text = "Press Esc to Exit";
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.btnSeperator2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperator2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperator2.Location = new System.Drawing.Point(3, 39);
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.Size = new System.Drawing.Size(176, 1);
            this.btnSeperator2.TabIndex = 20;
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(12, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(88, 26);
            this.lblHeading.TabIndex = 19;
            this.lblHeading.Text = "Warning";
            // 
            // timer
            // 
            this.timer.Enabled = true;
            this.timer.Interval = 750;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(109, 187);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(175, 22);
            this.atLabel2.TabIndex = 21;
            this.atLabel2.Text = "Press Space to Create";
            // 
            // ProductNotFoundView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 249);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.btnClose);
            this.KeyPreview = true;
            this.Name = "ProductNotFoundView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProductNotFoundView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ProductNotFoundView_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblMsg;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Timer timer;
        private atACCFramework.UserControls.atLabel atLabel2;
    }
}