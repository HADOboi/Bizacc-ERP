namespace atACC.Payroll
{
    partial class ExpressionBuilderView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpressionBuilderView));
            this.GrpComponents = new atACCFramework.UserControls.atGroupBox();
            this.lstComponet = new System.Windows.Forms.ListBox();
            this.cmbComponent = new atACCFramework.UserControls.ComboBoxExt();
            this.txtExpression = new atACCFramework.UserControls.TextBoxExt();
            this.grpExpression = new atACCFramework.UserControls.atGroupBox();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.GrpComponents.SuspendLayout();
            this.grpExpression.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // GrpComponents
            // 
            resources.ApplyResources(this.GrpComponents, "GrpComponents");
            this.GrpComponents.BackColor = System.Drawing.Color.Transparent;
            this.GrpComponents.Controls.Add(this.lstComponet);
            this.GrpComponents.Controls.Add(this.cmbComponent);
            this.errProvider.SetError(this.GrpComponents, resources.GetString("GrpComponents.Error"));
            this.errProvider.SetIconAlignment(this.GrpComponents, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpComponents.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpComponents, ((int)(resources.GetObject("GrpComponents.IconPadding"))));
            this.GrpComponents.Name = "GrpComponents";
            this.GrpComponents.TabStop = false;
            // 
            // lstComponet
            // 
            resources.ApplyResources(this.lstComponet, "lstComponet");
            this.lstComponet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lstComponet, resources.GetString("lstComponet.Error"));
            this.lstComponet.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.lstComponet, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lstComponet.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lstComponet, ((int)(resources.GetObject("lstComponet.IconPadding"))));
            this.lstComponet.Name = "lstComponet";
            this.lstComponet.DoubleClick += new System.EventHandler(this.lstComponet_DoubleClick);
            // 
            // cmbComponent
            // 
            resources.ApplyResources(this.cmbComponent, "cmbComponent");
            this.cmbComponent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbComponent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbComponent.DropDownHeight = 300;
            this.cmbComponent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbComponent, resources.GetString("cmbComponent.Error"));
            this.cmbComponent.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbComponent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbComponent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbComponent, ((int)(resources.GetObject("cmbComponent.IconPadding"))));
            this.cmbComponent.Name = "cmbComponent";
            this.cmbComponent.SelectedValueChanged += new System.EventHandler(this.cmbComponent_SelectedValueChanged);
            // 
            // txtExpression
            // 
            resources.ApplyResources(this.txtExpression, "txtExpression");
            this.txtExpression.BackColor = System.Drawing.SystemColors.Window;
            this.txtExpression.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtExpression, resources.GetString("txtExpression.Error"));
            this.txtExpression.Format = null;
            this.errProvider.SetIconAlignment(this.txtExpression, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtExpression.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtExpression, ((int)(resources.GetObject("txtExpression.IconPadding"))));
            this.txtExpression.isAllowNegative = false;
            this.txtExpression.isAllowSpecialChar = false;
            this.txtExpression.isNumbersOnly = false;
            this.txtExpression.isNumeric = false;
            this.txtExpression.isTouchable = false;
            this.txtExpression.Name = "txtExpression";
            this.txtExpression.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExpression.Click += new System.EventHandler(this.txtExpression_Click);
            // 
            // grpExpression
            // 
            resources.ApplyResources(this.grpExpression, "grpExpression");
            this.grpExpression.BackColor = System.Drawing.Color.Transparent;
            this.grpExpression.Controls.Add(this.txtExpression);
            this.errProvider.SetError(this.grpExpression, resources.GetString("grpExpression.Error"));
            this.errProvider.SetIconAlignment(this.grpExpression, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpExpression.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpExpression, ((int)(resources.GetObject("grpExpression.IconPadding"))));
            this.grpExpression.Name = "grpExpression";
            this.grpExpression.TabStop = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.GrpComponents);
            this.pnlMain.Controls.Add(this.grpExpression);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.AllowMultiSelect = false;
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // ExpressionBuilderView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "ExpressionBuilderView";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.ExpressionBuilderView_atOkClick);
            this.atCancelClick += new atACCFramework.BaseClasses.CancelClickEventHandler(this.ExpressionBuilderView_atCancelClick);
            this.Load += new System.EventHandler(this.ExpressionBuilderView_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.GrpComponents.ResumeLayout(false);
            this.grpExpression.ResumeLayout(false);
            this.grpExpression.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGroupBox GrpComponents;
        private atACCFramework.UserControls.ComboBoxExt cmbComponent;
        public atACCFramework.UserControls.TextBoxExt txtExpression;
        private atACCFramework.UserControls.atGroupBox grpExpression;
        private System.Windows.Forms.ListBox lstComponet;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
    }
}