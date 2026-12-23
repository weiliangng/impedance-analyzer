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
		string string_ = Combine2(GetCurrentDirectory(), "CalFreq.dat");
		if (Exists2(string_))
		{
			Delete2(string_);
		}
		string_ = Combine2(GetCurrentDirectory(), "CalOpen.dat");
		if (Exists2(string_))
		{
			Delete2(string_);
		}
		string_ = Combine2(GetCurrentDirectory(), "CalClosed.dat");
		if (Exists2(string_))
		{
			Delete2(string_);
		}
		string_ = Combine2(GetCurrentDirectory(), "CalRef.dat");
		if (Exists2(string_))
		{
			Delete2(string_);
		}
		string_ = Combine2(GetCurrentDirectory(), "CalAmp.dat");
		if (Exists2(string_))
		{
			Delete2(string_);
		}
		ResetCalibration();
	}

	public void SaveCalibrationFiles()
	{
		BinaryFormatter binaryFormatter_ = CreateBinaryFormatter();
		FileStream fileStream = CreateFileStream(Combine2(GetCurrentDirectory(), "CalFreq.dat"), FileMode.OpenOrCreate);
		try
		{
			Seek2((Stream)fileStream, 0L, SeekOrigin.Begin);
			Serialize2(binaryFormatter_, (Stream)fileStream, (object)aHObJCevTxesdCNKgZOLKlsmpYtub);
			Flush2((Stream)fileStream);
		}
		finally
		{
			if (fileStream != null)
			{
				DisposeObject((IDisposable)fileStream);
			}
		}
		FileStream fileStream2 = CreateFileStream(Combine2(GetCurrentDirectory(), "CalOpen.dat"), FileMode.OpenOrCreate);
		try
		{
			Seek2((Stream)fileStream2, 0L, SeekOrigin.Begin);
			Serialize2(binaryFormatter_, (Stream)fileStream2, (object)xLkqloKlXSfVEevGmBTovckBBUeyA);
			Flush2((Stream)fileStream2);
		}
		finally
		{
			if (fileStream2 != null)
			{
				DisposeObject((IDisposable)fileStream2);
			}
		}
		FileStream fileStream3 = CreateFileStream(Combine2(GetCurrentDirectory(), "CalClosed.dat"), FileMode.OpenOrCreate);
		try
		{
			Seek2((Stream)fileStream3, 0L, SeekOrigin.Begin);
			Serialize2(binaryFormatter_, (Stream)fileStream3, (object)QmjenBapJIYwFFNFookEZxgxnJJL);
			Flush2((Stream)fileStream3);
		}
		finally
		{
			if (fileStream3 != null)
			{
				DisposeObject((IDisposable)fileStream3);
			}
		}
		if (WfIxHmJvdcVCcMRJRxxxMysWKWeO != null)
		{
			FileStream fileStream4 = CreateFileStream(Combine2(GetCurrentDirectory(), "CalRef.dat"), FileMode.OpenOrCreate);
			try
			{
				Seek2((Stream)fileStream4, 0L, SeekOrigin.Begin);
				Serialize2(binaryFormatter_, (Stream)fileStream4, (object)WfIxHmJvdcVCcMRJRxxxMysWKWeO);
				Flush2((Stream)fileStream4);
			}
			finally
			{
				if (fileStream4 != null)
				{
					DisposeObject((IDisposable)fileStream4);
				}
			}
		}
		if (WoyLXwkycuPFPilDiVUjHrYskuFp == null)
		{
			return;
		}
		FileStream fileStream5 = CreateFileStream(Combine2(GetCurrentDirectory(), "CalAmp.dat"), FileMode.OpenOrCreate);
		try
		{
			Seek2((Stream)fileStream5, 0L, SeekOrigin.Begin);
			Serialize2(binaryFormatter_, (Stream)fileStream5, (object)WoyLXwkycuPFPilDiVUjHrYskuFp);
			Flush2((Stream)fileStream5);
		}
		finally
		{
			if (fileStream5 != null)
			{
				DisposeObject((IDisposable)fileStream5);
			}
		}
	}

	public static CalibrationData LoadCalibrationFiles()
	{
		CalibrationData hLhOPDkfoqhifhUcZirFByjLAxZiA2 = new CalibrationData();
		try
		{
			BinaryFormatter binaryFormatter_ = CreateBinaryFormatter();
			string string_ = Combine2(GetCurrentDirectory(), "CalFreq.dat");
			FileStream fileStream = CreateFileStream(string_, FileMode.Open);
			try
			{
				Seek2((Stream)fileStream, 0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.aHObJCevTxesdCNKgZOLKlsmpYtub = (double[])Deserialize2(binaryFormatter_, (Stream)fileStream);
			}
			finally
			{
				if (fileStream != null)
				{
					DisposeObject((IDisposable)fileStream);
				}
			}
			string_ = Combine2(GetCurrentDirectory(), "CalOpen.dat");
			FileStream fileStream2 = CreateFileStream(string_, FileMode.Open);
			try
			{
				Seek2((Stream)fileStream2, 0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.xLkqloKlXSfVEevGmBTovckBBUeyA = (List<Complex[]>)Deserialize2(binaryFormatter_, (Stream)fileStream2);
			}
			finally
			{
				if (fileStream2 != null)
				{
					DisposeObject((IDisposable)fileStream2);
				}
			}
			string_ = Combine2(GetCurrentDirectory(), "CalClosed.dat");
			FileStream fileStream3 = CreateFileStream(string_, FileMode.Open);
			try
			{
				Seek2((Stream)fileStream3, 0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.QmjenBapJIYwFFNFookEZxgxnJJL = (List<Complex[]>)Deserialize2(binaryFormatter_, (Stream)fileStream3);
			}
			finally
			{
				if (fileStream3 != null)
				{
					DisposeObject((IDisposable)fileStream3);
				}
			}
			string_ = Combine2(GetCurrentDirectory(), "CalRef.dat");
			if (Exists2(string_))
			{
				FileStream fileStream4 = CreateFileStream(string_, FileMode.Open);
				try
				{
					Seek2((Stream)fileStream4, 0L, SeekOrigin.Begin);
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.WfIxHmJvdcVCcMRJRxxxMysWKWeO = (List<Complex[]>)Deserialize2(binaryFormatter_, (Stream)fileStream4);
				}
				finally
				{
					if (fileStream4 != null)
					{
						DisposeObject((IDisposable)fileStream4);
					}
				}
			}
			string_ = Combine2(GetCurrentDirectory(), "CalAmp.dat");
			if (Exists2(string_))
			{
				FileStream fileStream5 = CreateFileStream(string_, FileMode.Open);
				try
				{
					Seek2((Stream)fileStream5, 0L, SeekOrigin.Begin);
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.WoyLXwkycuPFPilDiVUjHrYskuFp = (Complex[])Deserialize2(binaryFormatter_, (Stream)fileStream5);
				}
				finally
				{
					if (fileStream5 != null)
					{
						DisposeObject((IDisposable)fileStream5);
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

	internal static string GetCurrentDirectory()
	{
		return Environment.CurrentDirectory;
	}

	internal static string Combine2(string string_0, string string_1)
	{
		return Path.Combine(string_0, string_1);
	}

	internal static bool Exists2(string string_0)
	{
		return File.Exists(string_0);
	}

	internal static void Delete2(string string_0)
	{
		File.Delete(string_0);
	}

	internal static BinaryFormatter CreateBinaryFormatter()
	{
		return new BinaryFormatter();
	}

	internal static FileStream CreateFileStream(string string_0, FileMode fileMode_0)
	{
		return new FileStream(string_0, fileMode_0);
	}

	internal static long Seek2(Stream stream_0, long long_0, SeekOrigin seekOrigin_0)
	{
		return stream_0.Seek(long_0, seekOrigin_0);
	}

	internal static void Serialize2(BinaryFormatter binaryFormatter_0, Stream stream_0, object object_0)
	{
		binaryFormatter_0.Serialize(stream_0, object_0);
	}

	internal static void Flush2(Stream stream_0)
	{
		stream_0.Flush();
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static object Deserialize2(BinaryFormatter binaryFormatter_0, Stream stream_0)
	{
		return binaryFormatter_0.Deserialize(stream_0);
	}
}
