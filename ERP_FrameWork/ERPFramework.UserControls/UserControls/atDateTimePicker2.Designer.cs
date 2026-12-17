namespace atACCFramework.UserControls
{
    partial class atDateTimePicker2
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
            this.dtpicker = new System.Windows.Forms.DateTimePicker();
            this.btndatepick = new System.Windows.Forms.Button();
            this.txtnepalidate = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // dtpicker
            // 
            this.dtpicker.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpicker.Location = new System.Drawing.Point(0, 0);
            this.dtpicker.Name = "dtpicker";
            this.dtpicker.Size = new System.Drawing.Size(219, 20);
            this.dtpicker.TabIndex = 0;
            this.dtpicker.FormatChanged += new System.EventHandler(this.dtpicker_FormatChanged);
            this.dtpicker.CloseUp += new System.EventHandler(this.dtpicker_CloseUp);
            this.dtpicker.ValueChanged += new System.EventHandler(this.dtpicker_ValueChanged);
            this.dtpicker.FontChanged += new System.EventHandler(this.dtpicker_FontChanged);
            this.dtpicker.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpicker_KeyDown);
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
            // btndatepick
            // 
            this.btndatepick.Location = new System.Drawing.Point(0, 0);
            this.btndatepick.Name = "btndatepick";
            this.btndatepick.Size = new System.Drawing.Size(27, 22);
            this.btndatepick.TabIndex = 15;
            this.btndatepick.Text = "▼";
            this.btndatepick.UseVisualStyleBackColor = true;
            this.btndatepick.Click += new System.EventHandler(this.btndatepick_Click);
            // 
            // txtnepalidate
            // 
            this.txtnepalidate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtnepalidate.Location = new System.Drawing.Point(27, 33);
            this.txtnepalidate.Name = "txtnepalidate";
            this.txtnepalidate.Size = new System.Drawing.Size(192, 20);
            this.txtnepalidate.TabIndex = 14;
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
            // atDateTimePicker2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btndatepick);
            this.Controls.Add(this.txtnepalidate);
            this.Controls.Add(this.dtpicker);
            this.Name = "atDateTimePicker2";
            this.Size = new System.Drawing.Size(219, 56);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.atDateTimePicker2_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpicker;
        private System.Windows.Forms.Button btndatepick;
        private System.Windows.Forms.TextBox txtnepalidate;
    }
}
