using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DataSeries
{
	[CompilerGenerated]
	private double frequency;

	[CompilerGenerated]
	private List<DataItem> items;

	public double Frequency
	{
		[CompilerGenerated]
		get
		{
			return frequency;
		}
		[CompilerGenerated]
		set
		{
			frequency = value;
		}
	}

	public List<DataItem> Items
	{
		[CompilerGenerated]
		get
		{
			return items;
		}
		[CompilerGenerated]
		set
		{
			items = value;
		}
	}

	public DataSeries()
	{
		Items = new List<DataItem>();
	}
}
