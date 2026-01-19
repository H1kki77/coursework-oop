using System;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
namespace interpolationUpdated
{
    public static class Graph
    {
        public static void SetupChart(Chart interpolationChart)
        {
            interpolationChart.Series.Clear();
            interpolationChart.Series.Add(new Series("Інтерполяція") { ChartType = SeriesChartType.Line });
            var chartArea = interpolationChart.ChartAreas[0];
            chartArea.AxisX.Minimum = 0;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisY.Interval = 1;
            //zoom
            chartArea.CursorX.IsUserEnabled = true;
            chartArea.CursorX.IsUserSelectionEnabled = true;
            chartArea.AxisX.ScaleView.Zoomable = true;
            chartArea.AxisX.ScrollBar.IsPositionedInside = true;

            chartArea.CursorY.IsUserEnabled = true;
            chartArea.CursorY.IsUserSelectionEnabled = true;
            chartArea.AxisY.ScaleView.Zoomable = true;
            chartArea.AxisY.ScrollBar.IsPositionedInside = true;
        }
        public static void DrawGraph(Chart interpolationChart, double[] X, double[] Y, double interpX, Polynomial poly)
        {
            interpolationChart.Series.Clear();
            var curve = new Series("Інтерполяція") { ChartType = SeriesChartType.Line };
            double minX = X.Min(), maxX = X.Max();
            double step = (maxX - minX) / 200;
            if (step < 0.01) step = 0.01;
            if (X.Length == 1)
            {
                minX = X[0] - 1;
                maxX = X[0] + 1;
                step = 0.01;
            }
            else if (minX == maxX)
            {
                minX = X[0] - 1;
                maxX = X[0] + 1;
                step = 0.01;
            }
            for (double x = minX - 0.5; x <= maxX + 0.5; x += step)
                curve.Points.AddXY(x, poly.Evaluate(x));
            interpolationChart.Series.Add(curve);
            var points = new Series("Точки") { ChartType = SeriesChartType.Point, MarkerSize = 7 };
            for (int i = 0; i < X.Length; i++)
                points.Points.AddXY(X[i], Y[i]);
            interpolationChart.Series.Add(points);
            var dot = new Series("Результат") { ChartType = SeriesChartType.Point, MarkerSize = 10, Color = System.Drawing.Color.Red };
            dot.Points.AddXY(interpX, poly.Evaluate(interpX));
            interpolationChart.Series.Add(dot);
            interpolationChart.ChartAreas[0].AxisX.Minimum = Math.Floor(minX) - 1;
            interpolationChart.ChartAreas[0].AxisX.Maximum = Math.Ceiling(maxX) + 1;
            interpolationChart.ChartAreas[0].AxisX.Interval = 1;
            interpolationChart.ChartAreas[0].AxisY.Interval = 1;
        }
    }
}