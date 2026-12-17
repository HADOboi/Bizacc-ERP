namespace atACC.ANI.Transactions
{
    partial class SelectSlabView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectSlabView));
            this.lblSalesType = new System.Windows.Forms.Label();
            this.cmbSlabType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbSlab = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSlab = new System.Windows.Forms.Label();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSalesType
            // 
            resources.ApplyResources(this.lblSalesType, "lblSalesType");
            this.errPvdr.SetError(this.lblSalesType, resources.GetString("lblSalesType.Error"));
            this.errPvdr.SetIconAlignment(this.lblSalesType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalesType.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblSalesType, ((int)(resources.GetObject("lblSalesType.IconPadding"))));
            this.lblSalesType.Name = "lblSalesType";
            // 
            // cmbSlabType
            // 
            resources.ApplyResources(this.cmbSlabType, "cmbSlabType");
            this.cmbSlabType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSlabType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSlabType.DropDownHeight = 300;
            this.cmbSlabType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errPvdr.SetError(this.cmbSlabType, resources.GetString("cmbSlabType.Error"));
            this.cmbSlabType.FormattingEnabled = true;
            this.errPvdr.SetIconAlignment(this.cmbSlabType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSlabType.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.cmbSlabType, ((int)(resources.GetObject("cmbSlabType.IconPadding"))));
            this.cmbSlabType.Name = "cmbSlabType";
            this.cmbSlabType.SelectedIndexChanged += new System.EventHandler(this.cmbSlabType_SelectedIndexChanged);
            // 
            // cmbSlab
            // 
            resources.ApplyResources(this.cmbSlab, "cmbSlab");
            this.cmbSlab.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSlab.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSlab.DropDownHeight = 300;
            this.cmbSlab.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errPvdr.SetError(this.cmbSlab, resources.GetString("cmbSlab.Error"));
            this.cmbSlab.FormattingEnabled = true;
            this.errPvdr.SetIconAlignment(this.cmbSlab, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSlab.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.cmbSlab, ((int)(resources.GetObject("cmbSlab.IconPadding"))));
            this.cmbSlab.Name = "cmbSlab";
            // 
            // lblSlab
            // 
            resources.ApplyResources(this.lblSlab, "lblSlab");
            this.errPvdr.SetError(this.lblSlab, resources.GetString("lblSlab.Error"));
            this.errPvdr.SetIconAlignment(this.lblSlab, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSlab.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblSlab, ((int)(resources.GetObject("lblSlab.IconPadding"))));
            this.lblSlab.Name = "lblSlab";
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.errPvdr.SetError(this.pnlFooter, resources.GetString("pnlFooter.Error"));
            this.errPvdr.SetIconAlignment(this.pnlFooter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFooter.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.pnlFooter, ((int)(resources.GetObject("pnlFooter.IconPadding"))));
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPvdr.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.errPvdr.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPvdr.SetError(this.btnOK, resources.GetString("btnOK.Error"));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.errPvdr.SetIconAlignment(this.btnOK, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnOK.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.btnOK, ((int)(resources.GetObject("btnOK.IconPadding"))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            resources.ApplyResources(this.errPvdr, "errPvdr");
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errPvdr.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errPvdr.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.errPvdr.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.errPvdr.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // SelectSlabView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.cmbSlab);
            this.Controls.Add(this.lblSlab);
            this.Controls.Add(this.cmbSlabType);
            this.Controls.Add(this.lblSalesType);
            this.Name = "SelectSlabView";
            this.Load += new System.EventHandler(this.SelectSlabView_Load);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSalesType;
        private atACCFramework.UserControls.ComboBoxExt cmbSlabType;
        private atACCFramework.UserControls.ComboBoxExt cmbSlab;
        private System.Windows.Forms.Label lblSlab;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ErrorProvider errPvdr;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
    }
}