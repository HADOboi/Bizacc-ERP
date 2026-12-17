namespace atACC.ADM.Tools
{
	partial class GraphView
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
			if(disposing && (components != null))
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GraphView));
            this.tabControl = new atACCFramework.UserControls.atTabControl();
            this.tabGraph1 = new System.Windows.Forms.TabPage();
            this.atGraph1 = new atACC.ADM.Tools.atGraphIncomeExpense();
            this.tabGraph2 = new System.Windows.Forms.TabPage();
            this.atGraph2 = new atACC.ADM.Tools.atGraphAccountGroupBalance();
            this.tabGraph3 = new System.Windows.Forms.TabPage();
            this.atGraph3 = new atACC.ADM.Tools.atGraphPurchase();
            this.tabGraph4 = new System.Windows.Forms.TabPage();
            this.atGraph4 = new atACC.ADM.Tools.atGraphSales();
            this.tabGraph5 = new System.Windows.Forms.TabPage();
            this.atGraph5 = new atACC.ADM.Tools.atGraphProductGroupSales();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHdr = new System.Windows.Forms.Panel();
            this.printDoc = new System.Drawing.Printing.PrintDocument();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chk3DView = new atACCFramework.UserControls.atCheckBox();
            this.cmbChartType = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new atACCFramework.UserControls.atLabel();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.btnPrint = new atACCFramework.UserControls.atButton();
            this.tabControl.SuspendLayout();
            this.tabGraph1.SuspendLayout();
            this.tabGraph2.SuspendLayout();
            this.tabGraph3.SuspendLayout();
            this.tabGraph4.SuspendLayout();
            this.tabGraph5.SuspendLayout();
            this.pnlHdr.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            resources.ApplyResources(this.tabControl, "tabControl");
            this.tabControl.Controls.Add(this.tabGraph1);
            this.tabControl.Controls.Add(this.tabGraph2);
            this.tabControl.Controls.Add(this.tabGraph3);
            this.tabControl.Controls.Add(this.tabGraph4);
            this.tabControl.Controls.Add(this.tabGraph5);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabGraph1
            // 
            resources.ApplyResources(this.tabGraph1, "tabGraph1");
            this.tabGraph1.BackColor = System.Drawing.SystemColors.Window;
            this.tabGraph1.Controls.Add(this.atGraph1);
            this.tabGraph1.Name = "tabGraph1";
            // 
            // atGraph1
            // 
            resources.ApplyResources(this.atGraph1, "atGraph1");
            this.atGraph1.Name = "atGraph1";
            // 
            // tabGraph2
            // 
            resources.ApplyResources(this.tabGraph2, "tabGraph2");
            this.tabGraph2.BackColor = System.Drawing.SystemColors.Window;
            this.tabGraph2.Controls.Add(this.atGraph2);
            this.tabGraph2.Name = "tabGraph2";
            // 
            // atGraph2
            // 
            resources.ApplyResources(this.atGraph2, "atGraph2");
            this.atGraph2.Name = "atGraph2";
            // 
            // tabGraph3
            // 
            resources.ApplyResources(this.tabGraph3, "tabGraph3");
            this.tabGraph3.BackColor = System.Drawing.SystemColors.Window;
            this.tabGraph3.Controls.Add(this.atGraph3);
            this.tabGraph3.Name = "tabGraph3";
            // 
            // atGraph3
            // 
            resources.ApplyResources(this.atGraph3, "atGraph3");
            this.atGraph3.Name = "atGraph3";
            // 
            // tabGraph4
            // 
            resources.ApplyResources(this.tabGraph4, "tabGraph4");
            this.tabGraph4.BackColor = System.Drawing.SystemColors.Window;
            this.tabGraph4.Controls.Add(this.atGraph4);
            this.tabGraph4.Name = "tabGraph4";
            // 
            // atGraph4
            // 
            resources.ApplyResources(this.atGraph4, "atGraph4");
            this.atGraph4.Name = "atGraph4";
            // 
            // tabGraph5
            // 
            resources.ApplyResources(this.tabGraph5, "tabGraph5");
            this.tabGraph5.BackColor = System.Drawing.SystemColors.Window;
            this.tabGraph5.Controls.Add(this.atGraph5);
            this.tabGraph5.Name = "tabGraph5";
            // 
            // atGraph5
            // 
            resources.ApplyResources(this.atGraph5, "atGraph5");
            this.atGraph5.Name = "atGraph5";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlHdr
            // 
            resources.ApplyResources(this.pnlHdr, "pnlHdr");
            this.pnlHdr.Controls.Add(this.btnClose);
            this.pnlHdr.Controls.Add(this.lblHeading);
            this.pnlHdr.Name = "pnlHdr";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.chk3DView);
            this.panel1.Controls.Add(this.cmbChartType);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Name = "panel1";
            // 
            // chk3DView
            // 
            resources.ApplyResources(this.chk3DView, "chk3DView");
            this.chk3DView.Name = "chk3DView";
            this.chk3DView.UseVisualStyleBackColor = true;
            this.chk3DView.CheckedChanged += new System.EventHandler(this.chk3DView_CheckedChanged);
            // 
            // cmbChartType
            // 
            resources.ApplyResources(this.cmbChartType, "cmbChartType");
            this.cmbChartType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbChartType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbChartType.DropDownHeight = 300;
            this.cmbChartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChartType.FormattingEnabled = true;
            this.cmbChartType.Name = "cmbChartType";
            this.cmbChartType.SelectedValueChanged += new System.EventHandler(this.cmbChartType_SelectedValueChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            this.label1.RequiredField = false;
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // GraphView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.pnlHdr);
            this.Controls.Add(this.tabControl);
            this.Name = "GraphView";
            this.Load += new System.EventHandler(this.GraphView_Load);
            this.tabControl.ResumeLayout(false);
            this.tabGraph1.ResumeLayout(false);
            this.tabGraph2.ResumeLayout(false);
            this.tabGraph3.ResumeLayout(false);
            this.tabGraph4.ResumeLayout(false);
            this.tabGraph5.ResumeLayout(false);
            this.pnlHdr.ResumeLayout(false);
            this.pnlHdr.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private atACCFramework.UserControls.atTabControl tabControl;
		private System.Windows.Forms.TabPage tabGraph1;
		private System.Windows.Forms.TabPage tabGraph2;
		private System.Windows.Forms.TabPage tabGraph3;
		private System.Windows.Forms.TabPage tabGraph4;
		private System.Windows.Forms.TabPage tabGraph5;
		private atGraphIncomeExpense atGraph1;
		private atGraphAccountGroupBalance atGraph2;
		private atGraphPurchase atGraph3;
		private atGraphSales atGraph4;
		private atGraphProductGroupSales atGraph5;
		private atACCFramework.UserControls.atLabel lblHeading;
		private System.Windows.Forms.Button btnClose;
		private System.Windows.Forms.Panel pnlHdr;
		private atACCFramework.UserControls.atButton btnPrint;
		private System.Drawing.Printing.PrintDocument printDoc;
		private System.Windows.Forms.Panel panel1;
		private atACCFramework.UserControls.ComboBoxExt cmbChartType;
		private atACCFramework.UserControls.atLabel label1;
		private System.Windows.Forms.PrintDialog printDialog1;
		private atACCFramework.UserControls.atCheckBox chk3DView;
	}
}