using System;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

public static class Fft
{
	internal class iydNIPRxQOjGiLcrwgJwdNreAbxzA
	{
		public double cExnnluoyglsnjYNQkWELsCHdcpy;

		public double PegnxlsUVAUlOHivIgMPKNpYcFlD;

		public iydNIPRxQOjGiLcrwgJwdNreAbxzA GOVebdlTqfbryYkrhpQypDlwdNSw;

		public uint zDLqFRYnRyghLrlpnjQQyBHqyQay;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class kmYVbpccolkLszyTamaJqSjQBpmG
	{
		public static readonly kmYVbpccolkLszyTamaJqSjQBpmG _003C_003E9 = new kmYVbpccolkLszyTamaJqSjQBpmG();

		public static Func<Complex, double> _003C_003E9__3_0;

		public static Func<Complex, double> _003C_003E9__3_1;

		internal double MBnGrAGrkVQZtfaKFSvejoDxjmYz(Complex complex_0)
		{
			return complex_0.Real;
		}

		internal double QheZGGaQJuDdfBKWdlBKxkBRdoEDb(Complex complex_0)
		{
			return complex_0.Imaginary;
		}
	}

	internal static uint yciqRXskAYDJgtocsJUoRGomFIpw;

	internal static uint bdaiYjiVlmjauidyDZfTNOCfRMwwB;

	internal static iydNIPRxQOjGiLcrwgJwdNreAbxzA[] JndfIMHkgozKnjJVNpNXpbOZHAlJA;

	public static Complex[] tKuRKKxuLKriLHqlkjUiipUgKOBeb(Complex[] complex_0)
	{
		Complex[] array = new Complex[complex_0.Length];
		LqqAFpPmCvbgPeTnxjztuAvZLoWIb((uint)complex_0.Length);
		double[] array2 = complex_0.Select((Complex complex) => complex.Real).ToArray();
		double[] array3 = complex_0.Select((Complex complex) => complex.Imaginary).ToArray();
		yNGywxgWlhAZaPRESpGAKFGGTJDv(array2, array3);
		for (int num = 0; num < array2.Length; num++)
		{
			array[num] = new Complex(array2[num], array3[num]);
		}
		return array;
	}

	internal static void LqqAFpPmCvbgPeTnxjztuAvZLoWIb(uint uint_0)
	{
		yciqRXskAYDJgtocsJUoRGomFIpw = (uint)smethod_0((double)uint_0, 2.0);
		bdaiYjiVlmjauidyDZfTNOCfRMwwB = (uint)(1 << (int)yciqRXskAYDJgtocsJUoRGomFIpw);
		JndfIMHkgozKnjJVNpNXpbOZHAlJA = new iydNIPRxQOjGiLcrwgJwdNreAbxzA[bdaiYjiVlmjauidyDZfTNOCfRMwwB];
		for (uint num = 0u; num < bdaiYjiVlmjauidyDZfTNOCfRMwwB; num++)
		{
			JndfIMHkgozKnjJVNpNXpbOZHAlJA[num] = new iydNIPRxQOjGiLcrwgJwdNreAbxzA();
		}
		for (uint num2 = 0u; num2 < bdaiYjiVlmjauidyDZfTNOCfRMwwB - 1; num2++)
		{
			JndfIMHkgozKnjJVNpNXpbOZHAlJA[num2].GOVebdlTqfbryYkrhpQypDlwdNSw = JndfIMHkgozKnjJVNpNXpbOZHAlJA[num2 + 1];
		}
		for (uint num3 = 0u; num3 < bdaiYjiVlmjauidyDZfTNOCfRMwwB; num3++)
		{
			JndfIMHkgozKnjJVNpNXpbOZHAlJA[num3].zDLqFRYnRyghLrlpnjQQyBHqyQay = vDUcAPKakPQqAtngpOdMCOBhFqHPb(num3, yciqRXskAYDJgtocsJUoRGomFIpw);
		}
	}

	internal static void yNGywxgWlhAZaPRESpGAKFGGTJDv(double[] double_0, double[] double_1, bool bool_0 = false)
	{
		uint num = bdaiYjiVlmjauidyDZfTNOCfRMwwB >> 1;
		uint num2 = bdaiYjiVlmjauidyDZfTNOCfRMwwB >> 1;
		uint num3 = bdaiYjiVlmjauidyDZfTNOCfRMwwB;
		uint num4 = 1u;
		iydNIPRxQOjGiLcrwgJwdNreAbxzA iydNIPRxQOjGiLcrwgJwdNreAbxzA = JndfIMHkgozKnjJVNpNXpbOZHAlJA[0];
		uint num5 = 0u;
		double num6 = (bool_0 ? (1.0 / (double)bdaiYjiVlmjauidyDZfTNOCfRMwwB) : 1.0);
		while (iydNIPRxQOjGiLcrwgJwdNreAbxzA != null)
		{
			iydNIPRxQOjGiLcrwgJwdNreAbxzA.cExnnluoyglsnjYNQkWELsCHdcpy = num6 * double_0[num5];
			iydNIPRxQOjGiLcrwgJwdNreAbxzA.PegnxlsUVAUlOHivIgMPKNpYcFlD = num6 * double_1[num5];
			iydNIPRxQOjGiLcrwgJwdNreAbxzA = iydNIPRxQOjGiLcrwgJwdNreAbxzA.GOVebdlTqfbryYkrhpQypDlwdNSw;
			num5++;
		}
		for (uint num7 = 0u; num7 < yciqRXskAYDJgtocsJUoRGomFIpw; num7++)
		{
			double num8 = (double)num4 * 2.0 * Math.PI / (double)bdaiYjiVlmjauidyDZfTNOCfRMwwB;
			if (!bool_0)
			{
				num8 *= -1.0;
			}
			double num9 = smethod_1(num8);
			double num10 = smethod_2(num8);
			for (uint num11 = 0u; num11 < bdaiYjiVlmjauidyDZfTNOCfRMwwB; num11 += num3)
			{
				iydNIPRxQOjGiLcrwgJwdNreAbxzA iydNIPRxQOjGiLcrwgJwdNreAbxzA2 = JndfIMHkgozKnjJVNpNXpbOZHAlJA[num11];
				iydNIPRxQOjGiLcrwgJwdNreAbxzA iydNIPRxQOjGiLcrwgJwdNreAbxzA3 = JndfIMHkgozKnjJVNpNXpbOZHAlJA[num11 + num2];
				double num12 = 1.0;
				double num13 = 0.0;
				for (uint num14 = 0u; num14 < num; num14++)
				{
					double cExnnluoyglsnjYNQkWELsCHdcpy = iydNIPRxQOjGiLcrwgJwdNreAbxzA2.cExnnluoyglsnjYNQkWELsCHdcpy;
					double pegnxlsUVAUlOHivIgMPKNpYcFlD = iydNIPRxQOjGiLcrwgJwdNreAbxzA2.PegnxlsUVAUlOHivIgMPKNpYcFlD;
					double cExnnluoyglsnjYNQkWELsCHdcpy2 = iydNIPRxQOjGiLcrwgJwdNreAbxzA3.cExnnluoyglsnjYNQkWELsCHdcpy;
					double pegnxlsUVAUlOHivIgMPKNpYcFlD2 = iydNIPRxQOjGiLcrwgJwdNreAbxzA3.PegnxlsUVAUlOHivIgMPKNpYcFlD;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA2.cExnnluoyglsnjYNQkWELsCHdcpy = cExnnluoyglsnjYNQkWELsCHdcpy + cExnnluoyglsnjYNQkWELsCHdcpy2;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA2.PegnxlsUVAUlOHivIgMPKNpYcFlD = pegnxlsUVAUlOHivIgMPKNpYcFlD + pegnxlsUVAUlOHivIgMPKNpYcFlD2;
					cExnnluoyglsnjYNQkWELsCHdcpy2 = cExnnluoyglsnjYNQkWELsCHdcpy - cExnnluoyglsnjYNQkWELsCHdcpy2;
					pegnxlsUVAUlOHivIgMPKNpYcFlD2 = pegnxlsUVAUlOHivIgMPKNpYcFlD - pegnxlsUVAUlOHivIgMPKNpYcFlD2;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA3.cExnnluoyglsnjYNQkWELsCHdcpy = cExnnluoyglsnjYNQkWELsCHdcpy2 * num12 - pegnxlsUVAUlOHivIgMPKNpYcFlD2 * num13;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA3.PegnxlsUVAUlOHivIgMPKNpYcFlD = cExnnluoyglsnjYNQkWELsCHdcpy2 * num13 + pegnxlsUVAUlOHivIgMPKNpYcFlD2 * num12;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA2 = iydNIPRxQOjGiLcrwgJwdNreAbxzA2.GOVebdlTqfbryYkrhpQypDlwdNSw;
					iydNIPRxQOjGiLcrwgJwdNreAbxzA3 = iydNIPRxQOjGiLcrwgJwdNreAbxzA3.GOVebdlTqfbryYkrhpQypDlwdNSw;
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
		for (iydNIPRxQOjGiLcrwgJwdNreAbxzA = JndfIMHkgozKnjJVNpNXpbOZHAlJA[0]; iydNIPRxQOjGiLcrwgJwdNreAbxzA != null; iydNIPRxQOjGiLcrwgJwdNreAbxzA = iydNIPRxQOjGiLcrwgJwdNreAbxzA.GOVebdlTqfbryYkrhpQypDlwdNSw)
		{
			uint zDLqFRYnRyghLrlpnjQQyBHqyQay = iydNIPRxQOjGiLcrwgJwdNreAbxzA.zDLqFRYnRyghLrlpnjQQyBHqyQay;
			double_0[zDLqFRYnRyghLrlpnjQQyBHqyQay] = iydNIPRxQOjGiLcrwgJwdNreAbxzA.cExnnluoyglsnjYNQkWELsCHdcpy;
			double_1[zDLqFRYnRyghLrlpnjQQyBHqyQay] = iydNIPRxQOjGiLcrwgJwdNreAbxzA.PegnxlsUVAUlOHivIgMPKNpYcFlD;
		}
	}

	internal static uint vDUcAPKakPQqAtngpOdMCOBhFqHPb(uint uint_0, uint uint_1)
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

	internal static double smethod_0(double double_0, double double_1)
	{
		return Math.Log(double_0, double_1);
	}

	internal static double smethod_1(double double_0)
	{
		return Math.Cos(double_0);
	}

	internal static double smethod_2(double double_0)
	{
		return Math.Sin(double_0);
	}
}

