using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;

public class TraceData
{
	private string identity;

	[CompilerGenerated]
	private Dictionary<double, double> points;

	[CompilerGenerated]
	private bool useMetricPrefix;

	[CompilerGenerated]
	private int divisionCount;

	[CompilerGenerated]
	private float lineWidth;

	[CompilerGenerated]
	private string unit;

	[CompilerGenerated]
	private bool isLogarithmic;

	[CompilerGenerated]
	private bool drawOnLeftAxis;

	[CompilerGenerated]
	private bool showGridLines;

	[CompilerGenerated]
	private Color color;

	[CompilerGenerated]
	private Color overrideColor;

	[CompilerGenerated]
	private double minScale;

	[CompilerGenerated]
	private double maxScale;

	[CompilerGenerated]
	private bool autoMinScale;

	[CompilerGenerated]
	private bool autoMaxScale;

	[CompilerGenerated]
	private bool plotNegative;

	public Dictionary<double, double> Points
	{
		[CompilerGenerated]
		get
		{
			return points;
		}
		[CompilerGenerated]
		set
		{
			points = value;
		}
	}

	public bool UseMetricPrefix
	{
		[CompilerGenerated]
		get
		{
			return useMetricPrefix;
		}
		[CompilerGenerated]
		set
		{
			useMetricPrefix = value;
		}
	}

	public int DivisionCount
	{
		[CompilerGenerated]
		get
		{
			return divisionCount;
		}
		[CompilerGenerated]
		set
		{
			divisionCount = value;
		}
	}

	public float LineWidth
	{
		[CompilerGenerated]
		get
		{
			return lineWidth;
		}
		[CompilerGenerated]
		set
		{
			lineWidth = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return unit;
		}
		[CompilerGenerated]
		set
		{
			unit = value;
		}
	}

	public bool IsLogarithmic
	{
		[CompilerGenerated]
		get
		{
			return isLogarithmic;
		}
		[CompilerGenerated]
		set
		{
			isLogarithmic = value;
		}
	}

	public bool DrawOnLeftAxis
	{
		[CompilerGenerated]
		get
		{
			return drawOnLeftAxis;
		}
		[CompilerGenerated]
		set
		{
			drawOnLeftAxis = value;
		}
	}

	public bool ShowGridLines
	{
		[CompilerGenerated]
		get
		{
			return showGridLines;
		}
		[CompilerGenerated]
		set
		{
			showGridLines = value;
		}
	}

	public Color Color
	{
		[CompilerGenerated]
		get
		{
			return color;
		}
		[CompilerGenerated]
		set
		{
			color = value;
		}
	}

	public Color OverrideColor
	{
		[CompilerGenerated]
		get
		{
			return overrideColor;
		}
		[CompilerGenerated]
		set
		{
			overrideColor = value;
		}
	}

	public double MinScale
	{
		[CompilerGenerated]
		get
		{
			return minScale;
		}
		[CompilerGenerated]
		set
		{
			minScale = value;
		}
	}

	public double MaxScale
	{
		[CompilerGenerated]
		get
		{
			return maxScale;
		}
		[CompilerGenerated]
		set
		{
			maxScale = value;
		}
	}

	public bool AutoMinScale
	{
		[CompilerGenerated]
		get
		{
			return autoMinScale;
		}
		[CompilerGenerated]
		set
		{
			autoMinScale = value;
		}
	}

	public bool AutoMaxScale
	{
		[CompilerGenerated]
		get
		{
			return autoMaxScale;
		}
		[CompilerGenerated]
		set
		{
			autoMaxScale = value;
		}
	}

	public bool PlotNegative
	{
		[CompilerGenerated]
		get
		{
			return plotNegative;
		}
		[CompilerGenerated]
		set
		{
			plotNegative = value;
		}
	}

	public double MinFrequency
	{
		get
		{
			if (!((Points != null) & (Points.Count > 0)))
			{
				return 0.0;
			}
			return ((IEnumerable<double>)Points.Keys).Min();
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
			return ((IEnumerable<double>)Points.Keys).Max();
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
			return ((IEnumerable<double>)Points.Values).Min();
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
			return ((IEnumerable<double>)Points.Values).Max();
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
			return ((IEnumerable<double>)inRange.ToDictionary((KeyValuePair<double, double> point) => point.Key, (KeyValuePair<double, double> point) => point.Value).Values).Min();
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
				return ((IEnumerable<double>)inRange.ToDictionary((KeyValuePair<double, double> point) => point.Key, (KeyValuePair<double, double> point) => point.Value).Values).Max();
			}
			return 0.0;
		}
		return 0.0;
	}

	public void AddSeriesData(DataSeries series)
	{
		IEnumerator<DataItem> itemEnumerator = series.Items.Where((DataItem item) => (item.Identity == identity)).GetEnumerator();
		try
		{
			while (((IEnumerator)itemEnumerator).MoveNext())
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
				((IDisposable)itemEnumerator).Dispose();
			}
		}
	}

	public void AddDataPoint(DataSeries series)
	{
		DataItem matchingItem = series.Items.Where((DataItem item) => (item.Identity == identity)).FirstOrDefault();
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

	[CompilerGenerated]
	private bool IsMatchingItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == identity);
	}

	[CompilerGenerated]
	private bool IsMatchingItem2(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == identity);
	}
}
