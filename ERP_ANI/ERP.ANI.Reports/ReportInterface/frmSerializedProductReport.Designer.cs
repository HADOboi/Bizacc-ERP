namespace atACC.ANI.Reports
{
    partial class frmSerializedProductReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSerializedProductReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.dtpAsOnDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblAsOn = new atACCFramework.UserControls.atLabel();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.grpGroupwise = new atACCFramework.UserControls.atGroupBox();
            this.lblGroupName = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblDepotName = new atACCFramework.UserControls.atLabel();
            this.cmbDepot = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.grpGroupwise.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.btnSeperator3);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator2);
            this.pnlSearchBylist.Controls.Add(this.rbtGroupwise);
            this.pnlSearchBylist.Controls.Add(this.rbtProductwise);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.errProvider.SetIconAlignment(this.btnSeperator3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator3.IconAlignment"))));
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.errProvider.SetIconAlignment(this.rbtGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupwise.IconAlignment"))));
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            this.rbtGroupwise.CheckedChanged += new System.EventHandler(this.rbtGroupwise_CheckedChanged);
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.rbtProductwise.Checked = true;
            this.errProvider.SetIconAlignment(this.rbtProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProductwise.IconAlignment"))));
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.TabStop = true;
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atGroupBox1);
            this.pnlMain.Controls.Add(this.pnlSearchCriteria);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atGroupBox1
            // 
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.dtpAsOnDate);
            this.atGroupBox1.Controls.Add(this.lblAsOn);
            this.errProvider.SetIconAlignment(this.atGroupBox1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atGroupBox1.IconAlignment"))));
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // dtpAsOnDate
            // 
            this.dtpAsOnDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpAsOnDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAsOnDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpAsOnDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpAsOnDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpAsOnDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpAsOnDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpAsOnDate.Checked = true;
            resources.ApplyResources(this.dtpAsOnDate, "dtpAsOnDate");
            this.dtpAsOnDate.DisbaleDateTimeFormat = true;
            this.dtpAsOnDate.DisbaleShortDateTimeFormat = false;
            this.dtpAsOnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpAsOnDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpAsOnDate.IconAlignment"))));
            this.dtpAsOnDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpAsOnDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpAsOnDate.Name = "dtpAsOnDate";
            this.dtpAsOnDate.Value = new System.DateTime(2019, 5, 27, 12, 14, 23, 41);
            // 
            // lblAsOn
            // 
            resources.ApplyResources(this.lblAsOn, "lblAsOn");
            this.errProvider.SetIconAlignment(this.lblAsOn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAsOn.IconAlignment"))));
            this.lblAsOn.Name = "lblAsOn";
            this.lblAsOn.RequiredField = false;
            // 
            // pnlSearchCriteria
            // 
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.grpGroupwise);
            this.pnlSearchCriteria.Controls.Add(this.grpProductwise);
            this.errProvider.SetIconAlignment(this.pnlSearchCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchCriteria.IconAlignment"))));
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // grpGroupwise
            // 
            resources.ApplyResources(this.grpGroupwise, "grpGroupwise");
            this.grpGroupwise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupwise.Controls.Add(this.lblGroupName);
            this.grpGroupwise.Controls.Add(this.cmbProductGroup);
            this.errProvider.SetIconAlignment(this.grpGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroupwise.IconAlignment"))));
            this.grpGroupwise.Name = "grpGroupwise";
            this.grpGroupwise.TabStop = false;
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.errProvider.SetIconAlignment(this.lblGroupName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupName.IconAlignment"))));
            this.lblGroupName.Name = "lblGroupName";
            this.lblGroupName.RequiredField = false;
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProductGroup.IconAlignment"))));
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // grpProductwise
            // 
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.lblProductName);
            this.grpProductwise.Controls.Add(this.txtProductName);
            this.errProvider.SetIconAlignment(this.grpProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpProductwise.IconAlignment"))));
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.errProvider.SetIconAlignment(this.lblProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductName.IconAlignment"))));
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.errProvider.SetIconAlignment(this.txtProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProductName.IconAlignment"))));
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
            this.txtProductName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProductName_KeyDown);
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // grpBranchwise
            // 
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblDepotName);
            this.grpBranchwise.Controls.Add(this.cmbDepot);
            this.errProvider.SetIconAlignment(this.grpBranchwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBranchwise.IconAlignment"))));
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.errProvider.SetIconAlignment(this.lblDepotName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepotName.IconAlignment"))));
            this.lblDepotName.Name = "lblDepotName";
            this.lblDepotName.RequiredField = false;
            // 
            // cmbDepot
            // 
            resources.ApplyResources(this.cmbDepot, "cmbDepot");
            this.cmbDepot.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepot.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepot.DropDownHeight = 300;
            this.cmbDepot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepot.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDepot, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDepot.IconAlignment"))));
            this.cmbDepot.Name = "cmbDepot";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmSerializedProductReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmSerializedProductReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmSerializedProductReport_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmSerializedProductReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmSerializedProductReport_atSubReportProcessing);
            this.Load += new System.EventHandler(this.frmSerializedProductReport_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSerializedProductReport_KeyDown);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.grpGroupwise.ResumeLayout(false);
            this.grpGroupwise.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atDateTimePicker dtpAsOnDate;
        private atACCFramework.UserControls.atLabel lblAsOn;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private atACCFramework.UserControls.atGroupBox grpGroupwise;
        private atACCFramework.UserControls.atLabel lblGroupName;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atGroupBox grpProductwise;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblDepotName;
        private atACCFramework.UserControls.ComboBoxExt cmbDepot;
        private atACCFramework.UserControls.atLabel lblHeading;
    }
}