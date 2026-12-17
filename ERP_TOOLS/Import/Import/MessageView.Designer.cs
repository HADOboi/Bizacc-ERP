namespace Import
{
    partial class MessageView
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
            this.btClose = new System.Windows.Forms.Button();
            this.textBox = new System.Windows.Forms.RichTextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.SuspendLayout();
            // 
            // btClose
            // 
            this.btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btClose.FlatAppearance.BorderSize = 0;
            this.btClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btClose.Font = new System.Drawing.Font("Verdana", 14.25F);
            this.btClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btClose.Location = new System.Drawing.Point(441, 1);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(30, 35);
            this.btClose.TabIndex = 11;
            this.btClose.Text = "x";
            this.btClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            this.btClose.MouseEnter += new System.EventHandler(this.btClose_MouseEnter);
            this.btClose.MouseLeave += new System.EventHandler(this.btClose_MouseLeave);
            // 
            // textBox
            // 
            this.textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox.Location = new System.Drawing.Point(12, 73);
            this.textBox.Name = "textBox";
            this.textBox.Size = new System.Drawing.Size(451, 192);
            this.textBox.TabIndex = 12;
            this.textBox.Text = "";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblMessage.Location = new System.Drawing.Point(13, 44);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(78, 18);
            this.lblMessage.TabIndex = 14;
            this.lblMessage.Text = "Source File :";
            // 
            // atLabel5
            // 
            this.atLabel5.AutoSize = true;
            this.atLabel5.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel5.Location = new System.Drawing.Point(11, 9);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            this.atLabel5.Size = new System.Drawing.Size(80, 28);
            this.atLabel5.TabIndex = 15;
            this.atLabel5.Text = "Import";
            // 
            // MessageView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(474, 277);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.btClose);
            this.Name = "MessageView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MessageView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btClose;
        private System.Windows.Forms.RichTextBox textBox;
        private System.Windows.Forms.Label lblMessage;
        private atACCFramework.UserControls.atLabel atLabel5;
    }
}