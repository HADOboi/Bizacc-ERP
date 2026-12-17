namespace atACC.ServiceManagement
{
    partial class FrmCheckListServiceInsurance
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckListServiceInsurance));
            this.pnlCheckListServiceInsurance = new System.Windows.Forms.Panel();
            this.lblInsuranceCode = new atACCFramework.UserControls.atLabel();
            this.txtInsuranceCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblInsuranceName = new atACCFramework.UserControls.atLabel();
            this.txtInsuranceName = new atACCFramework.UserControls.TextBoxExt();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radServiceInsurance = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlCheckListServiceInsurance.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHead);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlCheckListServiceInsurance
            // 
            resources.ApplyResources(this.pnlCheckListServiceInsurance, "pnlCheckListServiceInsurance");
            this.pnlCheckListServiceInsurance.Controls.Add(this.lblInsuranceCode);
            this.pnlCheckListServiceInsurance.Controls.Add(this.txtInsuranceCode);
            this.pnlCheckListServiceInsurance.Controls.Add(this.lblInsuranceName);
            this.pnlCheckListServiceInsurance.Controls.Add(this.txtInsuranceName);
            this.errProvider.SetError(this.pnlCheckListServiceInsurance, resources.GetString("pnlCheckListServiceInsurance.Error"));
            this.errProvider.SetIconAlignment(this.pnlCheckListServiceInsurance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCheckListServiceInsurance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCheckListServiceInsurance, ((int)(resources.GetObject("pnlCheckListServiceInsurance.IconPadding"))));
            this.pnlCheckListServiceInsurance.Name = "pnlCheckListServiceInsurance";
            // 
            // lblInsuranceCode
            // 
            resources.ApplyResources(this.lblInsuranceCode, "lblInsuranceCode");
            this.errProvider.SetError(this.lblInsuranceCode, resources.GetString("lblInsuranceCode.Error"));
            this.errProvider.SetIconAlignment(this.lblInsuranceCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInsuranceCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInsuranceCode, ((int)(resources.GetObject("lblInsuranceCode.IconPadding"))));
            this.lblInsuranceCode.Name = "lblInsuranceCode";
            this.lblInsuranceCode.RequiredField = false;
            // 
            // txtInsuranceCode
            // 
            resources.ApplyResources(this.txtInsuranceCode, "txtInsuranceCode");
            this.txtInsuranceCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtInsuranceCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInsuranceCode, resources.GetString("txtInsuranceCode.Error"));
            this.txtInsuranceCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtInsuranceCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInsuranceCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInsuranceCode, ((int)(resources.GetObject("txtInsuranceCode.IconPadding"))));
            this.txtInsuranceCode.isAllowNegative = false;
            this.txtInsuranceCode.isAllowSpecialChar = false;
            this.txtInsuranceCode.isNumbersOnly = false;
            this.txtInsuranceCode.isNumeric = false;
            this.txtInsuranceCode.isTouchable = false;
            this.txtInsuranceCode.Name = "txtInsuranceCode";
            this.txtInsuranceCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInsuranceCode.TextChanged += new System.EventHandler(this.txtInsuranceCode_TextChanged);
            // 
            // lblInsuranceName
            // 
            resources.ApplyResources(this.lblInsuranceName, "lblInsuranceName");
            this.errProvider.SetError(this.lblInsuranceName, resources.GetString("lblInsuranceName.Error"));
            this.errProvider.SetIconAlignment(this.lblInsuranceName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInsuranceName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInsuranceName, ((int)(resources.GetObject("lblInsuranceName.IconPadding"))));
            this.lblInsuranceName.Name = "lblInsuranceName";
            this.lblInsuranceName.RequiredField = false;
            // 
            // txtInsuranceName
            // 
            resources.ApplyResources(this.txtInsuranceName, "txtInsuranceName");
            this.txtInsuranceName.BackColor = System.Drawing.SystemColors.Window;
            this.txtInsuranceName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInsuranceName, resources.GetString("txtInsuranceName.Error"));
            this.txtInsuranceName.Format = null;
            this.errProvider.SetIconAlignment(this.txtInsuranceName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInsuranceName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInsuranceName, ((int)(resources.GetObject("txtInsuranceName.IconPadding"))));
            this.txtInsuranceName.isAllowNegative = false;
            this.txtInsuranceName.isAllowSpecialChar = false;
            this.txtInsuranceName.isNumbersOnly = false;
            this.txtInsuranceName.isNumeric = false;
            this.txtInsuranceName.isTouchable = false;
            this.txtInsuranceName.Name = "txtInsuranceName";
            this.txtInsuranceName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInsuranceName.TextChanged += new System.EventHandler(this.txtInsuranceName_TextChanged);
            // 
            // pnlSearchCriteria
            // 
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator0);
            this.pnlSearchCriteria.Controls.Add(this.lblSearchBy);
            this.pnlSearchCriteria.Controls.Add(this.radAll);
            this.pnlSearchCriteria.Controls.Add(this.radServiceInsurance);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlSearchCriteria, resources.GetString("pnlSearchCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchCriteria, ((int)(resources.GetObject("pnlSearchCriteria.IconPadding"))));
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.errProvider.SetError(this.radAll, resources.GetString("radAll.Error"));
            this.errProvider.SetIconAlignment(this.radAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radAll, ((int)(resources.GetObject("radAll.IconPadding"))));
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // radServiceInsurance
            // 
            resources.ApplyResources(this.radServiceInsurance, "radServiceInsurance");
            this.errProvider.SetError(this.radServiceInsurance, resources.GetString("radServiceInsurance.Error"));
            this.errProvider.SetIconAlignment(this.radServiceInsurance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radServiceInsurance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radServiceInsurance, ((int)(resources.GetObject("radServiceInsurance.IconPadding"))));
            this.radServiceInsurance.Name = "radServiceInsurance";
            this.radServiceInsurance.UseVisualStyleBackColor = true;
            this.radServiceInsurance.CheckedChanged += new System.EventHandler(this.radServiceInsurance_CheckedChanged);
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // FrmCheckListServiceInsurance
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCheckListServiceInsurance);
            this.Controls.Add(this.pnlSearchCriteria);
            this.Name = "FrmCheckListServiceInsurance";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListServiceInsurance_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListServiceInsurance_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListServiceInsurance_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.FrmCheckListServiceInsurance_atHyperLinkClick);
            this.Activated += new System.EventHandler(this.frmCheckListServiceInsurance_Activated);
            this.Load += new System.EventHandler(this.FrmCheckListServiceInsurance_Load);
            this.Controls.SetChildIndex(this.pnlSearchCriteria, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlCheckListServiceInsurance, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlCheckListServiceInsurance.ResumeLayout(false);
            this.pnlCheckListServiceInsurance.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.pnlSearchCriteria.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCheckListServiceInsurance;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radServiceInsurance;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblInsuranceName;
        private atACCFramework.UserControls.TextBoxExt txtInsuranceName;
        private atACCFramework.UserControls.atLabel lblInsuranceCode;
        private atACCFramework.UserControls.TextBoxExt txtInsuranceCode;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHead;
    }
}