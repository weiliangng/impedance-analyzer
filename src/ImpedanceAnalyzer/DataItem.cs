using System.Runtime.CompilerServices;

public class DataItem
{
	[CompilerGenerated]
	private int groupId;

	[CompilerGenerated]
	private double frequency;

	[CompilerGenerated]
	private double itemValue;

	[CompilerGenerated]
	private string identity;

	[CompilerGenerated]
	private string unit;

	[CompilerGenerated]
	private string shortCode;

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

	public double Frequency
	{
		[CompilerGenerated]
		get
		{
			return frequency;
		}
		[CompilerGenerated]
		set
		{
			frequency = value;
		}
	}

	public double Value
	{
		[CompilerGenerated]
		get
		{
			return itemValue;
		}
		[CompilerGenerated]
		set
		{
			itemValue = value;
		}
	}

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

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return unit;
		}
		[CompilerGenerated]
		set
		{
			unit = value;
		}
	}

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

	public DataItem(double frequency, double value, string identity, string unit, string shortCode, int groupId)
	{
		Frequency = frequency;
		Value = value;
		Identity = identity;
		Unit = unit;
		ShortCode = shortCode;
		GroupId = groupId;
	}
}
