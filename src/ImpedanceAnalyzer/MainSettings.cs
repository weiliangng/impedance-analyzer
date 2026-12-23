
[SettingsKeyAttribute(Key = "MainSettings")]
public class MainSettings : SettingsItemBase
{
	[SettingsKeyAttribute(Key = "StartFrequency")]
	public double StartFrequency { get; set; }

	[SettingsKeyAttribute(Key = "StopFrequency")]
	public double StopFrequency { get; set; }

	[SettingsKeyAttribute(Key = "CenterFrequency")]
	public double CenterFrequency { get; set; }

	[SettingsKeyAttribute(Key = "SpanFrequency")]
	public double SpanFrequency { get; set; }

	[SettingsKeyAttribute(Key = "MaxAmplitudeIndex")]
	public int MaxAmplitudeIndex { get; set; }

	[SettingsKeyAttribute(Key = "Samples")]
	public int Samples { get; set; }

	[SettingsKeyAttribute(Key = "UseCalibration")]
	public bool UseCalibration { get; set; }

	[SettingsKeyAttribute(Key = "UsePhaseCompensation")]
	public bool UsePhaseCompensation { get; set; }

	[SettingsKeyAttribute(Key = "CalibrationStart")]
	public double CalibrationStart { get; set; }

	[SettingsKeyAttribute(Key = "CalibrationEnd")]
	public double CalibrationEnd { get; set; }

	[SettingsKeyAttribute(Key = "IsReferenceCalibration")]
	public bool IsReferenceCalibration { get; set; }

	[SettingsKeyAttribute(Key = "Shunt1Limit")]
	public double Shunt1Limit { get; set; }

	[SettingsKeyAttribute(Key = "Shunt2Limit")]
	public double Shunt2Limit { get; set; }

	[SettingsKeyAttribute(Key = "Shunt0")]
	public double Shunt0 { get; set; }

	[SettingsKeyAttribute(Key = "Shunt1")]
	public double Shunt1 { get; set; }

	[SettingsKeyAttribute(Key = "Shunt2")]
	public double Shunt2 { get; set; }

	[SettingsKeyAttribute(Key = "Speed")]
	public int Speed { get; set; }

	[SettingsKeyAttribute(Key = "Reference")]
	public double Reference { get; set; }

	[SettingsKeyAttribute(Key = "UseActivePlugIn")]
	public bool UseActivePlugIn { get; set; }

	[SettingsKeyAttribute(Key = "PassiveShunt")]
	public double PassiveShunt { get; set; }

	[SettingsKeyAttribute(Key = "Gain")]
	public double Gain { get; set; }
}
