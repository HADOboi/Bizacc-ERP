namespace atACC.Tools
{
    partial class frmGeneratedQry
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
			this.rchGeneratedQry = new System.Windows.Forms.RichTextBox();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnClose = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnCopyAll = new System.Windows.Forms.Button();
			this.saveDlg = new System.Windows.Forms.SaveFileDialog();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// rchGeneratedQry
			// 
			this.rchGeneratedQry.Anchor = ( ( System.Windows.Forms.AnchorStyles ) ( ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom )
						| System.Windows.Forms.AnchorStyles.Left )
						| System.Windows.Forms.AnchorStyles.Right ) ) );
			this.rchGeneratedQry.Font = new System.Drawing.Font( "Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( ( byte ) ( 0 ) ) );
			this.rchGeneratedQry.Location = new System.Drawing.Point( 0, 0 );
			this.rchGeneratedQry.Name = "rchGeneratedQry";
			this.rchGeneratedQry.Size = new System.Drawing.Size( 678, 416 );
			this.rchGeneratedQry.TabIndex = 0;
			this.rchGeneratedQry.Text = "";
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point( 460, 8 );
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size( 101, 27 );
			this.btnSave.TabIndex = 1;
			this.btnSave.Text = "&Save";
			this.btnSave.UseVisualStyleBackColor = true;
			this.btnSave.Click += new System.EventHandler( this.btnSave_Click );
			// 
			// btnClose
			// 
			this.btnClose.Location = new System.Drawing.Point( 567, 8 );
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size( 101, 27 );
			this.btnClose.TabIndex = 2;
			this.btnClose.Text = "&Close";
			this.btnClose.UseVisualStyleBackColor = true;
			this.btnClose.Click += new System.EventHandler( this.btnClose_Click );
			// 
			// panel1
			// 
			this.panel1.Controls.Add( this.btnCopyAll );
			this.panel1.Controls.Add( this.btnClose );
			this.panel1.Controls.Add( this.btnSave );
			this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new System.Drawing.Point( 0, 423 );
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size( 678, 42 );
			this.panel1.TabIndex = 3;
			// 
			// btnCopyAll
			// 
			this.btnCopyAll.Location = new System.Drawing.Point( 353, 8 );
			this.btnCopyAll.Name = "btnCopyAll";
			this.btnCopyAll.Size = new System.Drawing.Size( 101, 27 );
			this.btnCopyAll.TabIndex = 3;
			this.btnCopyAll.Text = "Copy";
			this.btnCopyAll.UseVisualStyleBackColor = true;
			this.btnCopyAll.Click += new System.EventHandler( this.btnCopyAll_Click );
			// 
			// frmGeneratedQry
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size( 678, 465 );
			this.Controls.Add( this.panel1 );
			this.Controls.Add( this.rchGeneratedQry );
			this.Name = "frmGeneratedQry";
			this.Text = "Generated Query";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.panel1.ResumeLayout( false );
			this.ResumeLayout( false );

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        public System.Windows.Forms.RichTextBox rchGeneratedQry;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SaveFileDialog saveDlg;
		private System.Windows.Forms.Button btnCopyAll;
    }
}