namespace atACC.CRM.Masters
{
    partial class SupportStageView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SupportStageView));
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtArabicCaption = new atACCFramework.UserControls.TextBoxExt();
            this.txtEnglishCaption = new atACCFramework.UserControls.TextBoxExt();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.txtDisplayOrder = new atACCFramework.UserControls.TextBoxExt();
            this.lblDisplayOrder = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtArabicCaption
            // 
            resources.ApplyResources(this.txtArabicCaption, "txtArabicCaption");
            this.txtArabicCaption.BackColor = System.Drawing.SystemColors.Window;
            this.txtArabicCaption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtArabicCaption, resources.GetString("txtArabicCaption.Error"));
            this.txtArabicCaption.Format = null;
            this.errProvider.SetIconAlignment(this.txtArabicCaption, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtArabicCaption.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtArabicCaption, ((int)(resources.GetObject("txtArabicCaption.IconPadding"))));
            this.txtArabicCaption.isAllowNegative = false;
            this.txtArabicCaption.isAllowSpecialChar = false;
            this.txtArabicCaption.isNumbersOnly = false;
            this.txtArabicCaption.isNumeric = false;
            this.txtArabicCaption.isTouchable = false;
            this.txtArabicCaption.Name = "txtArabicCaption";
            this.txtArabicCaption.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtEnglishCaption
            // 
            resources.ApplyResources(this.txtEnglishCaption, "txtEnglishCaption");
            this.txtEnglishCaption.BackColor = System.Drawing.SystemColors.Window;
            this.txtEnglishCaption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtEnglishCaption, resources.GetString("txtEnglishCaption.Error"));
            this.txtEnglishCaption.Format = null;
            this.errProvider.SetIconAlignment(this.txtEnglishCaption, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtEnglishCaption.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtEnglishCaption, ((int)(resources.GetObject("txtEnglishCaption.IconPadding"))));
            this.txtEnglishCaption.isAllowNegative = false;
            this.txtEnglishCaption.isAllowSpecialChar = false;
            this.txtEnglishCaption.isNumbersOnly = false;
            this.txtEnglishCaption.isNumeric = false;
            this.txtEnglishCaption.isTouchable = false;
            this.txtEnglishCaption.Name = "txtEnglishCaption";
            this.txtEnglishCaption.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // txtDisplayOrder
            // 
            resources.ApplyResources(this.txtDisplayOrder, "txtDisplayOrder");
            this.txtDisplayOrder.BackColor = System.Drawing.SystemColors.Window;
            this.txtDisplayOrder.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDisplayOrder, resources.GetString("txtDisplayOrder.Error"));
            this.txtDisplayOrder.Format = null;
            this.errProvider.SetIconAlignment(this.txtDisplayOrder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDisplayOrder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDisplayOrder, ((int)(resources.GetObject("txtDisplayOrder.IconPadding"))));
            this.txtDisplayOrder.isAllowNegative = false;
            this.txtDisplayOrder.isAllowSpecialChar = false;
            this.txtDisplayOrder.isNumbersOnly = true;
            this.txtDisplayOrder.isNumeric = false;
            this.txtDisplayOrder.isTouchable = false;
            this.txtDisplayOrder.Name = "txtDisplayOrder";
            this.txtDisplayOrder.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDisplayOrder.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDisplayOrder_KeyDown);
            // 
            // lblDisplayOrder
            // 
            resources.ApplyResources(this.lblDisplayOrder, "lblDisplayOrder");
            this.errProvider.SetError(this.lblDisplayOrder, resources.GetString("lblDisplayOrder.Error"));
            this.errProvider.SetIconAlignment(this.lblDisplayOrder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDisplayOrder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDisplayOrder, ((int)(resources.GetObject("lblDisplayOrder.IconPadding"))));
            this.lblDisplayOrder.Name = "lblDisplayOrder";
            this.lblDisplayOrder.RequiredField = false;
            // 
            // SupportStageView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblDisplayOrder);
            this.Controls.Add(this.txtDisplayOrder);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.txtArabicCaption);
            this.Controls.Add(this.txtEnglishCaption);
            this.Controls.Add(this.lblName);
            this.Name = "SupportStageView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmStageView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmStageView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmStageView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmStageView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmStageView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmStageView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmStageView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmStageView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmStageView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmStageView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmStageView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.txtEnglishCaption, 0);
            this.Controls.SetChildIndex(this.txtArabicCaption, 0);
            this.Controls.SetChildIndex(this.atLabel1, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.atLabel2, 0);
            this.Controls.SetChildIndex(this.txtDisplayOrder, 0);
            this.Controls.SetChildIndex(this.lblDisplayOrder, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtArabicCaption;
        private atACCFramework.UserControls.TextBoxExt txtEnglishCaption;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtDisplayOrder;
        private atACCFramework.UserControls.atLabel lblDisplayOrder;
    }
}