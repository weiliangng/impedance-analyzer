using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.Serialization.Formatters.Binary;

public class CalibrationData
{
	public double[] ShuntResistances = new double[3];

	public double Gain = 16.0;

	public double[] Frequencies { get; set; }

	public List<Complex[]> OpenCalibration { get; set; }

	public List<Complex[]> ShortCalibration { get; set; }

	public List<Complex[]> ReferenceCalibration { get; set; }

	public Complex[] AmplitudeCalibration { get; set; }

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
		using (FileStream frequencyStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalFreq.dat"), FileMode.OpenOrCreate))
		{
			frequencyStream.Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(frequencyStream, Frequencies);
			frequencyStream.Flush();
		}
		using (FileStream openStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalOpen.dat"), FileMode.OpenOrCreate))
		{
			openStream.Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(openStream, OpenCalibration);
			openStream.Flush();
		}
		using (FileStream shortStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalClosed.dat"), FileMode.OpenOrCreate))
		{
			shortStream.Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(shortStream, ShortCalibration);
			shortStream.Flush();
		}
		if (ReferenceCalibration != null)
		{
			using (FileStream referenceStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalRef.dat"), FileMode.OpenOrCreate))
			{
				referenceStream.Seek(0L, SeekOrigin.Begin);
				formatter.Serialize(referenceStream, ReferenceCalibration);
				referenceStream.Flush();
			}
		}
		if (AmplitudeCalibration == null)
		{
			return;
		}
		using (FileStream amplitudeStream = new FileStream(Path.Combine(Environment.CurrentDirectory, "CalAmp.dat"), FileMode.OpenOrCreate))
		{
			amplitudeStream.Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(amplitudeStream, AmplitudeCalibration);
			amplitudeStream.Flush();
		}
	}

	public static CalibrationData LoadCalibrationFiles()
	{
		CalibrationData calibration = new CalibrationData();
		try
		{
			BinaryFormatter formatter = new BinaryFormatter();
			string path = Path.Combine(Environment.CurrentDirectory, "CalFreq.dat");
			using (FileStream frequencyStream = new FileStream(path, FileMode.Open))
			{
				frequencyStream.Seek(0L, SeekOrigin.Begin);
				calibration.Frequencies = (double[])formatter.Deserialize(frequencyStream);
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalOpen.dat");
			using (FileStream openStream = new FileStream(path, FileMode.Open))
			{
				openStream.Seek(0L, SeekOrigin.Begin);
				calibration.OpenCalibration = (List<Complex[]>)formatter.Deserialize(openStream);
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalClosed.dat");
			using (FileStream shortStream = new FileStream(path, FileMode.Open))
			{
				shortStream.Seek(0L, SeekOrigin.Begin);
				calibration.ShortCalibration = (List<Complex[]>)formatter.Deserialize(shortStream);
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalRef.dat");
			if (File.Exists(path))
			{
				using (FileStream referenceStream = new FileStream(path, FileMode.Open))
				{
					referenceStream.Seek(0L, SeekOrigin.Begin);
					calibration.ReferenceCalibration = (List<Complex[]>)formatter.Deserialize(referenceStream);
				}
			}
			path = Path.Combine(Environment.CurrentDirectory, "CalAmp.dat");
			if (File.Exists(path))
			{
				using (FileStream amplitudeStream = new FileStream(path, FileMode.Open))
				{
					amplitudeStream.Seek(0L, SeekOrigin.Begin);
					calibration.AmplitudeCalibration = (Complex[])formatter.Deserialize(amplitudeStream);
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
