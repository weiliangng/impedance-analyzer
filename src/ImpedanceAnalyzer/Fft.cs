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

	[Serializable]
	[CompilerGenerated]
	private sealed class FftProjectionClosure
	{
		public static readonly FftProjectionClosure _003C_003E9 = new FftProjectionClosure();

		public static Func<Complex, double> _003C_003E9__3_0;

		public static Func<Complex, double> _003C_003E9__3_1;

		internal double GetRealPart(Complex complex_0)
		{
			return complex_0.Real;
		}

		internal double GetImaginaryPart(Complex complex_0)
		{
			return complex_0.Imaginary;
		}
	}

	internal static uint stageCount;

	internal static uint fftSize;

	internal static FftNode[] nodes;

	public static Complex[] Transform(Complex[] complex_0)
	{
		Complex[] array = new Complex[complex_0.Length];
		InitializeTables((uint)complex_0.Length);
		double[] array2 = complex_0.Select((Complex complex) => complex.Real).ToArray();
		double[] array3 = complex_0.Select((Complex complex) => complex.Imaginary).ToArray();
		ComputeFft(array2, array3);
		for (int num = 0; num < array2.Length; num++)
		{
			array[num] = new Complex(array2[num], array3[num]);
		}
		return array;
	}

	internal static void InitializeTables(uint uint_0)
	{
		stageCount = (uint)Math.Log(((double)uint_0), 2.0);
		fftSize = (uint)(1 << (int)stageCount);
		nodes = new FftNode[fftSize];
		for (uint num = 0u; num < fftSize; num++)
		{
			nodes[num] = new FftNode();
		}
		for (uint num2 = 0u; num2 < fftSize - 1; num2++)
		{
			nodes[num2].Next = nodes[num2 + 1];
		}
		for (uint num3 = 0u; num3 < fftSize; num3++)
		{
			nodes[num3].ReversedIndex = ReverseBits(num3, stageCount);
		}
	}

	internal static void ComputeFft(double[] double_0, double[] double_1, bool bool_0 = false)
	{
		uint num = fftSize >> 1;
		uint num2 = fftSize >> 1;
		uint num3 = fftSize;
		uint num4 = 1u;
		FftNode FftNode = nodes[0];
		uint num5 = 0u;
		double num6 = (bool_0 ? (1.0 / (double)fftSize) : 1.0);
		while (FftNode != null)
		{
			FftNode.Real = num6 * double_0[num5];
			FftNode.Imaginary = num6 * double_1[num5];
			FftNode = FftNode.Next;
			num5++;
		}
		for (uint num7 = 0u; num7 < stageCount; num7++)
		{
			double num8 = (double)num4 * 2.0 * Math.PI / (double)fftSize;
			if (!bool_0)
			{
				num8 *= -1.0;
			}
			double num9 = Math.Cos(num8);
			double num10 = Math.Sin(num8);
			for (uint num11 = 0u; num11 < fftSize; num11 += num3)
			{
				FftNode iydNIPRxQOjGiLcrwgJwdNreAbxzA2 = nodes[num11];
				FftNode iydNIPRxQOjGiLcrwgJwdNreAbxzA3 = nodes[num11 + num2];
				double num12 = 1.0;
				double num13 = 0.0;
				for (uint num14 = 0u; num14 < num; num14++)
				{
					double Real = iydNIPRxQOjGiLcrwgJwdNreAbxzA2.Real;
					double pegnxlsUVAUlOHivIgMPKNpYcFlD = iydNIPRxQOjGiLcrwgJwdNreAbxzA2.Imaginary;
					double cExnnluoyglsnjYNQkWELsCHdcpy2 = iydNIPRxQOjGiLcrwgJwdNreAbxzA3.Real;
					double pegnxlsUVAUlOHivIgMPKNpYcFlD2 = iydNIPRxQOjGiLcrwgJwdNreAbxzA3.Imaginary;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA2.Real = Real + cExnnluoyglsnjYNQkWELsCHdcpy2;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA2.Imaginary = pegnxlsUVAUlOHivIgMPKNpYcFlD + pegnxlsUVAUlOHivIgMPKNpYcFlD2;
					cExnnluoyglsnjYNQkWELsCHdcpy2 = Real - cExnnluoyglsnjYNQkWELsCHdcpy2;
					pegnxlsUVAUlOHivIgMPKNpYcFlD2 = pegnxlsUVAUlOHivIgMPKNpYcFlD - pegnxlsUVAUlOHivIgMPKNpYcFlD2;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA3.Real = cExnnluoyglsnjYNQkWELsCHdcpy2 * num12 - pegnxlsUVAUlOHivIgMPKNpYcFlD2 * num13;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA3.Imaginary = cExnnluoyglsnjYNQkWELsCHdcpy2 * num13 + pegnxlsUVAUlOHivIgMPKNpYcFlD2 * num12;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA2 = iydNIPRxQOjGiLcrwgJwdNreAbxzA2.Next;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA3 = iydNIPRxQOjGiLcrwgJwdNreAbxzA3.Next;
					double num15 = num12;
					num12 = num12 * num9 - num13 * num10;
					num13 = num15 * num10 + num13 * num9;
				}
			}
			num >>= 1;
			num2 >>= 1;
			num3 >>= 1;
			num4 <<= 1;
		}
		for (FftNode = nodes[0]; FftNode != null; FftNode = FftNode.Next)
		{
			uint ReversedIndex = FftNode.ReversedIndex;
			double_0[ReversedIndex] = FftNode.Real;
			double_1[ReversedIndex] = FftNode.Imaginary;
		}
	}

	internal static uint ReverseBits(uint uint_0, uint uint_1)
	{
		uint num = 0u;
		for (uint num2 = 0u; num2 < uint_1; num2++)
		{
			num <<= 1;
			num |= uint_0 & 1;
			uint_0 >>= 1;
		}
		return num;
	}
}

