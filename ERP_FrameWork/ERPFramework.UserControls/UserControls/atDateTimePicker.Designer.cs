namespace atACCFramework.UserControls
{
    partial class atDateTimePicker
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
            this.btndatepick = new atACCFramework.UserControls.atButton();
            this.txtnepalidate = new atACCFramework.UserControls.TextBoxExt();
            this.dtpicker = new atACCFramework.UserControls.atDateTimePicker1();
            this.SuspendLayout();
            // 
            // btndatepick
            // 
            this.btndatepick.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btndatepick.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btndatepick.FlatAppearance.BorderSize = 0;
            this.btndatepick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndatepick.Font = new System.Drawing.Font("Open Sans", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndatepick.ForeColor = System.Drawing.Color.White;
            this.btndatepick.Location = new System.Drawing.Point(143, 2);
            this.btndatepick.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btndatepick.Name = "btndatepick";
            this.btndatepick.Size = new System.Drawing.Size(23, 23);
            this.btndatepick.TabIndex = 15;
            this.btndatepick.TabStop = false;
            this.btndatepick.Text = "▼";
            this.btndatepick.UseVisualStyleBackColor = false;
            this.btndatepick.Click += new System.EventHandler(this.btndatepick_Click);
            // 
            // txtnepalidate
            // 
            this.txtnepalidate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtnepalidate.BackColor = System.Drawing.SystemColors.Window;
            this.txtnepalidate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtnepalidate.Format = null;
            this.txtnepalidate.isAllowNegative = false;
            this.txtnepalidate.isAllowSpecialChar = false;
            this.txtnepalidate.isNumeric = false;
            this.txtnepalidate.isTouchable = false;
            this.txtnepalidate.Location = new System.Drawing.Point(-1, 7);
            this.txtnepalidate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtnepalidate.Name = "txtnepalidate";
            this.txtnepalidate.Size = new System.Drawing.Size(142, 18);
            this.txtnepalidate.TabIndex = 14;
            this.txtnepalidate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtnepalidate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtnepalidate_KeyDown);
            this.txtnepalidate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnepalidate_KeyPress);
            this.txtnepalidate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtnepalidate_KeyUp);
            this.txtnepalidate.Leave += new System.EventHandler(this.txtnepalidate_Leave);
            this.txtnepalidate.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtnepalidate_MouseDown);
            this.txtnepalidate.MouseEnter += new System.EventHandler(this.txtnepalidate_MouseEnter);
            this.txtnepalidate.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtnepalidate_MouseMove);
            this.txtnepalidate.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtnepalidate_MouseUp);
            this.txtnepalidate.Validating += new System.ComponentModel.CancelEventHandler(this.txtnepalidate_Validating);
            this.txtnepalidate.Validated += new System.EventHandler(this.txtnepalidate_Validated);
            // 
            // dtpicker
            // 
            this.dtpicker.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpicker.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpicker.DisbaleDateTimeFormat = false;
            this.dtpicker.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpicker.Location = new System.Drawing.Point(0, 0);
            this.dtpicker.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpicker.Name = "dtpicker";
            this.dtpicker.Size = new System.Drawing.Size(170, 25);
            this.dtpicker.TabIndex = 0;
            this.dtpicker.FormatChanged += new System.EventHandler(this.dtpicker_FormatChanged);
            this.dtpicker.CloseUp += new System.EventHandler(this.dtpicker_CloseUp);
            this.dtpicker.ValueChanged += new System.EventHandler(this.dtpicker_ValueChanged);
            this.dtpicker.FontChanged += new System.EventHandler(this.dtpicker_FontChanged);
            this.dtpicker.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtpicker_KeyPress);
            this.dtpicker.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtpicker_KeyUp);
            this.dtpicker.Leave += new System.EventHandler(this.dtpicker_Leave);
            this.dtpicker.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dtpicker_MouseDown);
            this.dtpicker.MouseEnter += new System.EventHandler(this.dtpicker_MouseEnter);
            this.dtpicker.MouseLeave += new System.EventHandler(this.dtpicker_MouseLeave);
            this.dtpicker.MouseHover += new System.EventHandler(this.dtpicker_MouseHover);
            this.dtpicker.MouseMove += new System.Windows.Forms.MouseEventHandler(this.dtpicker_MouseMove);
            this.dtpicker.MouseUp += new System.Windows.Forms.MouseEventHandler(this.dtpicker_MouseUp);
            this.dtpicker.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.dtpicker_PreviewKeyDown);
            this.dtpicker.Validating += new System.ComponentModel.CancelEventHandler(this.dtpicker_Validating);
            this.dtpicker.Validated += new System.EventHandler(this.dtpicker_Validated);
            // 
            // atDateTimePicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btndatepick);
            this.Controls.Add(this.txtnepalidate);
            this.Controls.Add(this.dtpicker);
            this.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "atDateTimePicker";
            this.Size = new System.Drawing.Size(170, 26);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.atDateTimePicker2_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atDateTimePicker1 dtpicker;
        private atButton btndatepick;
        private TextBoxExt txtnepalidate;
    }
}
