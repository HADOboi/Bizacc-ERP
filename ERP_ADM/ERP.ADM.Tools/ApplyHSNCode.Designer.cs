namespace atACC.ADM.Tools
{
    partial class ApplyHSNCode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ApplyHSNCode));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.rbtApplyToBlank = new atACCFramework.UserControls.atRadioButton();
            this.lblHSNCode = new atACCFramework.UserControls.atLabel();
            this.rbtApplytoAll = new atACCFramework.UserControls.atRadioButton();
            this.txtHSNCode = new atACCFramework.UserControls.TextBoxExt();
            this.btnSelected = new atACCFramework.UserControls.atButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.grpGroupwise = new atACCFramework.UserControls.atGroupBox();
            this.CmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProductGroup = new atACCFramework.UserControls.atLabel();
            this.rbtApplySubGroupInside = new atACCFramework.UserControls.atRadioButton();
            this.rbtApplySelectedGrp = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.grpGroupwise.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atGroupBox1);
            this.pnlMain.Controls.Add(this.btnSelected);
            this.pnlMain.Controls.Add(this.rbtAll);
            this.pnlMain.Controls.Add(this.rbtGroupwise);
            this.pnlMain.Controls.Add(this.grpProductwise);
            this.pnlMain.Controls.Add(this.grpGroupwise);
            this.pnlMain.Controls.Add(this.rbtProductwise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atGroupBox1
            // 
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.rbtApplyToBlank);
            this.atGroupBox1.Controls.Add(this.lblHSNCode);
            this.atGroupBox1.Controls.Add(this.rbtApplytoAll);
            this.atGroupBox1.Controls.Add(this.txtHSNCode);
            this.errProvider.SetError(this.atGroupBox1, resources.GetString("atGroupBox1.Error"));
            this.errProvider.SetIconAlignment(this.atGroupBox1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atGroupBox1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atGroupBox1, ((int)(resources.GetObject("atGroupBox1.IconPadding"))));
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // rbtApplyToBlank
            // 
            resources.ApplyResources(this.rbtApplyToBlank, "rbtApplyToBlank");
            this.errProvider.SetError(this.rbtApplyToBlank, resources.GetString("rbtApplyToBlank.Error"));
            this.errProvider.SetIconAlignment(this.rbtApplyToBlank, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtApplyToBlank.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtApplyToBlank, ((int)(resources.GetObject("rbtApplyToBlank.IconPadding"))));
            this.rbtApplyToBlank.Name = "rbtApplyToBlank";
            this.rbtApplyToBlank.UseVisualStyleBackColor = true;
            // 
            // lblHSNCode
            // 
            resources.ApplyResources(this.lblHSNCode, "lblHSNCode");
            this.errProvider.SetError(this.lblHSNCode, resources.GetString("lblHSNCode.Error"));
            this.errProvider.SetIconAlignment(this.lblHSNCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHSNCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHSNCode, ((int)(resources.GetObject("lblHSNCode.IconPadding"))));
            this.lblHSNCode.Name = "lblHSNCode";
            this.lblHSNCode.RequiredField = false;
            // 
            // rbtApplytoAll
            // 
            resources.ApplyResources(this.rbtApplytoAll, "rbtApplytoAll");
            this.rbtApplytoAll.Checked = true;
            this.errProvider.SetError(this.rbtApplytoAll, resources.GetString("rbtApplytoAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtApplytoAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtApplytoAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtApplytoAll, ((int)(resources.GetObject("rbtApplytoAll.IconPadding"))));
            this.rbtApplytoAll.Name = "rbtApplytoAll";
            this.rbtApplytoAll.TabStop = true;
            this.rbtApplytoAll.UseVisualStyleBackColor = true;
            // 
            // txtHSNCode
            // 
            resources.ApplyResources(this.txtHSNCode, "txtHSNCode");
            this.txtHSNCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtHSNCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtHSNCode, resources.GetString("txtHSNCode.Error"));
            this.txtHSNCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtHSNCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtHSNCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtHSNCode, ((int)(resources.GetObject("txtHSNCode.IconPadding"))));
            this.txtHSNCode.isAllowNegative = false;
            this.txtHSNCode.isAllowSpecialChar = false;
            this.txtHSNCode.isNumbersOnly = false;
            this.txtHSNCode.isNumeric = false;
            this.txtHSNCode.isTouchable = false;
            this.txtHSNCode.Name = "txtHSNCode";
            this.txtHSNCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnSelected
            // 
            resources.ApplyResources(this.btnSelected, "btnSelected");
            this.btnSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnSelected, resources.GetString("btnSelected.Error"));
            this.btnSelected.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSelected, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSelected.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSelected, ((int)(resources.GetObject("btnSelected.IconPadding"))));
            this.btnSelected.Name = "btnSelected";
            this.btnSelected.UseVisualStyleBackColor = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.errProvider.SetError(this.rbtGroupwise, resources.GetString("rbtGroupwise.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupwise, ((int)(resources.GetObject("rbtGroupwise.IconPadding"))));
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            this.rbtGroupwise.CheckedChanged += new System.EventHandler(this.rbtGroupwise_CheckedChanged);
            // 
            // grpProductwise
            // 
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.txtProductName);
            this.grpProductwise.Controls.Add(this.lblProductName);
            this.errProvider.SetError(this.grpProductwise, resources.GetString("grpProductwise.Error"));
            this.errProvider.SetIconAlignment(this.grpProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpProductwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpProductwise, ((int)(resources.GetObject("grpProductwise.IconPadding"))));
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProductName, resources.GetString("txtProductName.Error"));
            this.txtProductName.Format = null;
            this.errProvider.SetIconAlignment(this.txtProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProductName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProductName, ((int)(resources.GetObject("txtProductName.IconPadding"))));
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.errProvider.SetError(this.lblProductName, resources.GetString("lblProductName.Error"));
            this.errProvider.SetIconAlignment(this.lblProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProductName, ((int)(resources.GetObject("lblProductName.IconPadding"))));
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // grpGroupwise
            // 
            resources.ApplyResources(this.grpGroupwise, "grpGroupwise");
            this.grpGroupwise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupwise.Controls.Add(this.CmbProductGroup);
            this.grpGroupwise.Controls.Add(this.lblProductGroup);
            this.grpGroupwise.Controls.Add(this.rbtApplySubGroupInside);
            this.grpGroupwise.Controls.Add(this.rbtApplySelectedGrp);
            this.errProvider.SetError(this.grpGroupwise, resources.GetString("grpGroupwise.Error"));
            this.errProvider.SetIconAlignment(this.grpGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroupwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGroupwise, ((int)(resources.GetObject("grpGroupwise.IconPadding"))));
            this.grpGroupwise.Name = "grpGroupwise";
            this.grpGroupwise.TabStop = false;
            // 
            // CmbProductGroup
            // 
            resources.ApplyResources(this.CmbProductGroup, "CmbProductGroup");
            this.CmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbProductGroup.DropDownHeight = 300;
            this.CmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbProductGroup, resources.GetString("CmbProductGroup.Error"));
            this.CmbProductGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbProductGroup, ((int)(resources.GetObject("CmbProductGroup.IconPadding"))));
            this.CmbProductGroup.Name = "CmbProductGroup";
            // 
            // lblProductGroup
            // 
            resources.ApplyResources(this.lblProductGroup, "lblProductGroup");
            this.errProvider.SetError(this.lblProductGroup, resources.GetString("lblProductGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProductGroup, ((int)(resources.GetObject("lblProductGroup.IconPadding"))));
            this.lblProductGroup.Name = "lblProductGroup";
            this.lblProductGroup.RequiredField = false;
            // 
            // rbtApplySubGroupInside
            // 
            resources.ApplyResources(this.rbtApplySubGroupInside, "rbtApplySubGroupInside");
            this.errProvider.SetError(this.rbtApplySubGroupInside, resources.GetString("rbtApplySubGroupInside.Error"));
            this.errProvider.SetIconAlignment(this.rbtApplySubGroupInside, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtApplySubGroupInside.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtApplySubGroupInside, ((int)(resources.GetObject("rbtApplySubGroupInside.IconPadding"))));
            this.rbtApplySubGroupInside.Name = "rbtApplySubGroupInside";
            this.rbtApplySubGroupInside.UseVisualStyleBackColor = true;
            // 
            // rbtApplySelectedGrp
            // 
            resources.ApplyResources(this.rbtApplySelectedGrp, "rbtApplySelectedGrp");
            this.rbtApplySelectedGrp.Checked = true;
            this.errProvider.SetError(this.rbtApplySelectedGrp, resources.GetString("rbtApplySelectedGrp.Error"));
            this.errProvider.SetIconAlignment(this.rbtApplySelectedGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtApplySelectedGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtApplySelectedGrp, ((int)(resources.GetObject("rbtApplySelectedGrp.IconPadding"))));
            this.rbtApplySelectedGrp.Name = "rbtApplySelectedGrp";
            this.rbtApplySelectedGrp.TabStop = true;
            this.rbtApplySelectedGrp.UseVisualStyleBackColor = true;
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.errProvider.SetError(this.rbtProductwise, resources.GetString("rbtProductwise.Error"));
            this.errProvider.SetIconAlignment(this.rbtProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProductwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProductwise, ((int)(resources.GetObject("rbtProductwise.IconPadding"))));
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
            // 
            // ApplyHSNCode
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "ApplyHSNCode";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.ApplyHSNCode_atOkClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.ApplyHSNCode_atValidate);
            this.Load += new System.EventHandler(this.ApplyHSNCode_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.grpGroupwise.ResumeLayout(false);
            this.grpGroupwise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnSelected;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atGroupBox grpProductwise;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atGroupBox grpGroupwise;
        private atACCFramework.UserControls.ComboBoxExt CmbProductGroup;
        private atACCFramework.UserControls.atLabel lblProductGroup;
        private atACCFramework.UserControls.atRadioButton rbtApplySubGroupInside;
        private atACCFramework.UserControls.atRadioButton rbtApplySelectedGrp;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atLabel lblHSNCode;
        private atACCFramework.UserControls.TextBoxExt txtHSNCode;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atRadioButton rbtApplyToBlank;
        private atACCFramework.UserControls.atRadioButton rbtApplytoAll;
    }
}