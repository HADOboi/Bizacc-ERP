namespace atACC.ANI.Transactions.SubForms
{
    partial class ZATCAResultView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.dgWarn = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgError = new System.Windows.Forms.DataGridView();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.btnResubmit = new atACCFramework.UserControls.atButton();
            this.pnlHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgError)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.pnlHeader2.Size = new System.Drawing.Size(441, 32);
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(20, 2);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(200, 26);
            this.lblHeading.TabIndex = 7;
            this.lblHeading.Text = "ZATCA Submit Result";
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(22, 57);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(82, 22);
            this.atLabel1.TabIndex = 8;
            this.atLabel1.Text = "Warnings";
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.btnSeperator2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperator2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperator2.Location = new System.Drawing.Point(27, 82);
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.Size = new System.Drawing.Size(174, 1);
            this.btnSeperator2.TabIndex = 9;
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // dgWarn
            // 
            this.dgWarn.AllowUserToAddRows = false;
            this.dgWarn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgWarn.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgWarn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgWarn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgWarn.ColumnHeadersVisible = false;
            this.dgWarn.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgWarn.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgWarn.Location = new System.Drawing.Point(26, 89);
            this.dgWarn.Name = "dgWarn";
            this.dgWarn.RowHeadersVisible = false;
            this.dgWarn.Size = new System.Drawing.Size(677, 185);
            this.dgWarn.TabIndex = 10;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Column1";
            this.Column1.Name = "Column1";
            // 
            // dgError
            // 
            this.dgError.AllowUserToAddRows = false;
            this.dgError.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgError.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgError.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgError.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgError.ColumnHeadersVisible = false;
            this.dgError.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column2});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgError.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgError.Location = new System.Drawing.Point(26, 324);
            this.dgError.Name = "dgError";
            this.dgError.RowHeadersVisible = false;
            this.dgError.Size = new System.Drawing.Size(677, 185);
            this.dgError.TabIndex = 13;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Column2";
            this.Column2.Name = "Column2";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(27, 317);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(174, 1);
            this.button1.TabIndex = 12;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(22, 292);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(58, 22);
            this.atLabel2.TabIndex = 11;
            this.atLabel2.Text = "Errors";
            // 
            // btnResubmit
            // 
            this.btnResubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnResubmit.FlatAppearance.BorderSize = 0;
            this.btnResubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnResubmit.ForeColor = System.Drawing.Color.White;
            this.btnResubmit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnResubmit.Location = new System.Drawing.Point(587, 54);
            this.btnResubmit.Name = "btnResubmit";
            this.btnResubmit.Size = new System.Drawing.Size(116, 25);
            this.btnResubmit.TabIndex = 91;
            this.btnResubmit.TabStop = false;
            this.btnResubmit.Text = "Submit Only";
            this.btnResubmit.UseVisualStyleBackColor = false;
            this.btnResubmit.Click += new System.EventHandler(this.btnResubmit_Click);
            // 
            // ZATCAResultView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(715, 521);
            this.Controls.Add(this.btnResubmit);
            this.Controls.Add(this.dgError);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.dgWarn);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.atLabel1);
            this.Name = "ZATCAResultView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ZATCAResultViewForm";
            this.Load += new System.EventHandler(this.ZATCAResultViewForm_Load);
            this.Controls.SetChildIndex(this.atLabel1, 0);
            this.Controls.SetChildIndex(this.btnSeperator2, 0);
            this.Controls.SetChildIndex(this.dgWarn, 0);
            this.Controls.SetChildIndex(this.atLabel2, 0);
            this.Controls.SetChildIndex(this.button1, 0);
            this.Controls.SetChildIndex(this.dgError, 0);
            this.Controls.SetChildIndex(this.btnResubmit, 0);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgError)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.DataGridView dgWarn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridView dgError;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atButton btnResubmit;
    }
}