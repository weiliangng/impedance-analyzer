using System;

public class MeasurementCompletedEventArgs : EventArgs
{
	public DataSeries Series { get; private set; }

	public MeasurementCompletedEventArgs(DataSeries series)
	{
		Series = series;
	}
}
