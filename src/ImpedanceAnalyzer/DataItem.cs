using System.Runtime.CompilerServices;

public class DataItem
{
	[CompilerGenerated]
	private int groupId;

	[CompilerGenerated]
	private double frequency;

	[CompilerGenerated]
	private double value;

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
			return value;
		}
		[CompilerGenerated]
		set
		{
			value = value;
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

	public DataItem(double double_0, double double_1, string string_0, string string_1, string string_2, int int_0)
	{
		Frequency = double_0;
		Value = double_1;
		Identity = string_0;
		Unit = string_1;
		ShortCode = string_2;
		GroupId = int_0;
	}
}
