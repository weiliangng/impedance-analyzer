using System.Collections.Generic;

public class DataSeries
{
	public double Frequency { get; set; }

	public List<DataItem> Items { get; set; }

	public DataSeries()
	{
		Items = new List<DataItem>();
	}
}
