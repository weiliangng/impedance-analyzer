using System.Drawing;

public class ChartPoint
{
	public string Unit { get; set; }

	public double MinValue { get; set; }

	public double MaxValue { get; set; }

	public bool IsLogarithmic { get; set; }

	public bool ShowGridLines { get; set; }

	public Color Color { get; set; }

	public bool DrawOnLeftAxis { get; set; }

	public bool UseMetricPrefix { get; set; }

	public int DivisionCount { get; set; }

	public bool PlotNegative { get; set; }
}
