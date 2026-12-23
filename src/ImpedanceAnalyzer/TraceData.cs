using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public class TraceData
{
	private string identity;

	public Dictionary<double, double> Points { get; set; }

	public bool UseMetricPrefix { get; set; }

	public int DivisionCount { get; set; }

	public float LineWidth { get; set; }

	public string Unit { get; set; }

	public bool IsLogarithmic { get; set; }

	public bool DrawOnLeftAxis { get; set; }

	public bool ShowGridLines { get; set; }

	public Color Color { get; set; }

	public Color OverrideColor { get; set; }

	public double MinScale { get; set; }

	public double MaxScale { get; set; }

	public bool AutoMinScale { get; set; }

	public bool AutoMaxScale { get; set; }

	public bool PlotNegative { get; set; }

	public double MinFrequency
	{
		get
		{
			if (!((Points != null) & (Points.Count > 0)))
			{
				return 0.0;
			}
			return Points.Keys.Min();
		}
	}

	public double MaxFrequency
	{
		get
		{
			if (!((Points != null) & (Points.Count > 0)))
			{
				return 0.0;
			}
			return Points.Keys.Max();
		}
	}

	public double MinValue
	{
		get
		{
			if (!((Points != null) & (Points.Count > 0)))
			{
				return 0.0;
			}
			return Points.Values.Min();
		}
	}

	public double MaxValue
	{
		get
		{
			if (!((Points != null) & (Points.Count > 0)))
			{
				return 0.0;
			}
			return Points.Values.Max();
		}
	}

	public TraceData(string traceIdentity)
	{
		Points = new Dictionary<double, double>();
		Unit = string.Empty;
		IsLogarithmic = false;
		DrawOnLeftAxis = false;
		ShowGridLines = true;
		Color = Color.Blue;
		AutoMinScale = true;
		AutoMaxScale = true;
		MinScale = 0.0;
		MaxScale = 1.0;
		identity = traceIdentity;
		LineWidth = 3f;
		UseMetricPrefix = true;
		DivisionCount = 8;
		PlotNegative = true;
	}

	public double GetMinValueInRange(double minFrequency, double maxFrequency)
	{
		if (Points != null && Points.Count != 0)
		{
			IEnumerable<KeyValuePair<double, double>> aboveMinimum = Points.Where((KeyValuePair<double, double> point) => point.Key >= minFrequency);
			if (aboveMinimum.Count() == 0)
			{
				return 0.0;
			}
			IEnumerable<KeyValuePair<double, double>> inRange = aboveMinimum.Where((KeyValuePair<double, double> point) => point.Key <= maxFrequency);
			if (inRange.Count() == 0)
			{
				return 0.0;
			}
			return inRange.ToDictionary((KeyValuePair<double, double> point) => point.Key, (KeyValuePair<double, double> point) => point.Value).Values.Min();
		}
		return 0.0;
	}

	public double GetMaxValueInRange(double minFrequency, double maxFrequency)
	{
		if (Points != null && Points.Count != 0)
		{
			IEnumerable<KeyValuePair<double, double>> aboveMinimum = Points.Where((KeyValuePair<double, double> point) => point.Key >= minFrequency);
			if (aboveMinimum.Count() == 0)
			{
				return 0.0;
			}
			IEnumerable<KeyValuePair<double, double>> inRange = aboveMinimum.Where((KeyValuePair<double, double> point) => point.Key <= maxFrequency);
			if (inRange.Count() != 0)
			{
				return inRange.ToDictionary((KeyValuePair<double, double> point) => point.Key, (KeyValuePair<double, double> point) => point.Value).Values.Max();
			}
			return 0.0;
		}
		return 0.0;
	}

	public void AddSeriesData(DataSeries series)
	{
		IEnumerator<DataItem> itemEnumerator = series.Items.Where((DataItem dataItem) => (dataItem.Identity == identity)).GetEnumerator();
		try
		{
			while (itemEnumerator.MoveNext())
			{
				DataItem currentItem = itemEnumerator.Current;
				Unit = currentItem.Unit;
				if (!Points.ContainsKey(currentItem.Frequency))
				{
					Points.Add(currentItem.Frequency, currentItem.Value);
				}
				else
				{
					Points[currentItem.Frequency] = currentItem.Value;
				}
			}
		}
		finally
		{
			if (itemEnumerator != null)
			{
				itemEnumerator.Dispose();
			}
		}
	}

	public void AddDataPoint(DataSeries series)
	{
		DataItem matchingItem = series.Items.Where((DataItem dataItem) => (dataItem.Identity == identity)).FirstOrDefault();
		if (Points.ContainsKey(matchingItem.Frequency))
		{
			Points[matchingItem.Frequency] = matchingItem.Value;
		}
		else
		{
			Points.Add(matchingItem.Frequency, matchingItem.Value);
		}
		Unit = matchingItem.Unit;
	}

	public TraceData CloneTraceData()
	{
		TraceData clone = new TraceData(identity)
		{
			AutoMaxScale = AutoMaxScale,
			AutoMinScale = AutoMinScale,
			identity = identity,
			DrawOnLeftAxis = DrawOnLeftAxis,
			Color = Color,
			OverrideColor = OverrideColor,
			IsLogarithmic = IsLogarithmic,
			MaxScale = MaxScale,
			MinScale = MinScale,
			ShowGridLines = ShowGridLines,
			LineWidth = LineWidth,
			Unit = Unit,
			UseMetricPrefix = UseMetricPrefix,
			DivisionCount = DivisionCount,
			PlotNegative = PlotNegative
		};
		foreach (KeyValuePair<double, double> point in Points)
		{
			clone.Points.Add(point.Key, point.Value);
		}
		return clone;
	}
}
