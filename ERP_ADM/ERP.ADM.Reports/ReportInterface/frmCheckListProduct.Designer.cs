namespace atACC.ADM.Reports
{
	partial class frmCheckListProduct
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
			if ( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListProduct));
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.GrpProductWise = new atACCFramework.UserControls.atGroupBox();
            this.GrpGroupWise = new atACCFramework.UserControls.atGroupBox();
            this.radProductWise = new atACCFramework.UserControls.atRadioButton();
            this.radGroupWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpProductWise.SuspendLayout();
            this.GrpGroupWise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchList.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.atLabel4);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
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
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbProductGroup, resources.GetString("cmbProductGroup.Error"));
            this.cmbProductGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProductGroup, ((int)(resources.GetObject("cmbProductGroup.IconPadding"))));
            this.cmbProductGroup.Name = "cmbProductGroup";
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
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.GrpProductWise);
            this.pnlMain.Controls.Add(this.GrpGroupWise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // GrpProductWise
            // 
            resources.ApplyResources(this.GrpProductWise, "GrpProductWise");
            this.GrpProductWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductWise.Controls.Add(this.txtProductName);
            this.GrpProductWise.Controls.Add(this.atLabel2);
            this.errProvider.SetError(this.GrpProductWise, resources.GetString("GrpProductWise.Error"));
            this.GrpProductWise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.GrpProductWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpProductWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpProductWise, ((int)(resources.GetObject("GrpProductWise.IconPadding"))));
            this.GrpProductWise.Name = "GrpProductWise";
            this.GrpProductWise.TabStop = false;
            // 
            // GrpGroupWise
            // 
            resources.ApplyResources(this.GrpGroupWise, "GrpGroupWise");
            this.GrpGroupWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpGroupWise.Controls.Add(this.atLabel3);
            this.GrpGroupWise.Controls.Add(this.cmbProductGroup);
            this.errProvider.SetError(this.GrpGroupWise, resources.GetString("GrpGroupWise.Error"));
            this.GrpGroupWise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.GrpGroupWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpGroupWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpGroupWise, ((int)(resources.GetObject("GrpGroupWise.IconPadding"))));
            this.GrpGroupWise.Name = "GrpGroupWise";
            this.GrpGroupWise.TabStop = false;
            // 
            // radProductWise
            // 
            resources.ApplyResources(this.radProductWise, "radProductWise");
            this.radProductWise.Checked = true;
            this.errProvider.SetError(this.radProductWise, resources.GetString("radProductWise.Error"));
            this.errProvider.SetIconAlignment(this.radProductWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radProductWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radProductWise, ((int)(resources.GetObject("radProductWise.IconPadding"))));
            this.radProductWise.Name = "radProductWise";
            this.radProductWise.TabStop = true;
            this.radProductWise.UseVisualStyleBackColor = true;
            this.radProductWise.CheckedChanged += new System.EventHandler(this.radProductWise_CheckedChanged);
            // 
            // radGroupWise
            // 
            resources.ApplyResources(this.radGroupWise, "radGroupWise");
            this.errProvider.SetError(this.radGroupWise, resources.GetString("radGroupWise.Error"));
            this.errProvider.SetIconAlignment(this.radGroupWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radGroupWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radGroupWise, ((int)(resources.GetObject("radGroupWise.IconPadding"))));
            this.radGroupWise.Name = "radGroupWise";
            this.radGroupWise.UseVisualStyleBackColor = true;
            this.radGroupWise.CheckedChanged += new System.EventHandler(this.radGroupWise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchList);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchList
            // 
            resources.ApplyResources(this.pnlSearchList, "pnlSearchList");
            this.pnlSearchList.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchList.Controls.Add(this.radProductWise);
            this.pnlSearchList.Controls.Add(this.rbtAll);
            this.pnlSearchList.Controls.Add(this.radGroupWise);
            this.pnlSearchList.Controls.Add(this.lblSearchBy);
            this.pnlSearchList.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchList, resources.GetString("pnlSearchList.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchList, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchList.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchList, ((int)(resources.GetObject("pnlSearchList.IconPadding"))));
            this.pnlSearchList.Name = "pnlSearchList";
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
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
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
            // frmCheckListProduct
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListProduct";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListProduct_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListProduct_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListProduct_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListProduct_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListProduct_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.GrpProductWise.ResumeLayout(false);
            this.GrpProductWise.PerformLayout();
            this.GrpGroupWise.ResumeLayout(false);
            this.GrpGroupWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
		private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox GrpProductWise;
        private atACCFramework.UserControls.atGroupBox GrpGroupWise;
        private atACCFramework.UserControls.atRadioButton radProductWise;
        private atACCFramework.UserControls.atRadioButton radGroupWise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
	}
}