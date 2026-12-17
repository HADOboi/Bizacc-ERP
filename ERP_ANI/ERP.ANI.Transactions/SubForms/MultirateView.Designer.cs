namespace atACC.ANI.Transactions
{
    partial class MultirateView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MultirateView));
            this.cmbMultiRate = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbMultiRate
            // 
            resources.ApplyResources(this.cmbMultiRate, "cmbMultiRate");
            this.cmbMultiRate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMultiRate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMultiRate.DropDownHeight = 300;
            this.cmbMultiRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errPrvdr.SetError(this.cmbMultiRate, resources.GetString("cmbMultiRate.Error"));
            this.cmbMultiRate.FormattingEnabled = true;
            this.errPrvdr.SetIconAlignment(this.cmbMultiRate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMultiRate.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.cmbMultiRate, ((int)(resources.GetObject("cmbMultiRate.IconPadding"))));
            this.cmbMultiRate.Name = "cmbMultiRate";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errPrvdr.SetError(this.label1, resources.GetString("label1.Error"));
            this.errPrvdr.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.errPrvdr.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errPrvdr.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPrvdr.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.errPrvdr.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPrvdr.SetError(this.btnOK, resources.GetString("btnOK.Error"));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.errPrvdr.SetIconAlignment(this.btnOK, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnOK.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.btnOK, ((int)(resources.GetObject("btnOK.IconPadding"))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            resources.ApplyResources(this.errPrvdr, "errPrvdr");
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.errPrvdr.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.errPrvdr.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errPrvdr.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errPrvdr.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errPrvdr.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errPrvdr.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // MultirateView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.cmbMultiRate);
            this.Controls.Add(this.label1);
            this.Name = "MultirateView";
            this.Load += new System.EventHandler(this.MultirateView_Load);
            this.atPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.ComboBoxExt cmbMultiRate;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
    }
}