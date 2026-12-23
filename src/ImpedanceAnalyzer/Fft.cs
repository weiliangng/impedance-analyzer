using System;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

public static class Fft
{
	internal class FftNode
	{
		public double Real;

		public double Imaginary;

		public FftNode Next;

		public uint ReversedIndex;
	}

	internal static uint stageCount;

	internal static uint fftSize;

	internal static FftNode[] nodes;

	public static Complex[] Transform(Complex[] input)
	{
		Complex[] output = new Complex[input.Length];
		InitializeTables((uint)input.Length);
		double[] real = input.Select((Complex complex) => complex.Real).ToArray();
		double[] imaginary = input.Select((Complex complex) => complex.Imaginary).ToArray();
		ComputeFft(real, imaginary);
		for (int index = 0; index < real.Length; index++)
		{
			output[index] = new Complex(real[index], imaginary[index]);
		}
		return output;
	}

	internal static void InitializeTables(uint size)
	{
		stageCount = (uint)Math.Log(((double)size), 2.0);
		fftSize = (uint)(1 << (int)stageCount);
		nodes = new FftNode[fftSize];
		for (uint nodeIndex = 0u; nodeIndex < fftSize; nodeIndex++)
		{
			nodes[nodeIndex] = new FftNode();
		}
		for (uint linkIndex = 0u; linkIndex < fftSize - 1; linkIndex++)
		{
			nodes[linkIndex].Next = nodes[linkIndex + 1];
		}
		for (uint index = 0u; index < fftSize; index++)
		{
			nodes[index].ReversedIndex = ReverseBits(index, stageCount);
		}
	}

	internal static void ComputeFft(double[] real, double[] imaginary, bool inverse = false)
	{
		uint halfSize = fftSize >> 1;
		uint secondHalfOffset = fftSize >> 1;
		uint blockSize = fftSize;
		uint twiddleStep = 1u;
		FftNode node = nodes[0];
		uint sampleIndex = 0u;
		double scale = (inverse ? (1.0 / (double)fftSize) : 1.0);
		while (node != null)
		{
			node.Real = scale * real[sampleIndex];
			node.Imaginary = scale * imaginary[sampleIndex];
			node = node.Next;
			sampleIndex++;
		}
		for (uint stage = 0u; stage < stageCount; stage++)
		{
			double angle = (double)twiddleStep * 2.0 * Math.PI / (double)fftSize;
			if (!inverse)
			{
				angle *= -1.0;
			}
			double cosAngle = Math.Cos(angle);
			double sinAngle = Math.Sin(angle);
			for (uint blockIndex = 0u; blockIndex < fftSize; blockIndex += blockSize)
			{
				FftNode evenNode = nodes[blockIndex];
				FftNode oddNode = nodes[blockIndex + secondHalfOffset];
				double twiddleReal = 1.0;
				double twiddleImaginary = 0.0;
				for (uint butterflyIndex = 0u; butterflyIndex < halfSize; butterflyIndex++)
				{
					double evenReal = evenNode.Real;
					double evenImaginary = evenNode.Imaginary;
					double oddReal = oddNode.Real;
					double oddImaginary = oddNode.Imaginary;
					evenNode.Real = evenReal + oddReal;
					evenNode.Imaginary = evenImaginary + oddImaginary;
					oddReal = evenReal - oddReal;
					oddImaginary = evenImaginary - oddImaginary;
					oddNode.Real = oddReal * twiddleReal - oddImaginary * twiddleImaginary;
					oddNode.Imaginary = oddReal * twiddleImaginary + oddImaginary * twiddleReal;
					evenNode = evenNode.Next;
					oddNode = oddNode.Next;
					double previousTwiddleReal = twiddleReal;
					twiddleReal = twiddleReal * cosAngle - twiddleImaginary * sinAngle;
					twiddleImaginary = previousTwiddleReal * sinAngle + twiddleImaginary * cosAngle;
				}
			}
			halfSize >>= 1;
			secondHalfOffset >>= 1;
			blockSize >>= 1;
			twiddleStep <<= 1;
		}
		for (node = nodes[0]; node != null; node = node.Next)
		{
			uint targetIndex = node.ReversedIndex;
			real[targetIndex] = node.Real;
			imaginary[targetIndex] = node.Imaginary;
		}
	}

	internal static uint ReverseBits(uint value, uint bitCount)
	{
		uint result = 0u;
		for (uint index = 0u; index < bitCount; index++)
		{
			result <<= 1;
			result |= value & 1;
			value >>= 1;
		}
		return result;
	}
}

