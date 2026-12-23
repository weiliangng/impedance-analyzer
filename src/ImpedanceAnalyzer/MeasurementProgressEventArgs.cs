using System;
using System.Runtime.CompilerServices;

public class MeasurementProgressEventArgs : EventArgs
{
	[CompilerGenerated]
	private double frequency;

	public double Frequency
	{
		[CompilerGenerated]
		get
		{
			return frequency;
		}
		[CompilerGenerated]
		private set
		{
			frequency = value;
		}
	}

	public MeasurementProgressEventArgs(double frequency)
	{
		Frequency = frequency;
	}
}
