using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

// Differential test harness: invoked once per target assembly (protected original or rebuilt).
// Reads the same config (DiffHarness.exe.config = original ImpedanceAnalyzer.exe.config),
// runs pure computational APIs and emits deterministic key=value lines for diffing.
class DiffHarness
{
    static Assembly asm;
    static bool rebuilt;
    static string workDir;
    static StringBuilder sb = new StringBuilder();

    static void Out(string k, object v)
    {
        sb.Append(k).Append('=').Append(v).Append('\n');
    }

    static void OutD(string k, double v)
    {
        Out(k, BitConverter.DoubleToInt64Bits(v).ToString("x16", CultureInfo.InvariantCulture));
    }

    static Type T(string orig, string reb)
    {
        Type t = asm.GetType(rebuilt ? reb : orig, false);
        if (t == null) throw new Exception("type not found: " + (rebuilt ? reb : orig));
        return t;
    }

    static MethodInfo M(Type t, string orig, string reb, Type[] sig)
    {
        string n = rebuilt ? reb : orig;
        MethodInfo m = sig == null ? t.GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)
                                   : t.GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance, null, sig, null);
        if (m == null) throw new Exception("method not found: " + t.Name + "." + n);
        return m;
    }

    static object Invoke(MethodInfo m, object target, params object[] args)
    {
        try { return m.Invoke(target, args); }
        catch (TargetInvocationException e)
        {
            if (e.InnerException != null) throw e.InnerException;
            throw;
        }
    }

    static object Prop(object obj, string orig, string reb)
    {
        Type t = obj.GetType();
        PropertyInfo p = t.GetProperty(rebuilt ? reb : orig, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        if (p == null) throw new Exception("prop not found: " + t.Name + "." + (rebuilt ? reb : orig));
        return p.GetValue(obj, null);
    }

    static void SetProp(object obj, string orig, string reb, object value)
    {
        Type t = obj.GetType();
        PropertyInfo p = t.GetProperty(rebuilt ? reb : orig, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        if (p == null) throw new Exception("prop not found: " + t.Name + "." + (rebuilt ? reb : orig));
        p.SetValue(obj, value, null);
    }

    static void WriteCal(string name, object obj)
    {
        BinaryFormatter bf = new BinaryFormatter();
        using (FileStream fs = new FileStream(Path.Combine(workDir, name), FileMode.Create, FileAccess.Write))
            bf.Serialize(fs, obj);
    }

    static void SetupSyntheticCalibration()
    {
        double[] freqs = new double[] { 100, 1000, 10000, 100000, 1000000, 10000000 };
        List<Complex[]> open = new List<Complex[]>();
        List<Complex[]> closed = new List<Complex[]>();
        List<Complex[]> reff = new List<Complex[]>();
        for (int s = 0; s < 3; s++)
        {
            Complex[] o = new Complex[freqs.Length];
            Complex[] c = new Complex[freqs.Length];
            Complex[] r = new Complex[freqs.Length];
            for (int i = 0; i < freqs.Length; i++)
            {
                double x = Math.Log10(freqs[i]);
                o[i] = new Complex(-50.0 - 3.0 * s + 0.5 * x, 25.0 - 4.0 * x + 1.5 * s);
                c[i] = new Complex(0.02 + 0.01 * s + 0.001 * x, -0.015 + 0.002 * x - 0.003 * s);
                r[i] = new Complex(1000.0 + 5.0 * x - 10.0 * s, -8.0 * x + 2.0 * s);
            }
            open.Add(o); closed.Add(c); reff.Add(r);
        }
        WriteCal("CalFreq.dat", freqs);
        WriteCal("CalOpen.dat", open);
        WriteCal("CalClosed.dat", closed);
        WriteCal("CalRef.dat", reff);
    }

    static void Main(string[] args)
    {
        try { Run(args); }
        catch (Exception e)
        {
            Console.Error.WriteLine("HARNESS ERROR: " + e);
            File.WriteAllText(Path.Combine(Path.GetFullPath(args[1]), "error.txt"), e.ToString());
            Environment.ExitCode = 99;
        }
    }

    static void Run(string[] args)
    {
        string asmPath = Path.GetFullPath(args[0]);
        workDir = Path.GetFullPath(args[1]);
        bool withCal = args.Length < 3 || args[2] != "nocal";
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        Environment.CurrentDirectory = workDir;
        if (withCal) SetupSyntheticCalibration();

        asm = Assembly.LoadFrom(asmPath);
        File.AppendAllText(Path.Combine(workDir, "trace.log"), "loaded\n");
        rebuilt = asm.GetType("MeasurementEngine") != null;
        Out("target", rebuilt ? "rebuilt" : "original");
        Out("assembly.version", asm.GetName().Version);
        Out("target.framework", asm.ImageRuntimeVersion);

        // ---- AppSettings / MainSettings parsed from the shared config ----
        Type appSettings = T("jtJBXfWzAiQEVqNPCPjvvKiBDzXG", "AppSettings");
        File.AppendAllText(Path.Combine(workDir, "trace.log"), "appSettings type=" + appSettings + "\n");
        object main = appSettings.GetProperty(rebuilt ? "Main" : "wNmPIrqxSvopfOrohGwvvIHjgXsN", BindingFlags.Public | BindingFlags.Static).GetValue(null, null);
        File.AppendAllText(Path.Combine(workDir, "trace.log"), "main=" + main + "\n");
        Out("settings.StartFrequency", Prop(main, "XgiGSsHLMLDUBxJYAQfsMFuXrvCE", "StartFrequency"));
        Out("settings.StopFrequency", Prop(main, "DaIfYPFJSMkUXcsxoZurmFFAcCMy", "StopFrequency"));
        Out("settings.CenterFrequency", Prop(main, "oKaIQsYpbZRLlJyINLGCcibhWsZn", "CenterFrequency"));
        Out("settings.SpanFrequency", Prop(main, "vJIklnvaWtyKBwZsmDHyGhYLqCzf", "SpanFrequency"));
        Out("settings.MaxAmplitudeIndex", Prop(main, "XrxxFCKFxyhafnSwGZLpYxfQhjUk", "MaxAmplitudeIndex"));
        Out("settings.Samples", Prop(main, "rtBfJQvgLnEOaeJKXVGOmbXyiyvS", "Samples"));
        Out("settings.UseCalibration", Prop(main, "xdrEFqAzkxCoXLTgMPmfgjPkKJQYB", "UseCalibration"));
        Out("settings.UsePhaseCompensation", Prop(main, "bePIuokBVydLqHTzxlbvgYLFoxLPb", "UsePhaseCompensation"));
        Out("settings.IsReferenceCalibration", Prop(main, "nNdMQzRpaQOTmLiCTVLsNwMixaUS", "IsReferenceCalibration"));
        Out("settings.Shunt1Limit", Prop(main, "fjSIvMQPowiVATxMGyGcjrmzEiDN", "Shunt1Limit"));
        Out("settings.Shunt2Limit", Prop(main, "EYcBpLZFqtTSBwKyNnJcqyIjJzDi", "Shunt2Limit"));
        Out("settings.Shunt0", Prop(main, "sfKNcxZNYhVUEQJFkfSghGDCgOIxA", "Shunt0"));
        Out("settings.Shunt1", Prop(main, "iTcmOgcUdPxgWjsysaeEuKYHdpKf", "Shunt1"));
        Out("settings.Shunt2", Prop(main, "gxxdwCGMhsirEJqDRjEsMDIGOeBu", "Shunt2"));
        Out("settings.Speed", Prop(main, "ZmZjYLREvCIGxnyETNnPmfPfIuuS", "Speed"));
        Out("settings.Reference", Prop(main, "PWHpEDLWOibocdoiGBNsiOpzqXPdb", "Reference"));
        Out("settings.UseActivePlugIn", Prop(main, "aebayuQhWwXfKpQjWqHjbhmvNbNk", "UseActivePlugIn"));
        Out("settings.PassiveShunt", Prop(main, "LWEFqEELhgVTvhwGtpXwqHXYAqRTA", "PassiveShunt"));
        Out("settings.Gain", Prop(main, "xEzHSqiSHNflMrJhMnzhtBUouKnoA", "Gain"));

        // ---- AppInfo effective gain/version ----
        Type appInfo = T("phFcGGfWIYOwZoaPJIFQSFJVnyxoA", "AppInfo");
        Out("appinfo.Version", Invoke(M(appInfo, "yDKQvfvtIZHjjDAuRINObhpJdgKU", "GetVersionText", Type.EmptyTypes), null));
        PropertyInfo gainProp = appInfo.GetProperty(rebuilt ? "Gain" : "xEzHSqiSHNflMrJhMnzhtBUouKnoA", BindingFlags.Public | BindingFlags.Static);
        Out("appinfo.Gain", gainProp.GetValue(null, null));

        // ---- Phase compensation tables ----
        Type pct = T("PzUlrMPPZyNNtkCwwXCsNvbKyauK", "PhaseCompensationTables");
        double[] freqTable = (double[])pct.GetField(rebuilt ? "FrequencyTable" : "FFgONVYzPLCkDYHAtXTszhnvNJGe", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        double[] corrTable = (double[])pct.GetField(rebuilt ? "CorrectionTable" : "IIvQfNYNoYGXRgSjVlQqyyMmmLkiA", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        Out("pct.freq.Length", freqTable.Length);
        Out("pct.corr.Length", corrTable.Length);
        for (int i = 0; i < freqTable.Length; i++)
        {
            if (i < 5 || i >= freqTable.Length - 5 || i == 100)
            {
                OutD("pct.freq[" + i + "]", freqTable[i]);
                OutD("pct.corr[" + i + "]", corrTable[i]);
            }
        }
        double sumF = 0, sumC = 0;
        for (int i = 0; i < freqTable.Length; i++) { sumF += freqTable[i]; sumC += corrTable[i]; }
        OutD("pct.freq.sum", sumF);
        OutD("pct.corr.sum", sumC);

        // ---- MeasurementEngine: phase compensation ----
        Type me = T("tnKErEgKbcCkWVFzdXgpeGFppfuh", "MeasurementEngine");
        MethodInfo getPhase = M(me, "CAnchDjrDTcgDdThunEYeQMbTXIfB", "GetPhaseCompensation", new Type[] { typeof(double), typeof(int), typeof(double) });
        double[] phaseFreqs = new double[] { 1, 10, 100, 1000, 9999, 10000, 12345, 20000, 50000, 99999, 100000, 123456, 500000, 1000000, 5000000, 10000000, 20000000 };
        double[] mags = new double[] { 0, 0.05, 0.2, 5, 50, 100, 1000 };
        for (int s = 0; s < 3; s++)
            for (int fi = 0; fi < phaseFreqs.Length; fi++)
                for (int mi = 0; mi < mags.Length; mi++)
                    OutD("phase.f=" + phaseFreqs[fi].ToString("R", CultureInfo.InvariantCulture) + ",s=" + s + ",m=" + mags[mi].ToString("R", CultureInfo.InvariantCulture),
                         (double)Invoke(getPhase, null, new object[] { phaseFreqs[fi], s, mags[mi] }));

        // ---- MeasurementEngine: calibration gain + description + ApplyCalibration ----
        MethodInfo getGain = M(me, "KAqNzkCRzyctQisniGtVogoErwdb", "GetCalibrationGain", new Type[] { typeof(int) });
        MethodInfo getDesc = M(me, "YizzxZVfaSgZvQGTqhDtocpApVaD", "GetCalibrationDescription", Type.EmptyTypes);
        MethodInfo apply = M(me, "JjjAfpHOdQyDcmArwwmXnrKWLByT", "ApplyCalibration", new Type[] { typeof(double), typeof(Complex), typeof(int), typeof(bool) });
        for (int s = 0; s < 3; s++) OutD("cal.gain[" + s + "]", (double)Invoke(getGain, null, new object[] { s }));
        // NOTE: on the protected original, literal-string methods invoked via reflection from
        // another assembly return null: ConfuserEx's dynamic-constant decryptor checks
        // Assembly.GetExecutingAssembly() == Assembly.GetCallingAssembly() and the JIT inlines
        // the decryptor, so the caller seen is the reflection host. The original GUI status bar
        // independently shows the real strings ("No Calibration available", "Open/Short/Ref").
        Out("cal.description", Invoke(getDesc, null));
        double[] calFreqs = new double[] { 50, 100, 500, 1000, 5000, 10000, 50000, 100000, 500000, 1000000, 5000000, 10000000, 50000000 };
        Complex[] raws = new Complex[] { new Complex(0.5, 0.2), new Complex(10, -3), new Complex(1000, 500), new Complex(0.01, -0.02), new Complex(10000, 0) };
        for (int s = 0; s < 3; s++)
            for (int fi = 0; fi < calFreqs.Length; fi++)
                for (int ri = 0; ri < raws.Length; ri++)
                {
                    Complex res = (Complex)Invoke(apply, null, new object[] { calFreqs[fi], raws[ri], s, true });
                    OutD("apply.f=" + calFreqs[fi].ToString("R", CultureInfo.InvariantCulture) + ",s=" + s + ",r=" + ri, res.Real);
                    OutD("applyi.f=" + calFreqs[fi].ToString("R", CultureInfo.InvariantCulture) + ",s=" + s + ",r=" + ri, res.Imaginary);
                }

        // ---- UnitFormatter ----
        Type uf = T("MBJstmXrYPXxwwHGYlLstAqYBtv", "UnitFormatter");
        MethodInfo fmt = M(uf, "CCYxfiQNNdfrowXOkyWBZWAfAyGu", "FormatValue", new Type[] { typeof(double), typeof(int), typeof(int), typeof(bool), typeof(string), typeof(bool) });
        MethodInfo parse = M(uf, "SSUBwFdISHXwydOpwFZwBXhxNTTL", "TryParseFrequency", new Type[] { typeof(string), typeof(double).MakeByRefType() });
        double[] fmtVals = new double[] { 0, 1, 1.5, 999, 1000, 1234.5678, 1e6, 2.5e9, 1e-3, 1e-4, 2e-6, 5e-9, 3e-12, -4.2e3, 0.2000000001, double.NaN, double.PositiveInfinity };
        for (int i = 0; i < fmtVals.Length; i++)
        {
            Out("fmt[" + i + "]", Invoke(fmt, null, new object[] { fmtVals[i], 3, 0, true, "Hz", true }));
            Out("fmt0[" + i + "]", Invoke(fmt, null, new object[] { fmtVals[i], 0, 8, true, "V", false }));
        }
        string[] parseStrs = new string[] { "1", "1Hz", "2.5kHz", "2.5k", "1M", "1MOhm", "500m", "10u", "10uF", "3n", "4p", "5G", "1.5e3", "abc", "", "7.2 m" };
        for (int i = 0; i < parseStrs.Length; i++)
        {
            object[] pa = new object[] { parseStrs[i], 0.0 };
            object ok = Invoke(parse, null, pa);
            Out("parse.ok[" + i + "]", ok);
            OutD("parse.val[" + i + "]", (double)pa[1]);
        }
        object[] opts = (object[])Invoke(M(uf, "HoQuAXikgCorsrLYIxiLcSvMwAwL", "GetFrequencyUnits", Type.EmptyTypes), null);
        Out("units.count", opts.Length);
        Out("units.first.ToString", opts[0].ToString());
        Type uo = T("gUYvSizAvgXLpsujXfOFDQpIeOGDA", "UnitOption");
        object uoObj = Activator.CreateInstance(uo, new object[] { "100.000 Hz", 100.0 });
        Out("unitoption.ToString", uoObj.ToString());
        Out("unitoption.display", Invoke(M(uo, "LBuCKYCLCKnEdIdOOeyfHUcVvQxMA", "GetDisplayText", Type.EmptyTypes), uoObj));
        Out("unitoption.Value.ctor", Prop(uoObj, "GQoBAKAlGtmXHlVWDfuCMdfPDJgyA", "Value"));
        Out("unitoption.DisplayText.ctor", Prop(uoObj, "CiQdGfaQNQEuvXTBVLsUijMYrskUA", "DisplayText"));
        SetProp(uoObj, "GQoBAKAlGtmXHlVWDfuCMdfPDJgyA", "Value", 250.5);
        SetProp(uoObj, "CiQdGfaQNQEuvXTBVLsUijMYrskUA", "DisplayText", "250.500 Hz");
        Out("unitoption.Value.set", Prop(uoObj, "GQoBAKAlGtmXHlVWDfuCMdfPDJgyA", "Value"));
        Out("unitoption.DisplayText.set", Prop(uoObj, "CiQdGfaQNQEuvXTBVLsUijMYrskUA", "DisplayText"));

        // ---- DataItem constructor and property setters ----
        Type di = T("AaSxhnEtShaKErJkhuzEQsgTyVOe", "DataItem");
        object diObj = Activator.CreateInstance(di, new object[] { 1000.0, 42.5, "Impedance", "\u03a9", "|Z|", 2 });
        Out("dataitem.Frequency.ctor", Prop(diObj, "aHObJCevTxesdCNKgZOLKlsmpYtub", "Frequency"));
        Out("dataitem.Value.ctor", Prop(diObj, "GQoBAKAlGtmXHlVWDfuCMdfPDJgyA", "Value"));
        Out("dataitem.Identity.ctor", Prop(diObj, "IEoZBMNqzIlHdPSpJkamwBdEHDik", "Identity"));
        Out("dataitem.Unit.ctor", Prop(diObj, "fDrnHoXTAVTDkuBPUnDDbXoVDnOS", "Unit"));
        Out("dataitem.ShortCode.ctor", Prop(diObj, "SLSaewckcMcTOkrMPSmKCoUjKHNm", "ShortCode"));
        Out("dataitem.GroupId.ctor", Prop(diObj, "aWOoYqNDDpgZyuVOKhqPhiUvLvOJ", "GroupId"));
        SetProp(diObj, "aHObJCevTxesdCNKgZOLKlsmpYtub", "Frequency", 2000.0);
        SetProp(diObj, "GQoBAKAlGtmXHlVWDfuCMdfPDJgyA", "Value", -12.25);
        SetProp(diObj, "IEoZBMNqzIlHdPSpJkamwBdEHDik", "Identity", "Test");
        SetProp(diObj, "fDrnHoXTAVTDkuBPUnDDbXoVDnOS", "Unit", "V");
        SetProp(diObj, "SLSaewckcMcTOkrMPSmKCoUjKHNm", "ShortCode", "T");
        SetProp(diObj, "aWOoYqNDDpgZyuVOKhqPhiUvLvOJ", "GroupId", 7);
        Out("dataitem.Frequency.set", Prop(diObj, "aHObJCevTxesdCNKgZOLKlsmpYtub", "Frequency"));
        Out("dataitem.Value.set", Prop(diObj, "GQoBAKAlGtmXHlVWDfuCMdfPDJgyA", "Value"));
        Out("dataitem.Identity.set", Prop(diObj, "IEoZBMNqzIlHdPSpJkamwBdEHDik", "Identity"));
        Out("dataitem.Unit.set", Prop(diObj, "fDrnHoXTAVTDkuBPUnDDbXoVDnOS", "Unit"));
        Out("dataitem.ShortCode.set", Prop(diObj, "SLSaewckcMcTOkrMPSmKCoUjKHNm", "ShortCode"));
        Out("dataitem.GroupId.set", Prop(diObj, "aWOoYqNDDpgZyuVOKhqPhiUvLvOJ", "GroupId"));

        // ---- SweepMath / Fft path ----
        Type sm = T("tKherAanICOQQLmwCHtAusgCAJrcb", "SweepMath");
        double[] sine = (double[])Invoke(M(sm, "aqRPsVGHkwWecQtqACPKFNoyftAkA", "GenerateSinusoid", new Type[] { typeof(int), typeof(double), typeof(double), typeof(int) }), null, new object[] { 256, 1.25, 7.0, 64 });
        OutD("sweep.sine.sum", Sum(sine));
        OutD("sweep.sine[100]", sine[100]);
        double[] win = (double[])Invoke(M(sm, "oiaIMDdALAoZXQSaUjWBffdMMFeh", "ApplyHannWindow", new Type[] { typeof(double[]) }), null, new object[] { sine });
        OutD("sweep.win.sum", Sum(win));
        OutD("sweep.win[100]", win[100]);
        double[] spec = (double[])Invoke(M(sm, "OjmPgFigztzVdHFaiPcbSGvqsuHd", "ComputeSpectrum", new Type[] { typeof(double[]), typeof(bool) }), null, new object[] { sine, true });
        Out("sweep.spec.Length", spec.Length);
        for (int i = 0; i < spec.Length; i++) if (i < 8 || i > spec.Length - 4) OutD("sweep.spec[" + i + "]", spec[i]);
        double[] noise = new double[] { 1.0, -0.5, 2.0, -1.0, 0.25, -0.25, 3.0, -2.0 };
        OutD("sweep.rms", (double)Invoke(M(sm, "ZtiqnmlWvJEkkDvwdmJnBPwwkuOo", "ComputeNoiseMetric", new Type[] { typeof(double[]) }), null, new object[] { noise }));

        File.WriteAllText(Path.Combine(workDir, "results.txt"), sb.ToString());
    }

    static double Sum(double[] a)
    {
        double s = 0;
        for (int i = 0; i < a.Length; i++) s += a[i];
        return s;
    }
}

