namespace atACC.ADM.Reports
{
	partial class frmCheckListSlab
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListSlab));
            this.LblName = new atACCFramework.UserControls.atLabel();
            this.LblValue = new atACCFramework.UserControls.atLabel();
            this.LblValueType = new atACCFramework.UserControls.atLabel();
            this.LblSlabType = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.txtValue = new atACCFramework.UserControls.TextBoxExt();
            this.txtValueType = new atACCFramework.UserControls.TextBoxExt();
            this.txtSlabType = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.radSlabWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSearchList.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.atLabel2);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // LblName
            // 
            resources.ApplyResources(this.LblName, "LblName");
            this.LblName.Name = "LblName";
            this.LblName.RequiredField = false;
            // 
            // LblValue
            // 
            resources.ApplyResources(this.LblValue, "LblValue");
            this.LblValue.Name = "LblValue";
            this.LblValue.RequiredField = false;
            // 
            // LblValueType
            // 
            resources.ApplyResources(this.LblValueType, "LblValueType");
            this.LblValueType.Name = "LblValueType";
            this.LblValueType.RequiredField = false;
            // 
            // LblSlabType
            // 
            resources.ApplyResources(this.LblSlabType, "LblSlabType");
            this.LblSlabType.Name = "LblSlabType";
            this.LblSlabType.RequiredField = false;
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtValue
            // 
            resources.ApplyResources(this.txtValue, "txtValue");
            this.txtValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtValue.Format = null;
            this.txtValue.isAllowNegative = false;
            this.txtValue.isAllowSpecialChar = false;
            this.txtValue.isNumeric = false;
            this.txtValue.isTouchable = false;
            this.txtValue.Name = "txtValue";
            this.txtValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtValueType
            // 
            resources.ApplyResources(this.txtValueType, "txtValueType");
            this.txtValueType.BackColor = System.Drawing.SystemColors.Window;
            this.txtValueType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtValueType.Format = null;
            this.txtValueType.isAllowNegative = false;
            this.txtValueType.isAllowSpecialChar = false;
            this.txtValueType.isNumeric = false;
            this.txtValueType.isTouchable = false;
            this.txtValueType.Name = "txtValueType";
            this.txtValueType.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSlabType
            // 
            resources.ApplyResources(this.txtSlabType, "txtSlabType");
            this.txtSlabType.BackColor = System.Drawing.SystemColors.Window;
            this.txtSlabType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSlabType.Format = null;
            this.txtSlabType.isAllowNegative = false;
            this.txtSlabType.isAllowSpecialChar = false;
            this.txtSlabType.isNumeric = false;
            this.txtSlabType.isTouchable = false;
            this.txtSlabType.Name = "txtSlabType";
            this.txtSlabType.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.LblValueType);
            this.pnlMain.Controls.Add(this.txtValue);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.LblName);
            this.pnlMain.Controls.Add(this.LblSlabType);
            this.pnlMain.Controls.Add(this.txtSlabType);
            this.pnlMain.Controls.Add(this.txtValueType);
            this.pnlMain.Controls.Add(this.LblValue);
            this.pnlMain.Name = "pnlMain";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlSearchList
            // 
            this.pnlSearchList.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchList.Controls.Add(this.radSlabWise);
            this.pnlSearchList.Controls.Add(this.rbtAll);
            this.pnlSearchList.Controls.Add(this.lblSearchBy);
            this.pnlSearchList.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchList, "pnlSearchList");
            this.pnlSearchList.Name = "pnlSearchList";
            // 
            // radSlabWise
            // 
            resources.ApplyResources(this.radSlabWise, "radSlabWise");
            this.radSlabWise.Checked = true;
            this.radSlabWise.Name = "radSlabWise";
            this.radSlabWise.TabStop = true;
            this.radSlabWise.UseVisualStyleBackColor = true;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchList);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // frmCheckListSlab
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListSlab";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListSlab_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListSlab_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListSlab_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListSlab_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListSlab_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.ResumeLayout(false);

		}

		#endregion

        private atACCFramework.UserControls.atLabel LblName;
        private atACCFramework.UserControls.atLabel LblValue;
        private atACCFramework.UserControls.atLabel LblValueType;
        private atACCFramework.UserControls.atLabel LblSlabType;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.TextBoxExt txtValue;
        private atACCFramework.UserControls.TextBoxExt txtValueType;
        private atACCFramework.UserControls.TextBoxExt txtSlabType;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atRadioButton radSlabWise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;

    }
}