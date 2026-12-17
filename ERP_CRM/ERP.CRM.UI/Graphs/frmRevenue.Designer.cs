namespace atACC.CRM.UI.Graphs
{
    partial class frmRevenue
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRevenue));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chrRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTitle = new atACCFramework.UserControls.atLabel();
            this.lblDownArrowEmployee = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblDownArrowPeriods = new atACCFramework.UserControls.atLabel();
            this.lblPeriods = new atACCFramework.UserControls.atLabel();
            this.cmbPeriods = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.chrRevenue)).BeginInit();
            this.SuspendLayout();
            // 
            // chrRevenue
            // 
            resources.ApplyResources(this.chrRevenue, "chrRevenue");
            chartArea2.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea2.AxisX.IsLabelAutoFit = false;
            chartArea2.AxisX.MajorGrid.Enabled = false;
            chartArea2.AxisX2.MajorGrid.Enabled = false;
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea2.AxisY2.MajorGrid.Enabled = false;
            chartArea2.Name = "ChartArea1";
            this.chrRevenue.ChartAreas.Add(chartArea2);
            legend2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend1";
            this.chrRevenue.Legends.Add(legend2);
            this.chrRevenue.Name = "chrRevenue";
            this.chrRevenue.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series4.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.DiagonalRight;
            series4.BackHatchStyle = System.Windows.Forms.DataVisualization.Charting.ChartHatchStyle.Percent40;
            series4.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            series4.ChartArea = "ChartArea1";
            series4.CustomProperties = "DrawingStyle=Cylinder, EmptyPointValue=Zero";
            series4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series4.Legend = "Legend1";
            series4.MarkerBorderWidth = 10;
            series4.MarkerSize = 10;
            series4.Name = "Sales";
            series4.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            series4.ToolTip = "#VAL{N}";
            series5.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
            series5.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            series5.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.CustomProperties = "DrawingStyle=Cylinder, EmptyPointValue=Zero";
            series5.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series5.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            series5.Legend = "Legend1";
            series5.Name = "Warranty Renewal";
            series5.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            series5.ToolTip = "#VAL{N}";
            series6.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            series6.ChartArea = "ChartArea1";
            series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series6.Legend = "Legend1";
            series6.Name = "Support";
            series6.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.chrRevenue.Series.Add(series4);
            this.chrRevenue.Series.Add(series5);
            this.chrRevenue.Series.Add(series6);
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RequiredField = false;
            // 
            // lblDownArrowEmployee
            // 
            resources.ApplyResources(this.lblDownArrowEmployee, "lblDownArrowEmployee");
            this.lblDownArrowEmployee.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowEmployee.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowEmployee.Name = "lblDownArrowEmployee";
            this.lblDownArrowEmployee.RequiredField = false;
            this.lblDownArrowEmployee.Click += new System.EventHandler(this.lblDownArrowEmployee_Click);
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployee.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblDownArrowPeriods
            // 
            resources.ApplyResources(this.lblDownArrowPeriods, "lblDownArrowPeriods");
            this.lblDownArrowPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowPeriods.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowPeriods.Name = "lblDownArrowPeriods";
            this.lblDownArrowPeriods.RequiredField = false;
            this.lblDownArrowPeriods.Click += new System.EventHandler(this.lblDownArrowPeriods_Click);
            // 
            // lblPeriods
            // 
            resources.ApplyResources(this.lblPeriods, "lblPeriods");
            this.lblPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblPeriods.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblPeriods.Name = "lblPeriods";
            this.lblPeriods.RequiredField = false;
            // 
            // cmbPeriods
            // 
            resources.ApplyResources(this.cmbPeriods, "cmbPeriods");
            this.cmbPeriods.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriods.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriods.DropDownHeight = 300;
            this.cmbPeriods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriods.FormattingEnabled = true;
            this.cmbPeriods.Name = "cmbPeriods";
            this.cmbPeriods.SelectedIndexChanged += new System.EventHandler(this.cmbPeriods_SelectedIndexChanged);
            this.cmbPeriods.SelectedValueChanged += new System.EventHandler(this.cmbPeriods_SelectedValueChanged);
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.SelectedIndexChanged += new System.EventHandler(this.cmbEmployee_SelectedIndexChanged);
            this.cmbEmployee.SelectedValueChanged += new System.EventHandler(this.cmbEmployee_SelectedValueChanged);
            // 
            // frmRevenue
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblDownArrowEmployee);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblDownArrowPeriods);
            this.Controls.Add(this.lblPeriods);
            this.Controls.Add(this.cmbPeriods);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.chrRevenue);
            this.Name = "frmRevenue";
            this.Load += new System.EventHandler(this.frmRevenue_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chrRevenue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chrRevenue;
        private atACCFramework.UserControls.atLabel lblTitle;
        private atACCFramework.UserControls.atLabel lblDownArrowEmployee;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblDownArrowPeriods;
        private atACCFramework.UserControls.atLabel lblPeriods;
        private atACCFramework.UserControls.ComboBoxExt cmbPeriods;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
    }
}
