using System;
using System.Collections.Generic;

public static class MBJstmXrYPXxwwHGYlLstAqYBtv
{
	public static gUYvSizAvgXLpsujXfOFDQpIeOGDA[] HoQuAXikgCorsrLYIxiLcSvMwAwL()
	{
		int num = 1;
		List<gUYvSizAvgXLpsujXfOFDQpIeOGDA> list = new List<gUYvSizAvgXLpsujXfOFDQpIeOGDA>();
		while ((double)num < 20000000.0)
		{
			list.Add(new gUYvSizAvgXLpsujXfOFDQpIeOGDA(CCYxfiQNNdfrowXOkyWBZWAfAyGu(num, 3, 0, bool_0: true, "Hz", bool_1: true), num));
			list.Add(new gUYvSizAvgXLpsujXfOFDQpIeOGDA(CCYxfiQNNdfrowXOkyWBZWAfAyGu(2 * num, 3, 0, bool_0: true, "Hz", bool_1: true), 2 * num));
			if ((double)num < 10000000.0)
			{
				list.Add(new gUYvSizAvgXLpsujXfOFDQpIeOGDA(CCYxfiQNNdfrowXOkyWBZWAfAyGu(5 * num, 3, 0, bool_0: true, "Hz", bool_1: true), 5 * num));
			}
			num *= 10;
		}
		return list.ToArray();
	}

	public static bool SSUBwFdISHXwydOpwFZwBXhxNTTL(string string_0, out double double_0)
	{
		int i;
		for (i = 0; i < smethod_0(string_0) && (((smethod_1(string_0, i) < 'a') | (smethod_1(string_0, i) > 'z')) & ((smethod_1(string_0, i) < 'A') | (smethod_1(string_0, i) > 'Z'))); i++)
		{
		}
		double_0 = 0.0;
		if (double.TryParse(smethod_2(string_0, 0, i), out double_0))
		{
			if (i < smethod_0(string_0))
			{
				switch (smethod_1(string_0, i))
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

	public static string CCYxfiQNNdfrowXOkyWBZWAfAyGu(double double_0, int int_0, int int_1, bool bool_0, string string_0, bool bool_1)
	{
		string string_1;
		return smethod_3(CCYxfiQNNdfrowXOkyWBZWAfAyGu(out string_1, double_0, int_0, int_1, bool_0, string_0, bool_1), bool_0 ? " " : string.Empty, string_1);
	}

	public static string CCYxfiQNNdfrowXOkyWBZWAfAyGu(out string string_0, double double_0, int int_0, int int_1, bool bool_0, string string_1, bool bool_1)
	{
		string_0 = string.Empty;
		double_0 = smethod_4(double_0, 15);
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
		if (smethod_5(double_0) >= 1.0)
		{
			if (smethod_5(double_0) < 1000000000000.0)
			{
				if (smethod_5(double_0) < 1000000000.0)
				{
					if (smethod_5(double_0) < 1000000.0)
					{
						if (smethod_5(double_0) >= 1000.0)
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
		else if (smethod_5(double_0) < 0.001)
		{
			if (smethod_5(double_0) < 1E-06)
			{
				if (smethod_5(double_0) < 1E-09)
				{
					if (smethod_5(double_0) >= 1E-12)
					{
						double_0 *= 1000000000000.0;
						string_0 = "p";
					}
					else if (smethod_5(double_0) >= 1E-15)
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
			text = smethod_3(text, ".", smethod_6('0', int_0));
		}
		string_0 = smethod_7(string_0, string_1);
		return double_0.ToString(text).PadLeft(int_1);
	}

	static int smethod_0(string string_0)
	{
		return string_0.Length;
	}

	static char smethod_1(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	static string smethod_2(string string_0, int int_0, int int_1)
	{
		return string_0.Substring(int_0, int_1);
	}

	static string smethod_3(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static double smethod_4(double double_0, int int_0)
	{
		return Math.Round(double_0, int_0);
	}

	static double smethod_5(double double_0)
	{
		return Math.Abs(double_0);
	}

	static string smethod_6(char char_0, int int_0)
	{
		return new string(char_0, int_0);
	}

	static string smethod_7(string string_0, string string_1)
	{
		return string_0 + string_1;
	}
}
