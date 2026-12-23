using System;
using System.Collections.Generic;

public static class UnitFormatter
{
	public static UnitOption[] GetFrequencyUnits()
	{
		int num = 1;
		List<UnitOption> list = new List<UnitOption>();
		while ((double)num < 20000000.0)
		{
			list.Add(new UnitOption(FormatValue(num, 3, 0, bool_0: true, "Hz", bool_1: true), num));
			list.Add(new UnitOption(FormatValue(2 * num, 3, 0, bool_0: true, "Hz", bool_1: true), 2 * num));
			if ((double)num < 10000000.0)
			{
				list.Add(new UnitOption(FormatValue(5 * num, 3, 0, bool_0: true, "Hz", bool_1: true), 5 * num));
			}
			num *= 10;
		}
		return list.ToArray();
	}

	public static bool TryParseFrequency(string string_0, out double double_0)
	{
		int i;
		for (i = 0; i < GetLength(string_0) && (((GetCharAt(string_0, i) < 'a') | (GetCharAt(string_0, i) > 'z')) & ((GetCharAt(string_0, i) < 'A') | (GetCharAt(string_0, i) > 'Z'))); i++)
		{
		}
		double_0 = 0.0;
		if (double.TryParse(Substring2(string_0, 0, i), out double_0))
		{
			if (i < GetLength(string_0))
			{
				switch (GetCharAt(string_0, i))
				{
				case 'u':
					double_0 *= 1E-06;
					break;
				case 'm':
					double_0 *= 0.001;
					break;
				case 'n':
					double_0 *= 1E-09;
					break;
				case 'p':
					double_0 *= 1E-12;
					break;
				case 'G':
				case 'g':
					double_0 *= 1000000000.0;
					break;
				case 'K':
				case 'k':
					double_0 *= 1000.0;
					break;
				case 'M':
					double_0 *= 1000000.0;
					break;
				}
			}
			return true;
		}
		return false;
	}

	public static string FormatValue(double double_0, int int_0, int int_1, bool bool_0, string string_0, bool bool_1)
	{
		string string_1;
		return ConcatStrings(FormatValue(out string_1, double_0, int_0, int_1, bool_0, string_0, bool_1), bool_0 ? " " : string.Empty, string_1);
	}

	public static string FormatValue(out string string_0, double double_0, int int_0, int int_1, bool bool_0, string string_1, bool bool_1)
	{
		string_0 = string.Empty;
		double_0 = Round2(double_0, 15);
		string text = "0";
		if (!bool_1)
		{
			if (int_0 > 0)
			{
				text = text + "." + new string('0', int_0);
			}
			string_0 = string_1;
			if (string_1 == "%")
			{
				return double_0.ToString().PadLeft(int_1);
			}
			return double_0.ToString(text).PadLeft(int_1);
		}
		if (Abs2(double_0) >= 1.0)
		{
			if (Abs2(double_0) < 1000000000000.0)
			{
				if (Abs2(double_0) < 1000000000.0)
				{
					if (Abs2(double_0) < 1000000.0)
					{
						if (Abs2(double_0) >= 1000.0)
						{
							double_0 /= 1000.0;
							string_0 = "k";
						}
					}
					else
					{
						double_0 /= 1000000.0;
						string_0 = "M";
					}
				}
				else
				{
					double_0 /= 1000000000.0;
					string_0 = "G";
				}
			}
			else
			{
				double_0 /= 1000000000000.0;
				string_0 = "T";
			}
		}
		else if (Abs2(double_0) < 0.001)
		{
			if (Abs2(double_0) < 1E-06)
			{
				if (Abs2(double_0) < 1E-09)
				{
					if (Abs2(double_0) >= 1E-12)
					{
						double_0 *= 1000000000000.0;
						string_0 = "p";
					}
					else if (Abs2(double_0) >= 1E-15)
					{
						double_0 *= 1000000000000000.0;
						string_0 = "f";
					}
				}
				else
				{
					double_0 *= 1000000000.0;
					string_0 = "n";
				}
			}
			else
			{
				double_0 *= 1000000.0;
				string_0 = "u";
			}
		}
		else
		{
			double_0 *= 1000.0;
			string_0 = "m";
		}
		if (int_0 > 0)
		{
			text = ConcatStrings(text, ".", CreateString('0', int_0));
		}
		string_0 = ConcatStrings2(string_0, string_1);
		return double_0.ToString(text).PadLeft(int_1);
	}

	internal static int GetLength(string string_0)
	{
		return string_0.Length;
	}

	internal static char GetCharAt(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	internal static string Substring2(string string_0, int int_0, int int_1)
	{
		return string_0.Substring(int_0, int_1);
	}

	internal static string ConcatStrings(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static double Round2(double double_0, int int_0)
	{
		return Math.Round(double_0, int_0);
	}

	internal static double Abs2(double double_0)
	{
		return Math.Abs(double_0);
	}

	internal static string CreateString(char char_0, int int_0)
	{
		return new string(char_0, int_0);
	}

	internal static string ConcatStrings2(string string_0, string string_1)
	{
		return string_0 + string_1;
	}
}
