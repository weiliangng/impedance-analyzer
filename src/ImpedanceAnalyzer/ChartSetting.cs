using System.Drawing;

[SettingsKeyAttribute(Key = "ChartSetting")]
public class ChartSetting : SettingsItemBase
{
	[SettingsKeyAttribute(Key = "Identity")]
	public string Identity { get; set; }

	[SettingsKeyAttribute(Key = "GroupId")]
	public int GroupId { get; set; }

	[SettingsKeyAttribute(Key = "ShortCode")]
	public string ShortCode { get; set; }

	[SettingsKeyAttribute(Key = "Enabled")]
	public bool Enabled { get; set; }

	[SettingsKeyAttribute(Key = "Color")]
	public Color Color { get; set; }

	[SettingsKeyAttribute(Key = "Width")]
	public int Width { get; set; }

	[SettingsKeyAttribute(Key = "MaxScaleIndex")]
	public int MaxScaleIndex { get; set; }

	[SettingsKeyAttribute(Key = "MinScaleIndex")]
	public int MinScaleIndex { get; set; }

	[SettingsKeyAttribute(Key = "LinLogIndex")]
	public int LinLogIndex { get; set; }

	[SettingsKeyAttribute(Key = "LeftRightIndex")]
	public int LeftRightIndex { get; set; }

	[SettingsKeyAttribute(Key = "PlotNegative")]
	public bool PlotNegative { get; set; }

	public ChartSetting()
	{
		ResetDefaults();
	}

	public ChartSetting(string identity)
	{
		Identity = identity;
		ResetDefaults();
	}

	private void ResetDefaults()
	{
		Color = Color.LightGray;
		GroupId = 0;
		Enabled = false;
		LeftRightIndex = 0;
		LinLogIndex = 0;
		MinScaleIndex = 0;
		MaxScaleIndex = 0;
		ShortCode = "n/a";
		Width = 2;
		PlotNegative = true;
	}
}
