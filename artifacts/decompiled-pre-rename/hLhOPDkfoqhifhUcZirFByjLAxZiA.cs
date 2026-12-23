using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;

public class hLhOPDkfoqhifhUcZirFByjLAxZiA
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

	private hLhOPDkfoqhifhUcZirFByjLAxZiA()
	{
		LqqAFpPmCvbgPeTnxjztuAvZLoWIb();
		gGrsxeUtjgcURfuFgwyFdeHpyrii[0] = jtJBXfWzAiQEVqNPCPjvvKiBDzXG.wNmPIrqxSvopfOrohGwvvIHjgXsN.sfKNcxZNYhVUEQJFkfSghGDCgOIxA;
		gGrsxeUtjgcURfuFgwyFdeHpyrii[1] = jtJBXfWzAiQEVqNPCPjvvKiBDzXG.wNmPIrqxSvopfOrohGwvvIHjgXsN.iTcmOgcUdPxgWjsysaeEuKYHdpKf;
		gGrsxeUtjgcURfuFgwyFdeHpyrii[2] = jtJBXfWzAiQEVqNPCPjvvKiBDzXG.wNmPIrqxSvopfOrohGwvvIHjgXsN.gxxdwCGMhsirEJqDRjEsMDIGOeBu;
	}

	public void xCAmkZbFSvMJUGHZqieSrsslhESv()
	{
		string string_ = smethod_1(smethod_0(), "CalFreq.dat");
		if (smethod_2(string_))
		{
			smethod_3(string_);
		}
		string_ = smethod_1(smethod_0(), "CalOpen.dat");
		if (smethod_2(string_))
		{
			smethod_3(string_);
		}
		string_ = smethod_1(smethod_0(), "CalClosed.dat");
		if (smethod_2(string_))
		{
			smethod_3(string_);
		}
		string_ = smethod_1(smethod_0(), "CalRef.dat");
		if (smethod_2(string_))
		{
			smethod_3(string_);
		}
		string_ = smethod_1(smethod_0(), "CalAmp.dat");
		if (smethod_2(string_))
		{
			smethod_3(string_);
		}
		LqqAFpPmCvbgPeTnxjztuAvZLoWIb();
	}

	public void TtyfDqgaeDDOmKZXTVqpvFAESiwzA()
	{
		BinaryFormatter binaryFormatter_ = smethod_4();
		FileStream fileStream = smethod_5(smethod_1(smethod_0(), "CalFreq.dat"), FileMode.OpenOrCreate);
		try
		{
			smethod_6((Stream)fileStream, 0L, SeekOrigin.Begin);
			smethod_7(binaryFormatter_, (Stream)fileStream, (object)aHObJCevTxesdCNKgZOLKlsmpYtub);
			smethod_8((Stream)fileStream);
		}
		finally
		{
			if (fileStream != null)
			{
				smethod_9((IDisposable)fileStream);
			}
		}
		FileStream fileStream2 = smethod_5(smethod_1(smethod_0(), "CalOpen.dat"), FileMode.OpenOrCreate);
		try
		{
			smethod_6((Stream)fileStream2, 0L, SeekOrigin.Begin);
			smethod_7(binaryFormatter_, (Stream)fileStream2, (object)xLkqloKlXSfVEevGmBTovckBBUeyA);
			smethod_8((Stream)fileStream2);
		}
		finally
		{
			if (fileStream2 != null)
			{
				smethod_9((IDisposable)fileStream2);
			}
		}
		FileStream fileStream3 = smethod_5(smethod_1(smethod_0(), "CalClosed.dat"), FileMode.OpenOrCreate);
		try
		{
			smethod_6((Stream)fileStream3, 0L, SeekOrigin.Begin);
			smethod_7(binaryFormatter_, (Stream)fileStream3, (object)QmjenBapJIYwFFNFookEZxgxnJJL);
			smethod_8((Stream)fileStream3);
		}
		finally
		{
			if (fileStream3 != null)
			{
				smethod_9((IDisposable)fileStream3);
			}
		}
		if (WfIxHmJvdcVCcMRJRxxxMysWKWeO != null)
		{
			FileStream fileStream4 = smethod_5(smethod_1(smethod_0(), "CalRef.dat"), FileMode.OpenOrCreate);
			try
			{
				smethod_6((Stream)fileStream4, 0L, SeekOrigin.Begin);
				smethod_7(binaryFormatter_, (Stream)fileStream4, (object)WfIxHmJvdcVCcMRJRxxxMysWKWeO);
				smethod_8((Stream)fileStream4);
			}
			finally
			{
				if (fileStream4 != null)
				{
					smethod_9((IDisposable)fileStream4);
				}
			}
		}
		if (WoyLXwkycuPFPilDiVUjHrYskuFp == null)
		{
			return;
		}
		FileStream fileStream5 = smethod_5(smethod_1(smethod_0(), "CalAmp.dat"), FileMode.OpenOrCreate);
		try
		{
			smethod_6((Stream)fileStream5, 0L, SeekOrigin.Begin);
			smethod_7(binaryFormatter_, (Stream)fileStream5, (object)WoyLXwkycuPFPilDiVUjHrYskuFp);
			smethod_8((Stream)fileStream5);
		}
		finally
		{
			if (fileStream5 != null)
			{
				smethod_9((IDisposable)fileStream5);
			}
		}
	}

	public static hLhOPDkfoqhifhUcZirFByjLAxZiA xTJMVOTTjOcIeMTIqujFRoQGyJyb()
	{
		hLhOPDkfoqhifhUcZirFByjLAxZiA hLhOPDkfoqhifhUcZirFByjLAxZiA2 = new hLhOPDkfoqhifhUcZirFByjLAxZiA();
		try
		{
			BinaryFormatter binaryFormatter_ = smethod_4();
			string string_ = smethod_1(smethod_0(), "CalFreq.dat");
			FileStream fileStream = smethod_5(string_, FileMode.Open);
			try
			{
				smethod_6((Stream)fileStream, 0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.aHObJCevTxesdCNKgZOLKlsmpYtub = (double[])smethod_10(binaryFormatter_, (Stream)fileStream);
			}
			finally
			{
				if (fileStream != null)
				{
					smethod_9((IDisposable)fileStream);
				}
			}
			string_ = smethod_1(smethod_0(), "CalOpen.dat");
			FileStream fileStream2 = smethod_5(string_, FileMode.Open);
			try
			{
				smethod_6((Stream)fileStream2, 0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.xLkqloKlXSfVEevGmBTovckBBUeyA = (List<Complex[]>)smethod_10(binaryFormatter_, (Stream)fileStream2);
			}
			finally
			{
				if (fileStream2 != null)
				{
					smethod_9((IDisposable)fileStream2);
				}
			}
			string_ = smethod_1(smethod_0(), "CalClosed.dat");
			FileStream fileStream3 = smethod_5(string_, FileMode.Open);
			try
			{
				smethod_6((Stream)fileStream3, 0L, SeekOrigin.Begin);
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.QmjenBapJIYwFFNFookEZxgxnJJL = (List<Complex[]>)smethod_10(binaryFormatter_, (Stream)fileStream3);
			}
			finally
			{
				if (fileStream3 != null)
				{
					smethod_9((IDisposable)fileStream3);
				}
			}
			string_ = smethod_1(smethod_0(), "CalRef.dat");
			if (smethod_2(string_))
			{
				FileStream fileStream4 = smethod_5(string_, FileMode.Open);
				try
				{
					smethod_6((Stream)fileStream4, 0L, SeekOrigin.Begin);
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.WfIxHmJvdcVCcMRJRxxxMysWKWeO = (List<Complex[]>)smethod_10(binaryFormatter_, (Stream)fileStream4);
				}
				finally
				{
					if (fileStream4 != null)
					{
						smethod_9((IDisposable)fileStream4);
					}
				}
			}
			string_ = smethod_1(smethod_0(), "CalAmp.dat");
			if (smethod_2(string_))
			{
				FileStream fileStream5 = smethod_5(string_, FileMode.Open);
				try
				{
					smethod_6((Stream)fileStream5, 0L, SeekOrigin.Begin);
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.WoyLXwkycuPFPilDiVUjHrYskuFp = (Complex[])smethod_10(binaryFormatter_, (Stream)fileStream5);
				}
				finally
				{
					if (fileStream5 != null)
					{
						smethod_9((IDisposable)fileStream5);
					}
				}
			}
			return hLhOPDkfoqhifhUcZirFByjLAxZiA2;
		}
		catch
		{
			return new hLhOPDkfoqhifhUcZirFByjLAxZiA();
		}
	}

	private void LqqAFpPmCvbgPeTnxjztuAvZLoWIb()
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

	static string smethod_0()
	{
		return Environment.CurrentDirectory;
	}

	static string smethod_1(string string_0, string string_1)
	{
		return Path.Combine(string_0, string_1);
	}

	static bool smethod_2(string string_0)
	{
		return File.Exists(string_0);
	}

	static void smethod_3(string string_0)
	{
		File.Delete(string_0);
	}

	static BinaryFormatter smethod_4()
	{
		return new BinaryFormatter();
	}

	static FileStream smethod_5(string string_0, FileMode fileMode_0)
	{
		return new FileStream(string_0, fileMode_0);
	}

	static long smethod_6(Stream stream_0, long long_0, SeekOrigin seekOrigin_0)
	{
		return stream_0.Seek(long_0, seekOrigin_0);
	}

	static void smethod_7(BinaryFormatter binaryFormatter_0, Stream stream_0, object object_0)
	{
		binaryFormatter_0.Serialize(stream_0, object_0);
	}

	static void smethod_8(Stream stream_0)
	{
		stream_0.Flush();
	}

	static void smethod_9(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static object smethod_10(BinaryFormatter binaryFormatter_0, Stream stream_0)
	{
		return binaryFormatter_0.Deserialize(stream_0);
	}
}
