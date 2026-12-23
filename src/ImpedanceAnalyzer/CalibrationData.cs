using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;

public class CalibrationData
{
	private const string CalibrationFilePrefix = "Cal";

	private const string CalibrationFileExtension = ".dat";

	[CompilerGenerated]
	private double[] frequencies;

	[CompilerGenerated]
	private List<Complex[]> openCalibration;

	[CompilerGenerated]
	private List<Complex[]> shortCalibration;

	[CompilerGenerated]
	private List<Complex[]> referenceCalibration;

	[CompilerGenerated]
	private Complex[] amplitudeCalibration;

	public double[] ShuntResistances = new double[3];

	public double Gain = 16.0;

	public double[] Frequencies
	{
		[CompilerGenerated]
		get
		{
			return frequencies;
		}
		[CompilerGenerated]
		set
		{
			frequencies = value;
		}
	}

	public List<Complex[]> OpenCalibration
	{
		[CompilerGenerated]
		get
		{
			return openCalibration;
		}
		[CompilerGenerated]
		set
		{
			openCalibration = value;
		}
	}

	public List<Complex[]> ShortCalibration
	{
		[CompilerGenerated]
		get
		{
			return shortCalibration;
		}
		[CompilerGenerated]
		set
		{
			shortCalibration = value;
		}
	}

	public List<Complex[]> ReferenceCalibration
	{
		[CompilerGenerated]
		get
		{
			return referenceCalibration;
		}
		[CompilerGenerated]
		set
		{
			referenceCalibration = value;
		}
	}

	public Complex[] AmplitudeCalibration
	{
		[CompilerGenerated]
		get
		{
			return amplitudeCalibration;
		}
		[CompilerGenerated]
		set
		{
			amplitudeCalibration = value;
		}
	}

	private CalibrationData()
	{
		ResetCalibration();
		ShuntResistances[0] = AppSettings.Main.Shunt0;
		ShuntResistances[1] = AppSettings.Main.Shunt1;
		ShuntResistances[2] = AppSettings.Main.Shunt2;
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
			binaryFormatter_.Serialize(((Stream)fileStream), ((object)Frequencies));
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
			binaryFormatter_.Serialize(((Stream)fileStream2), ((object)OpenCalibration));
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
			binaryFormatter_.Serialize(((Stream)fileStream3), ((object)ShortCalibration));
			((Stream)fileStream3).Flush();
		}
		finally
		{
			if (fileStream3 != null)
			{
				((IDisposable)fileStream3).Dispose();
			}
		}
		if (ReferenceCalibration != null)
		{
			FileStream fileStream4 = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalRef.dat"), FileMode.OpenOrCreate);
			try
			{
				((Stream)fileStream4).Seek(0L, SeekOrigin.Begin);
				binaryFormatter_.Serialize(((Stream)fileStream4), ((object)ReferenceCalibration));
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
		if (AmplitudeCalibration == null)
		{
			return;
		}
		FileStream fileStream5 = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalAmp.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)fileStream5).Seek(0L, SeekOrigin.Begin);
			binaryFormatter_.Serialize(((Stream)fileStream5), ((object)AmplitudeCalibration));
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
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.Frequencies = (double[])binaryFormatter_.Deserialize(((Stream)fileStream));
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
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.OpenCalibration = (List<Complex[]>)binaryFormatter_.Deserialize(((Stream)fileStream2));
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
				hLhOPDkfoqhifhUcZirFByjLAxZiA2.ShortCalibration = (List<Complex[]>)binaryFormatter_.Deserialize(((Stream)fileStream3));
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
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.ReferenceCalibration = (List<Complex[]>)binaryFormatter_.Deserialize(((Stream)fileStream4));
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
					hLhOPDkfoqhifhUcZirFByjLAxZiA2.AmplitudeCalibration = (Complex[])binaryFormatter_.Deserialize(((Stream)fileStream5));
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
		Frequencies = null;
		AmplitudeCalibration = null;
		OpenCalibration = new List<Complex[]>();
		ShortCalibration = new List<Complex[]>();
		ReferenceCalibration = new List<Complex[]>();
		for (int i = 0; i < 3; i++)
		{
			OpenCalibration.Add(new Complex[1] { 0 });
			ShortCalibration.Add(new Complex[1] { 0 });
			ReferenceCalibration.Add(new Complex[1] { 0 });
		}
	}
}
