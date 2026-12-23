using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

public static class SweepMath
{
	public static double[] GenerateSinusoid(int sampleCount, double amplitude, double frequency, int sampleRate)
	{
		double[] samples = new double[sampleCount];
		for (int i = 0; i < sampleCount; i++)
		{
			samples[i] = amplitude * Math.Sin((Math.PI * 2.0 * frequency * (double)i / (double)sampleRate));
		}
		return samples;
	}

	public static double[] ApplyHannWindow(double[] samples)
	{
		double[] windowedSamples = new double[samples.Length];
		for (int i = 0; i < samples.Length; i++)
		{
			double window = 0.5 * (1.0 - Math.Cos((Math.PI * 2.0 * (double)i / (double)(samples.Length - 1))));
			windowedSamples[i] = window * samples[i];
		}
		return windowedSamples;
	}

	public static double[] ComputeSpectrum(double[] samples, bool applyWindow = true)
	{
		Complex[] complexSamples = new Complex[samples.Length];
		if (applyWindow)
		{
			samples = ApplyHannWindow(samples);
		}
		for (int i = 0; i < complexSamples.Length; i++)
		{
			complexSamples[i] = new Complex(samples[i], 0.0);
		}
		Complex[] spectrum = Fft.Transform(complexSamples);
		double[] magnitudes = new double[complexSamples.Length / 2];
		for (int j = 0; j < magnitudes.Length; j++)
		{
			magnitudes[j] = spectrum[j].Magnitude / (double)magnitudes.Length;
		}
		return magnitudes;
	}

	public static double ComputeNoiseMetric(double[] samples)
	{
		double offset = ((IEnumerable<double>)samples).Average();
		double[] centered = samples.Select((double sample) => sample -= offset).ToArray();
		double positiveEnergy = 0.0;
		double negativeEnergy = 0.0;
		int positiveCount = 0;
		int negativeCount = 0;
		for (int index = 0; index < centered.Length; index++)
		{
			if (centered[index] <= 0.0)
			{
				if (centered[index] < 0.0)
				{
					negativeEnergy += Math.Pow(centered[index], 2.0);
					negativeCount++;
				}
			}
			else
			{
				positiveEnergy += Math.Pow(centered[index], 2.0);
				positiveCount++;
			}
		}
		negativeEnergy /= (double)negativeCount;
		positiveEnergy /= (double)positiveCount;
		return (Math.Sqrt(positiveEnergy) + Math.Sqrt(negativeEnergy)) / 2.0;
	}
}
