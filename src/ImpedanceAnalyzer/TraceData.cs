using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;

public class TraceData
{
	[CompilerGenerated]
	private sealed class FrequencyRangeFilter
	{
		public double minFrequency;

		public double maxFrequency;

		internal bool IsAboveMinFrequency(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Key >= minFrequency;
		}

		internal bool IsBelowMaxFrequency(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Key <= maxFrequency;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class PairAccessorClosure
	{
		public static readonly PairAccessorClosure _003C_003E9 = new PairAccessorClosure();

		public static Func<KeyValuePair<double, double>, double> _003C_003E9__68_2;

		public static Func<KeyValuePair<double, double>, double> _003C_003E9__68_3;

		public static Func<KeyValuePair<double, double>, double> _003C_003E9__71_2;

		public static Func<KeyValuePair<double, double>, double> _003C_003E9__71_3;

		internal double GetKey(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}

		internal double GetValue(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Value;
		}

		internal double GetKey2(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}

		internal double GetValue2(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Value;
		}
	}

	[CompilerGenerated]
	private sealed class FrequencyRangeFilter2
	{
		public double minFrequency;

		public double maxFrequency;

		internal bool IsAboveMinFrequency2(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Key >= minFrequency;
		}

		internal bool IsBelowMaxFrequency2(KeyValuePair<double, double> keyValuePair_0)
		{
			return keyValuePair_0.Key <= maxFrequency;
		}
	}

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

	public TraceData(string string_0)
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
		identity = string_0;
		LineWidth = 3f;
		UseMetricPrefix = true;
		DivisionCount = 8;
		PlotNegative = true;
	}

	public double GetMinValueInRange(double double_0, double double_1)
	{
		if (Points != null && Points.Count != 0)
		{
			IEnumerable<KeyValuePair<double, double>> source = Points.Where((KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Key >= double_0);
			if (source.Count() == 0)
			{
				return 0.0;
			}
			IEnumerable<KeyValuePair<double, double>> source2 = source.Where((KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Key <= double_1);
			if (source2.Count() == 0)
			{
				return 0.0;
			}
			return ((IEnumerable<double>)source2.ToDictionary((KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Value).Values).Min();
		}
		return 0.0;
	}

	public double GetMaxValueInRange(double double_0, double double_1)
	{
		if (Points != null && Points.Count != 0)
		{
			IEnumerable<KeyValuePair<double, double>> source = Points.Where((KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Key >= double_0);
			if (source.Count() == 0)
			{
				return 0.0;
			}
			IEnumerable<KeyValuePair<double, double>> source2 = source.Where((KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Key <= double_1);
			if (source2.Count() != 0)
			{
				return ((IEnumerable<double>)source2.ToDictionary((KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<double, double> keyValuePair_0) => keyValuePair_0.Value).Values).Max();
			}
			return 0.0;
		}
		return 0.0;
	}

	public void AddSeriesData(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == identity)).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				DataItem current = enumerator.Current;
				Unit = current.Unit;
				if (!Points.ContainsKey(current.Frequency))
				{
					Points.Add(current.Frequency, current.Value);
				}
				else
				{
					Points[current.Frequency] = current.Value;
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public void AddDataPoint(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == identity)).FirstOrDefault();
		if (Points.ContainsKey(aaSxhnEtShaKErJkhuzEQsgTyVOe.Frequency))
		{
			Points[aaSxhnEtShaKErJkhuzEQsgTyVOe.Frequency] = aaSxhnEtShaKErJkhuzEQsgTyVOe.Value;
		}
		else
		{
			Points.Add(aaSxhnEtShaKErJkhuzEQsgTyVOe.Frequency, aaSxhnEtShaKErJkhuzEQsgTyVOe.Value);
		}
		Unit = aaSxhnEtShaKErJkhuzEQsgTyVOe.Unit;
	}

	public TraceData CloneTraceData()
	{
		TraceData hiZTGOLZCgbEACHYUqiIsjyUJUsf = new TraceData(identity)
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
		foreach (KeyValuePair<double, double> item in Points)
		{
			hiZTGOLZCgbEACHYUqiIsjyUJUsf.Points.Add(item.Key, item.Value);
		}
		return hiZTGOLZCgbEACHYUqiIsjyUJUsf;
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
