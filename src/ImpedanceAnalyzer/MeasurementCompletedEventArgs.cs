using System;
using System.Runtime.CompilerServices;

public class MeasurementCompletedEventArgs : EventArgs
{
	[CompilerGenerated]
	private DataSeries series;

	public DataSeries Series
	{
		[CompilerGenerated]
		get
		{
			return series;
		}
		[CompilerGenerated]
		private set
		{
			series = value;
		}
	}

	public MeasurementCompletedEventArgs(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		Series = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0;
	}
}
