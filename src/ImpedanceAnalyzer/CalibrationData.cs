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
		string path = Path.Combine(Environment.CurrentDirectory, "CalFreq.dat");
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		path = Path.Combine(Environment.CurrentDirectory, "CalOpen.dat");
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		path = Path.Combine(Environment.CurrentDirectory, "CalClosed.dat");
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		path = Path.Combine(Environment.CurrentDirectory, "CalRef.dat");
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		path = Path.Combine(Environment.CurrentDirectory, "CalAmp.dat");
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		ResetCalibration();
	}

	public void SaveCalibrationFiles()
	{
		BinaryFormatter formatter = new BinaryFormatter();
		FileStream frequencyStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalFreq.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)frequencyStream).Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(((Stream)frequencyStream), ((object)Frequencies));
			((Stream)frequencyStream).Flush();
		}
		finally
		{
			if (frequencyStream != null)
			{
				((IDisposable)frequencyStream).Dispose();
			}
		}
		FileStream openStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalOpen.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)openStream).Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(((Stream)openStream), ((object)OpenCalibration));
			((Stream)openStream).Flush();
		}
		finally
		{
			if (openStream != null)
			{
				((IDisposable)openStream).Dispose();
			}
		}
		FileStream shortStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalClosed.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)shortStream).Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(((Stream)shortStream), ((object)ShortCalibration));
			((Stream)shortStream).Flush();
		}
		finally
		{
			if (shortStream != null)
			{
				((IDisposable)shortStream).Dispose();
			}
		}
		if (ReferenceCalibration != null)
		{
			FileStream referenceStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalRef.dat"), FileMode.OpenOrCreate);
			try
			{
				((Stream)referenceStream).Seek(0L, SeekOrigin.Begin);
				formatter.Serialize(((Stream)referenceStream), ((object)ReferenceCalibration));
				((Stream)referenceStream).Flush();
			}
			finally
			{
				if (referenceStream != null)
				{
					((IDisposable)referenceStream).Dispose();
				}
			}
		}
		if (AmplitudeCalibration == null)
		{
			return;
		}
		FileStream amplitudeStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalAmp.dat"), FileMode.OpenOrCreate);
		try
		{
			((Stream)amplitudeStream).Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(((Stream)amplitudeStream), ((object)AmplitudeCalibration));
			((Stream)amplitudeStream).Flush();
		}
		finally
		{
			if (amplitudeStream != null)
			{
				((IDisposable)amplitudeStream).Dispose();
			}
		}
	}

	public static CalibrationData LoadCalibrationFiles()
	{
		CalibrationData calibration = new CalibrationData();
		try
		{
			BinaryFormatter formatter = new BinaryFormatter();
			string path = Path.Combine(Environment.CurrentDirectory, "CalFreq.dat");
			FileStream frequencyStream = new FileStream(path, FileMode.Open);
			try
			{
				((Stream)frequencyStream).Seek(0L, SeekOrigin.Begin);
				calibration.Frequencies = (double[])formatter.Deserialize(((Stream)frequencyStream));
			}
			finally
			{
				if (frequencyStream != null)
				{
					((IDisposable)frequencyStream).Dispose();
				}
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalOpen.dat");
			FileStream openStream = new FileStream(path, FileMode.Open);
			try
			{
				((Stream)openStream).Seek(0L, SeekOrigin.Begin);
				calibration.OpenCalibration = (List<Complex[]>)formatter.Deserialize(((Stream)openStream));
			}
			finally
			{
				if (openStream != null)
				{
					((IDisposable)openStream).Dispose();
				}
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalClosed.dat");
			FileStream shortStream = new FileStream(path, FileMode.Open);
			try
			{
				((Stream)shortStream).Seek(0L, SeekOrigin.Begin);
				calibration.ShortCalibration = (List<Complex[]>)formatter.Deserialize(((Stream)shortStream));
			}
			finally
			{
				if (shortStream != null)
				{
					((IDisposable)shortStream).Dispose();
				}
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalRef.dat");
			if (File.Exists(path))
			{
				FileStream referenceStream = new FileStream(path, FileMode.Open);
				try
				{
					((Stream)referenceStream).Seek(0L, SeekOrigin.Begin);
					calibration.ReferenceCalibration = (List<Complex[]>)formatter.Deserialize(((Stream)referenceStream));
				}
				finally
				{
					if (referenceStream != null)
					{
						((IDisposable)referenceStream).Dispose();
					}
				}
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalAmp.dat");
			if (File.Exists(path))
			{
				FileStream amplitudeStream = new FileStream(path, FileMode.Open);
				try
				{
					((Stream)amplitudeStream).Seek(0L, SeekOrigin.Begin);
					calibration.AmplitudeCalibration = (Complex[])formatter.Deserialize(((Stream)amplitudeStream));
				}
				finally
				{
					if (amplitudeStream != null)
					{
						((IDisposable)amplitudeStream).Dispose();
					}
				}
			}
			return calibration;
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
