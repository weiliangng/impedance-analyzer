using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

public static class tKherAanICOQQLmwCHtAusgCAJrcb
{
	[CompilerGenerated]
	private sealed class DeFEzaaxwIfbKeyMwIMsKGpeOIkd
	{
		public double NTfGNffeBNEHvwvtFCVVBfumXMXbb;

		internal double CWrfILsUsVosscdaKpwDEhAPcOTX(double double_0)
		{
			return double_0 -= NTfGNffeBNEHvwvtFCVVBfumXMXbb;
		}
	}

	public static double[] aqRPsVGHkwWecQtqACPKFNoyftAkA(int int_0, double double_0, double double_1, int int_1)
	{
		double[] array = new double[int_0];
		for (int i = 0; i < int_0; i++)
		{
			array[i] = double_0 * smethod_0(Math.PI * 2.0 * double_1 * (double)i / (double)int_1);
		}
		return array;
	}

	public static double[] oiaIMDdALAoZXQSaUjWBffdMMFeh(double[] double_0)
	{
		double[] array = new double[double_0.Length];
		for (int i = 0; i < double_0.Length; i++)
		{
			double num = 0.5 * (1.0 - smethod_1(Math.PI * 2.0 * (double)i / (double)(double_0.Length - 1)));
			array[i] = num * double_0[i];
		}
		return array;
	}

	public static double[] OjmPgFigztzVdHFaiPcbSGvqsuHd(double[] double_0, bool bool_0 = true)
	{
		Complex[] array = new Complex[double_0.Length];
		if (bool_0)
		{
			double_0 = oiaIMDdALAoZXQSaUjWBffdMMFeh(double_0);
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Complex(double_0[i], 0.0);
		}
		Complex[] array2 = dJLsazervkobPmlQbygVxDHsIJae.tKuRKKxuLKriLHqlkjUiipUgKOBeb(array);
		double[] array3 = new double[array.Length / 2];
		for (int j = 0; j < array3.Length; j++)
		{
			array3[j] = array2[j].Magnitude / (double)array3.Length;
		}
		return array3;
	}

	public static double ZtiqnmlWvJEkkDvwdmJnBPwwkuOo(double[] double_0)
	{
		double NTfGNffeBNEHvwvtFCVVBfumXMXbb = smethod_2((IEnumerable<double>)double_0);
		double[] array = double_0.Select((double num6) => num6 -= NTfGNffeBNEHvwvtFCVVBfumXMXbb).ToArray();
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		int num4 = 0;
		for (int num5 = 0; num5 < array.Length; num5++)
		{
			if (array[num5] <= 0.0)
			{
				if (array[num5] < 0.0)
				{
					num2 += smethod_3(array[num5], 2.0);
					num4++;
				}
			}
			else
			{
				num += smethod_3(array[num5], 2.0);
				num3++;
			}
		}
		num2 /= (double)num4;
		num /= (double)num3;
		return (smethod_4(num) + smethod_4(num2)) / 2.0;
	}

	static double smethod_0(double double_0)
	{
		return Math.Sin(double_0);
	}

	static double smethod_1(double double_0)
	{
		return Math.Cos(double_0);
	}

	static double smethod_2(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Average();
	}

	static double smethod_3(double double_0, double double_1)
	{
		return Math.Pow(double_0, double_1);
	}

	static double smethod_4(double double_0)
	{
		return Math.Sqrt(double_0);
	}
}
