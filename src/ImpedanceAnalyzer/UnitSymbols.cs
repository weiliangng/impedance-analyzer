using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

internal static class UnitSymbols
{
	[CompilerGenerated]
	private sealed class UnitSymbolMatcher
	{
		public string symbol;

		internal bool MatchesUnitSymbol(KeyValuePair<string, string> keyValuePair_0)
		{
			return (keyValuePair_0.Value == symbol);
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class UnitNameSelector
	{
		public static readonly UnitNameSelector _003C_003E9 = new UnitNameSelector();

		public static Func<KeyValuePair<string, string>, string> _003C_003E9__2_1;

		internal string GetUnitName(KeyValuePair<string, string> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}
	}

	internal static Dictionary<string, string> Symbols;

	static UnitSymbols()
	{
		Symbols = new Dictionary<string, string>();
		Symbols.Add("ImpedanceNoCal", "\u03a9");
		Symbols.Add("Frequency", "Hz");
		Symbols.Add("Impedance", "\u03a9");
		Symbols.Add("Phase", "\u00b0");
		Symbols.Add("SeriesResistance", "\u03a9");
		Symbols.Add("SeriesReactance", "\u03a9");
		Symbols.Add("SeriesInductance", "H");
		Symbols.Add("SeriesCapacitance", "F");
		Symbols.Add("QSeriesInductance", string.Empty);
		Symbols.Add("DissipationFactor", string.Empty);
		Symbols.Add("ParallelResistance", "\u03a9");
		Symbols.Add("ParallelConductance", "S");
		Symbols.Add("ParallelSusceptance", "S");
		Symbols.Add("ParallelInductance", "H");
		Symbols.Add("ParallelCapacitance", "F");
		Symbols.Add("RefVoltagePeakPeak", "Vpp");
		Symbols.Add("DutVoltagePeakPeak", "Vpp");
		Symbols.Add("RefVoltageRms", "Vrms");
		Symbols.Add("DutVoltageRms", "Vrms");
		Symbols.Add("CurrentPeakPeak", "App");
		Symbols.Add("Shunt", "\u03a9");
	}

	public static List<string> GetRelatedIdentities(string string_0)
	{
		string symbol = Symbols[string_0];
		return (from keyValuePair_0 in Symbols
			where (keyValuePair_0.Value == symbol)
			select keyValuePair_0.Key).ToList();
	}
}
