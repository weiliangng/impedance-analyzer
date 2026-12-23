using System.Drawing;
using System.Runtime.CompilerServices;

[SettingsKeyAttribute(Key = "ChartSetting")]
public class ChartSetting : SettingsItemBase
{
	[CompilerGenerated]
	private string identity;

	[CompilerGenerated]
	private int groupId;

	[CompilerGenerated]
	private string shortCode;

	[CompilerGenerated]
	private bool enabled;

	[CompilerGenerated]
	private Color color;

	[CompilerGenerated]
	private int width;

	[CompilerGenerated]
	private int maxScaleIndex;

	[CompilerGenerated]
	private int minScaleIndex;

	[CompilerGenerated]
	private int linLogIndex;

	[CompilerGenerated]
	private int leftRightIndex;

	[CompilerGenerated]
	private bool plotNegative;

	[SettingsKeyAttribute(Key = "Identity")]
	public string Identity
	{
		[CompilerGenerated]
		get
		{
			return identity;
		}
		[CompilerGenerated]
		set
		{
			identity = value;
		}
	}

	[SettingsKeyAttribute(Key = "GroupId")]
	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return groupId;
		}
		[CompilerGenerated]
		set
		{
			groupId = value;
		}
	}

	[SettingsKeyAttribute(Key = "ShortCode")]
	public string ShortCode
	{
		[CompilerGenerated]
		get
		{
			return shortCode;
		}
		[CompilerGenerated]
		set
		{
			shortCode = value;
		}
	}

	[SettingsKeyAttribute(Key = "Enabled")]
	public bool Enabled
	{
		[CompilerGenerated]
		get
		{
			return enabled;
		}
		[CompilerGenerated]
		set
		{
			enabled = value;
		}
	}

	[SettingsKeyAttribute(Key = "Color")]
	public Color Color
	{
		[CompilerGenerated]
		get
		{
			return color;
		}
		[CompilerGenerated]
		set
		{
			color = value;
		}
	}

	[SettingsKeyAttribute(Key = "Width")]
	public int Width
	{
		[CompilerGenerated]
		get
		{
			return width;
		}
		[CompilerGenerated]
		set
		{
			width = value;
		}
	}

	[SettingsKeyAttribute(Key = "MaxScaleIndex")]
	public int MaxScaleIndex
	{
		[CompilerGenerated]
		get
		{
			return maxScaleIndex;
		}
		[CompilerGenerated]
		set
		{
			maxScaleIndex = value;
		}
	}

	[SettingsKeyAttribute(Key = "MinScaleIndex")]
	public int MinScaleIndex
	{
		[CompilerGenerated]
		get
		{
			return minScaleIndex;
		}
		[CompilerGenerated]
		set
		{
			minScaleIndex = value;
		}
	}

	[SettingsKeyAttribute(Key = "LinLogIndex")]
	public int LinLogIndex
	{
		[CompilerGenerated]
		get
		{
			return linLogIndex;
		}
		[CompilerGenerated]
		set
		{
			linLogIndex = value;
		}
	}

	[SettingsKeyAttribute(Key = "LeftRightIndex")]
	public int LeftRightIndex
	{
		[CompilerGenerated]
		get
		{
			return leftRightIndex;
		}
		[CompilerGenerated]
		set
		{
			leftRightIndex = value;
		}
	}

	[SettingsKeyAttribute(Key = "PlotNegative")]
	public bool PlotNegative
	{
		[CompilerGenerated]
		get
		{
			return plotNegative;
		}
		[CompilerGenerated]
		set
		{
			plotNegative = value;
		}
	}

	public ChartSetting()
	{
		ResetDefaults();
	}

	public ChartSetting(string string_0)
	{
		Identity = string_0;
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
