using System;

public class MeasurementProgressEventArgs : EventArgs
{
	public double Frequency { get; private set; }

	public MeasurementProgressEventArgs(double frequency)
	{
		Frequency = frequency;
	}
}
