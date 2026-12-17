namespace atACC.ADM.Tools
{
    partial class GraphFastMovingItems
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.atgradPanel = new atACCFramework.UserControls.atGradientPanel();
            this.lblCap = new System.Windows.Forms.Label();
            this.chFastMoving = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cmbSalesman = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new atACCFramework.UserControls.atLabel();
            this.cmbPeriods = new atACCFramework.UserControls.ComboBoxExt();
            this.atgradPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chFastMoving)).BeginInit();
            this.SuspendLayout();
            // 
            // atgradPanel
            // 
            this.atgradPanel.AllowMultiSelect = false;
            this.atgradPanel.Angle = 110F;
            this.atgradPanel.BackColor = System.Drawing.Color.SteelBlue;
            this.atgradPanel.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(145)))), ((int)(((byte)(235)))));
            this.atgradPanel.Controls.Add(this.lblCap);
            this.atgradPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.atgradPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.atgradPanel.Location = new System.Drawing.Point(0, 0);
            this.atgradPanel.Name = "atgradPanel";
            this.atgradPanel.Selected = false;
            this.atgradPanel.Size = new System.Drawing.Size(400, 27);
            this.atgradPanel.TabIndex = 32;
            this.atgradPanel.TextAdjestmentHeight = 0;
            this.atgradPanel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atgradPanel.TopColor = System.Drawing.Color.LightSkyBlue;
            // 
            // lblCap
            // 
            this.lblCap.BackColor = System.Drawing.Color.Transparent;
            this.lblCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblCap.ForeColor = System.Drawing.Color.White;
            this.lblCap.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCap.Location = new System.Drawing.Point(4, 4);
            this.lblCap.Name = "lblCap";
            this.lblCap.Size = new System.Drawing.Size(393, 24);
            this.lblCap.TabIndex = 29;
            this.lblCap.Text = "Fast Moving Items";
            // 
            // chFastMoving
            // 
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.IsMarginVisible = false;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.LineColor = System.Drawing.Color.DarkGray;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.MajorGrid.Interval = 0D;
            chartArea1.AxisX.MajorGrid.IntervalOffset = 0D;
            chartArea1.AxisX.MajorGrid.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX.MajorGrid.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisX.MajorTickMark.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisX.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.LineColor = System.Drawing.Color.DarkGray;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.AxisY.MajorTickMark.LineColor = System.Drawing.Color.WhiteSmoke;
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.BackColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            chartArea1.Position.Auto = false;
            chartArea1.Position.Height = 85F;
            chartArea1.Position.Width = 100F;
            chartArea1.Position.Y = 15F;
            this.chFastMoving.ChartAreas.Add(chartArea1);
            this.chFastMoving.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.BackColor = System.Drawing.Color.Transparent;
            legend1.DockedToChartArea = "ChartArea1";
            legend1.Enabled = false;
            legend1.IsTextAutoFit = false;
            legend1.LegendStyle = System.Windows.Forms.DataVisualization.Charting.LegendStyle.Column;
            legend1.Name = "Legend1";
            legend1.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chFastMoving.Legends.Add(legend1);
            this.chFastMoving.Location = new System.Drawing.Point(0, 27);
            this.chFastMoving.Name = "chFastMoving";
            this.chFastMoving.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Legend = "Legend1";
            series1.Name = "FastMoving";
            this.chFastMoving.Series.Add(series1);
            this.chFastMoving.Size = new System.Drawing.Size(400, 273);
            this.chFastMoving.TabIndex = 33;
            this.chFastMoving.Text = "Fast Moving Item";
            // 
            // cmbSalesman
            // 
            this.cmbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesman.DropDownHeight = 300;
            this.cmbSalesman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalesman.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSalesman.Font = new System.Drawing.Font("Open Sans", 8.25F);
            this.cmbSalesman.FormattingEnabled = true;
            this.cmbSalesman.IntegralHeight = false;
            this.cmbSalesman.Location = new System.Drawing.Point(257, 33);
            this.cmbSalesman.Name = "cmbSalesman";
            this.cmbSalesman.Size = new System.Drawing.Size(113, 23);
            this.cmbSalesman.TabIndex = 36;
            this.cmbSalesman.SelectedValueChanged += new System.EventHandler(this.cmbSalesman_SelectedValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Editable = false;
            this.label1.Edited = false;
            this.label1.Font = new System.Drawing.Font("Open Sans", 8.25F);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(196, 37);
            this.label1.Name = "label1";
            this.label1.RequiredField = false;
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.TabIndex = 35;
            this.label1.Text = "Salesman : ";
            // 
            // cmbPeriods
            // 
            this.cmbPeriods.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriods.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriods.DropDownHeight = 300;
            this.cmbPeriods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriods.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPeriods.Font = new System.Drawing.Font("Open Sans", 8.25F);
            this.cmbPeriods.FormattingEnabled = true;
            this.cmbPeriods.IntegralHeight = false;
            this.cmbPeriods.Location = new System.Drawing.Point(8, 33);
            this.cmbPeriods.Name = "cmbPeriods";
            this.cmbPeriods.Size = new System.Drawing.Size(150, 23);
            this.cmbPeriods.TabIndex = 34;
            this.cmbPeriods.SelectedValueChanged += new System.EventHandler(this.cmbPeriods_SelectedValueChanged);
            // 
            // GraphFastMovingItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmbSalesman);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbPeriods);
            this.Controls.Add(this.chFastMoving);
            this.Controls.Add(this.atgradPanel);
            this.Name = "GraphFastMovingItems";
            this.Size = new System.Drawing.Size(400, 300);
            this.atgradPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chFastMoving)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel atgradPanel;
        public System.Windows.Forms.Label lblCap;
        private System.Windows.Forms.DataVisualization.Charting.Chart chFastMoving;
        public atACCFramework.UserControls.ComboBoxExt cmbSalesman;
        private atACCFramework.UserControls.atLabel label1;
        private atACCFramework.UserControls.ComboBoxExt cmbPeriods;
    }
}
