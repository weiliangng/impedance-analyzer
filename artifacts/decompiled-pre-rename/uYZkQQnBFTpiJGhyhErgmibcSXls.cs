using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

internal static class uYZkQQnBFTpiJGhyhErgmibcSXls
{
	[CompilerGenerated]
	private sealed class QxGbZTfmXrnCmwHlQuhaIVLwjGiI
	{
		public string gSHmcUhvWgDnneZfFczYDDgcEaEJ;

		internal bool iEPYwIdouelxnEnLWMSmGJGSynsS(KeyValuePair<string, string> keyValuePair_0)
		{
			return smethod_0(keyValuePair_0.Value, gSHmcUhvWgDnneZfFczYDDgcEaEJ);
		}

		static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class rCFamPwoYYykOYTNQuMcpUqyri
	{
		public static readonly rCFamPwoYYykOYTNQuMcpUqyri _003C_003E9 = new rCFamPwoYYykOYTNQuMcpUqyri();

		public static Func<KeyValuePair<string, string>, string> _003C_003E9__2_1;

		internal string SpOSlxkijJIDskymAmOJcvxSPGHQ(KeyValuePair<string, string> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}
	}

	private static Dictionary<string, string> JKwcIhpFptCUYGQTRlLZfQdWHLrbb;

	static uYZkQQnBFTpiJGhyhErgmibcSXls()
	{
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb = new Dictionary<string, string>();
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("ImpedanceNoCal", "\u03a9");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("Frequency", "Hz");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("Impedance", "\u03a9");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("Phase", "\u00b0");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("SeriesResistance", "\u03a9");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("SeriesReactance", "\u03a9");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("SeriesInductance", "H");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("SeriesCapacitance", "F");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("QSeriesInductance", string.Empty);
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("DissipationFactor", string.Empty);
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("ParallelResistance", "\u03a9");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("ParallelConductance", "S");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("ParallelSusceptance", "S");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("ParallelInductance", "H");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("ParallelCapacitance", "F");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("RefVoltagePeakPeak", "Vpp");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("DutVoltagePeakPeak", "Vpp");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("RefVoltageRms", "Vrms");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("DutVoltageRms", "Vrms");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("CurrentPeakPeak", "App");
		JKwcIhpFptCUYGQTRlLZfQdWHLrbb.Add("Shunt", "\u03a9");
	}

	public static List<string> JOiPywWdSphBKRfPunHdHiyRWZOB(string string_0)
	{
		string gSHmcUhvWgDnneZfFczYDDgcEaEJ = JKwcIhpFptCUYGQTRlLZfQdWHLrbb[string_0];
		return (from keyValuePair_0 in JKwcIhpFptCUYGQTRlLZfQdWHLrbb
			where QxGbZTfmXrnCmwHlQuhaIVLwjGiI.smethod_0(keyValuePair_0.Value, gSHmcUhvWgDnneZfFczYDDgcEaEJ)
			select keyValuePair_0.Key).ToList();
	}
}
