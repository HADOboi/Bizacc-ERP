using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCORM;
using System.Windows.Forms.DataVisualization.Charting;

namespace atACC.ADM.Tools
{
	public partial class GraphView : FormBase
	{
		Image graphimage;
		public GraphView()
		{
			InitializeComponent();
			printDoc.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDoc_PrintPage);
		}

		void printDoc_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
		{
			e.Graphics.DrawImage(graphimage, 0, 0);
		}
		private void CaptureScreen(Control ctrl)
		{
			Graphics myGraphics = this.CreateGraphics();
			Size s = ctrl.Size;
			graphimage = new Bitmap(s.Width, s.Height, myGraphics);
			Graphics memoryGraphics = Graphics.FromImage(graphimage);
			Point formLoc = ctrl.PointToScreen(Point.Empty);
			memoryGraphics.CopyFromScreen(formLoc.X, formLoc.Y, 0, 0, s);
		}
		private void GraphView_Load(object sender, EventArgs e)
		{
			//PopulateChartTypeCombo();   May add later
			atGraph1.PopulateGraph();
			atGraph2.PopulateGraph();
			atGraph3.PopulateGraph();
			atGraph4.PopulateGraph();
			atGraph5.PopulateGraph();
			
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnPrint_Click(object sender, EventArgs e)
		{
			CaptureScreen(GetCurrentGraph().Parent);
			if(printDialog1.ShowDialog() == DialogResult.OK)
			{
				printDoc.PrinterSettings = printDialog1.PrinterSettings;
				printDoc.Print();
			}
		}
		private void PopulateChartTypeCombo()
		{
			List<MasterValue> chartTypes = new List<MasterValue>();
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Bar, Name = "Bar" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.StackedBar, Name = "StackedBar" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Column, Name = "Column" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Point, Name = "Point" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Line, Name = "Line" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Spline, Name = "Spline" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Pie, Name = "Pie" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Doughnut, Name = "Doughnut" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Area, Name = "Area" });
			chartTypes.Add(new MasterValue() { id = (int)SeriesChartType.Pyramid, Name = "Pyramid" });
			cmbChartType.DataSource = chartTypes;
			cmbChartType.DisplayMember = "Name";
			cmbChartType.ValueMember = "id";
		}
		private Chart GetCurrentGraph()
		{
			if(tabControl.SelectedTab == tabGraph1)
			{
				return atGraph1.ChartControl;
			}
			else if(tabControl.SelectedTab == tabGraph2)
			{
				return atGraph2.ChartControl;
			}
			else if(tabControl.SelectedTab == tabGraph3)
			{
				return atGraph3.ChartControl;
			}
			else if(tabControl.SelectedTab == tabGraph4)
			{
				return atGraph4.ChartControl;
			}
			else if(tabControl.SelectedTab == tabGraph5)
			{
				return atGraph5.ChartControl;
			}
			else
			{
				return null;
			}
		}

		private void cmbChartType_SelectedValueChanged(object sender, EventArgs e)
		{
			foreach(Series item in GetCurrentGraph().Series)
			{
				item.ChartType = (SeriesChartType)cmbChartType.SelectedValue;
			}
		}

		private void chk3DView_CheckedChanged(object sender, EventArgs e)
		{
			GetCurrentGraph().ChartAreas[0].Area3DStyle.Enable3D = chk3DView.Checked;
			GetCurrentGraph().ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
		}

		private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			chk3DView_CheckedChanged(null, null);
		}
	}
}
