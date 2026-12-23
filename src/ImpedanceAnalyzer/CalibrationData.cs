using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;

public class CalibrationData
{
	private const string fTDEOoWuGgBmlvNBcFDPFVnyIXtgA = "Cal";

	private const string sfMsGeKLueohjCxlNFdnHgbtTllr = ".dat";

	[CompilerGenerated]
	private double[] fxrtAGUazDwEZOmJjQwSqlUEHlfi;

	[CompilerGenerated]
	private List<Complex[]> QmxcGWQNKpeiMcXZZeVDlktlAbqM;

	[CompilerGenerated]
	private List<Complex[]> iPjDaYddbKQxVryqjeyJGGSfnDAlb;

	[CompilerGenerated]
	private List<Complex[]> SadhlWbBKpCETvyrYfmkuFhqfLzFA;

	[CompilerGenerated]
	private Complex[] jJOIVsvdgqlHnBuoaKCiPYtpQzCf;

	public double[] gGrsxeUtjgcURfuFgwyFdeHpyrii = new double[3];

	public double LjYVqdeXFNqfHJTCLttjdBqHRCeT = 16.0;

	public double[] aHObJCevTxesdCNKgZOLKlsmpYtub
	{
		[CompilerGenerated]
		get
		{
			return fxrtAGUazDwEZOmJjQwSqlUEHlfi;
		}
		[CompilerGenerated]
		set
		{
			fxrtAGUazDwEZOmJjQwSqlUEHlfi = value;
		}
	}

	public List<Complex[]> xLkqloKlXSfVEevGmBTovckBBUeyA
	{
		[CompilerGenerated]
		get
		{
			return QmxcGWQNKpeiMcXZZeVDlktlAbqM;
		}
		[CompilerGenerated]
		set
		{
			QmxcGWQNKpeiMcXZZeVDlktlAbqM = value;
		}
	}

	public List<Complex[]> QmjenBapJIYwFFNFookEZxgxnJJL
	{
		[CompilerGenerated]
		get
		{
			return iPjDaYddbKQxVryqjeyJGGSfnDAlb;
		}
		[CompilerGenerated]
		set
		{
			iPjDaYddbKQxVryqjeyJGGSfnDAlb = value;
		}
	}

	public List<Complex[]> WfIxHmJvdcVCcMRJRxxxMysWKWeO
	{
		[CompilerGenerated]
		get
		{
			return SadhlWbBKpCETvyrYfmkuFhqfLzFA;
		}
		[CompilerGenerated]
		set
		{
			SadhlWbBKpCETvyrYfmkuFhqfLzFA = value;
		}
	}

	public Complex[] WoyLXwkycuPFPilDiVUjHrYskuFp
	{
		[CompilerGenerated]
		get
		{
			return jJOIVsvdgqlHnBuoaKCiPYtpQzCf;
		}
		[CompilerGenerated]
		set
		{
			jJOIVsvdgqlHnBuoaKCiPYtpQzCf = value;
		}
	}

	private CalibrationData()
	{
		ResetCalibration();
		gGrsxeUtjgcURfuFgwyFdeHpyrii[0] = AppSettings.Main.Shunt0;
		gGrsxeUtjgcURfuFgwyFdeHpyrii[1] = AppSettings.Main.Shunt1;
		gGrsxeUtjgcURfuFgwyFdeHpyrii[2] = AppSettings.Main.Shunt2;
	}

	public void DeleteCalibrationFiles()
	{
		string string_ = Path.Combine(Environment.CurrentDirectory, "CalFreq.dat");
		if (File.Exists(string_))
		{
			File.Delete(string_);
		}
		string_ = Path.Combine(Environment.CurrentDirectory, "CalOpen.dat");
		if (File.Exists(string_))
		{
			File.Delete(string_);
		}
		string_ = Path.Combine(Environment.CurrentDirectory, "CalClosed.dat");
		if (File.Exists(string_))
		{
			File.Delete(string_);
		}
		string_ = Path.Combine(Environment.CurrentDirectory, "CalRef.dat");
		if (File.Exists(string_))
		{
			File.Delete(string_);
		}
		string_ = Path.Combine(Environment.CurrentDirectory, "CalAmp.dat");
		if (File.Exists(string_))
		{
			File.Delete(string_);
		}
		ResetCalibration();
	}

	public void SaveCalibrationFiles()
	{
		BinaryFormatter binaryFormatter_ = new BinaryFormatter();
		FileStream fileStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalFreq.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)fileStream).Seek(0L, SeekOrigin.Begin);
			binaryFormatter_.Serialize(((Stream)fileStream), ((object)aHObJCevTxesdCNKgZOLKlsmpYtub));
			((Stream)fileStream).Flush();
		}
		finally
		{
			if (fileStream != null)
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		FileStream fileStream2 = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalOpen.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)fileStream2).Seek(0L, SeekOrigin.Begin);
			binaryFormatter_.Serialize(((Stream)fileStream2), ((object)xLkqloKlXSfVEevGmBTovckBBUeyA));
			((Stream)fileStream2).Flush();
		}
		finally
		{
			if (fileStream2 != null)
			{
				((IDisposable)fileStream2).Dispose();
			}
		}
		FileStream fileStream3 = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalClosed.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)fileStream3).Seek(0L, SeekOrigin.Begin);
			binaryFormatter_.Serialize(((Stream)fileStream3), ((object)QmjenBapJIYwFFNFookEZxgxnJJL));
			((Stream)fileStream3).Flush();
		}
		finally
		{
			if (fileStream3 != null)
			{
				((IDisposable)fileStream3).Dispose();
			}
		}
		if (WfIxHmJvdcVCcMRJRxxxMysWKWeO != null)
		{
			FileStream fileStream4 = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalRef.dat"), FileMode.OpenOrCreate);
			try
			{
				((Stream)fileStream4).Seek(0L, SeekOrigin.Begin);
				binaryFormatter_.Serialize(((Stream)fileStream4), ((object)WfIxHmJvdcVCcMRJRxxxMysWKWeO));
				((Stream)fileStream4).Flush();
			}
			finally
			{
				if (fileStream4 != null)
				{
					((IDisposable)fileStream4).Dispose();
				}
			}
		}
		if (WoyLXwkycuPFPilDiVUjHrYskuFp == null)
		{
			return;
		}
		FileStream fileStream5 = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalAmp.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)fileStream5).Seek(0L, SeekOrigin.Begin);
			binaryFormatter_.Serialize(((Stream)fileStream5), ((object)WoyLXwkycuPFPilDiVUjHrYskuFp));
			((Stream)fileStream5).Flush();
		}
		finally
		{
			if (fileStream5 != null)
			{
				((IDisposable)fileStream5).Dispose();
			}
		}
	}

	public static CalibrationData LoadCalibrationFiles()
	{
		CalibrationData hLhOPDkfoqhifhUcZirFByjLAxZiA2 = new CalibrationData();
		try
		{
			BinaryFormatter binaryFormatter_ = new BinaryFormatter();
			string string_ = Path.Combine(Environment.CurrentDirectory, "CalFreq.dat");
			FileStream fileStream = new FileStream(string_, FileMode.Open);
			try
			{
				((Stream)fileStream).Seek(0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.aHObJCevTxesdCNKgZOLKlsmpYtub = (double[])binaryFormatter_.Deserialize(((Stream)fileStream));
			}
			finally
			{
				if (fileStream != null)
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			string_ = Path.Combine(Environment.CurrentDirectory, "CalOpen.dat");
			FileStream fileStream2 = new FileStream(string_, FileMode.Open);
			try
			{
				((Stream)fileStream2).Seek(0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.xLkqloKlXSfVEevGmBTovckBBUeyA = (List<Complex[]>)binaryFormatter_.Deserialize(((Stream)fileStream2));
			}
			finally
			{
				if (fileStream2 != null)
				{
					((IDisposable)fileStream2).Dispose();
				}
			}
			string_ = Path.Combine(Environment.CurrentDirectory, "CalClosed.dat");
			FileStream fileStream3 = new FileStream(string_, FileMode.Open);
			try
			{
				((Stream)fileStream3).Seek(0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.QmjenBapJIYwFFNFookEZxgxnJJL = (List<Complex[]>)binaryFormatter_.Deserialize(((Stream)fileStream3));
			}
			finally
			{
				if (fileStream3 != null)
				{
					((IDisposable)fileStream3).Dispose();
				}
			}
			string_ = Path.Combine(Environment.CurrentDirectory, "CalRef.dat");
			if (File.Exists(string_))
			{
				FileStream fileStream4 = new FileStream(string_, FileMode.Open);
				try
				{
					((Stream)fileStream4).Seek(0L, SeekOrigin.Begin);
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.WfIxHmJvdcVCcMRJRxxxMysWKWeO = (List<Complex[]>)binaryFormatter_.Deserialize(((Stream)fileStream4));
				}
				finally
				{
					if (fileStream4 != null)
					{
						((IDisposable)fileStream4).Dispose();
					}
				}
			}
			string_ = Path.Combine(Environment.CurrentDirectory, "CalAmp.dat");
			if (File.Exists(string_))
			{
				FileStream fileStream5 = new FileStream(string_, FileMode.Open);
				try
				{
					((Stream)fileStream5).Seek(0L, SeekOrigin.Begin);
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.WoyLXwkycuPFPilDiVUjHrYskuFp = (Complex[])binaryFormatter_.Deserialize(((Stream)fileStream5));
				}
				finally
				{
					if (fileStream5 != null)
					{
						((IDisposable)fileStream5).Dispose();
					}
				}
			}
			return hLhOPDkfoqhifhUcZirFByjLAxZiA2;
		}
		catch
		{
			return new CalibrationData();
		}
	}

	private void ResetCalibration()
	{
		aHObJCevTxesdCNKgZOLKlsmpYtub = null;
		WoyLXwkycuPFPilDiVUjHrYskuFp = null;
		xLkqloKlXSfVEevGmBTovckBBUeyA = new List<Complex[]>();
		QmjenBapJIYwFFNFookEZxgxnJJL = new List<Complex[]>();
		WfIxHmJvdcVCcMRJRxxxMysWKWeO = new List<Complex[]>();
		for (int i = 0; i < 3; i++)
		{
			xLkqloKlXSfVEevGmBTovckBBUeyA.Add(new Complex[1] { 0 });
			QmjenBapJIYwFFNFookEZxgxnJJL.Add(new Complex[1] { 0 });
			WfIxHmJvdcVCcMRJRxxxMysWKWeO.Add(new Complex[1] { 0 });
		}
	}
}
