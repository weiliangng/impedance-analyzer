using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

internal static class UnitSymbols
{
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

	public static List<string> GetRelatedIdentities(string identity)
	{
		string symbol = Symbols[identity];
		return (from pair in Symbols
			where (pair.Value == symbol)
			select pair.Key).ToList();
	}
}
