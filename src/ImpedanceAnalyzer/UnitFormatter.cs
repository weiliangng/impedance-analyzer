using System;
using System.Collections.Generic;

public static class UnitFormatter
{
	public static UnitOption[] GetFrequencyUnits()
	{
		int frequency = 1;
		List<UnitOption> options = new List<UnitOption>();
		while ((double)frequency < 20000000.0)
		{
			options.Add(new UnitOption(FormatValue(frequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true), frequency));
			options.Add(new UnitOption(FormatValue(2 * frequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true), 2 * frequency));
			if ((double)frequency < 10000000.0)
			{
				options.Add(new UnitOption(FormatValue(5 * frequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true), 5 * frequency));
			}
			frequency *= 10;
		}
		return options.ToArray();
	}

	public static bool TryParseFrequency(string text, out double value)
	{
		int suffixIndex;
		for (suffixIndex = 0; suffixIndex < text.Length && (((text[suffixIndex] < 'a') | (text[suffixIndex] > 'z')) & ((text[suffixIndex] < 'A') | (text[suffixIndex] > 'Z'))); suffixIndex++)
		{
		}
		value = 0.0;
		if (double.TryParse(text.Substring(0, suffixIndex), out value))
		{
			if (suffixIndex < text.Length)
			{
				switch (text[suffixIndex])
				{
				case 'u':
					value *= 1E-06;
					break;
				case 'm':
					value *= 0.001;
					break;
				case 'n':
					value *= 1E-09;
					break;
				case 'p':
					value *= 1E-12;
					break;
				case 'G':
				case 'g':
					value *= 1000000000.0;
					break;
				case 'K':
				case 'k':
					value *= 1000.0;
					break;
				case 'M':
					value *= 1000000.0;
					break;
				}
			}
			return true;
		}
		return false;
	}

	public static string FormatValue(double value, int decimalPlaces, int width, bool addSpaceBeforeUnit, string unit, bool useMetricPrefix)
	{
		string formattedUnit;
		return (FormatValue(out formattedUnit, value, decimalPlaces, width, addSpaceBeforeUnit, unit, useMetricPrefix) + (addSpaceBeforeUnit ? " " : string.Empty) + formattedUnit);
	}

	public static string FormatValue(out string formattedUnit, double value, int decimalPlaces, int width, bool addSpaceBeforeUnit, string unit, bool useMetricPrefix)
	{
		formattedUnit = string.Empty;
		value = Math.Round(value, 15);
		string numberFormat = "0";
		if (!useMetricPrefix)
		{
			if (decimalPlaces > 0)
			{
				numberFormat = numberFormat + "." + new string('0', decimalPlaces);
			}
			formattedUnit = unit;
			if (unit == "%")
			{
				return value.ToString().PadLeft(width);
			}
			return value.ToString(numberFormat).PadLeft(width);
		}
		if (Math.Abs(value) >= 1.0)
		{
			if (Math.Abs(value) < 1000000000000.0)
			{
				if (Math.Abs(value) < 1000000000.0)
				{
					if (Math.Abs(value) < 1000000.0)
					{
						if (Math.Abs(value) >= 1000.0)
						{
							value /= 1000.0;
							formattedUnit = "k";
						}
					}
					else
					{
						value /= 1000000.0;
						formattedUnit = "M";
					}
				}
				else
				{
					value /= 1000000000.0;
					formattedUnit = "G";
				}
			}
			else
			{
				value /= 1000000000000.0;
				formattedUnit = "T";
			}
		}
		else if (Math.Abs(value) < 0.001)
		{
			if (Math.Abs(value) < 1E-06)
			{
				if (Math.Abs(value) < 1E-09)
				{
					if (Math.Abs(value) >= 1E-12)
					{
						value *= 1000000000000.0;
						formattedUnit = "p";
					}
					else if (Math.Abs(value) >= 1E-15)
					{
						value *= 1000000000000000.0;
						formattedUnit = "f";
					}
				}
				else
				{
					value *= 1000000000.0;
					formattedUnit = "n";
				}
			}
			else
			{
				value *= 1000000.0;
				formattedUnit = "u";
			}
		}
		else
		{
			value *= 1000.0;
			formattedUnit = "m";
		}
		if (decimalPlaces > 0)
		{
			numberFormat = (numberFormat + "." + new string('0', decimalPlaces));
		}
		formattedUnit = (formattedUnit + unit);
		return value.ToString(numberFormat).PadLeft(width);
	}
}
