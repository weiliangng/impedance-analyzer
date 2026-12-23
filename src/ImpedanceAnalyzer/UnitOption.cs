using System.Runtime.CompilerServices;

public class UnitOption
{
	[CompilerGenerated]
	private double value;

	[CompilerGenerated]
	private string displayText;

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

	public string DisplayText
	{
		[CompilerGenerated]
		get
		{
			return displayText;
		}
		[CompilerGenerated]
		set
		{
			displayText = value;
		}
	}

	public UnitOption(string string_0, double double_0)
	{
		Value = double_0;
		DisplayText = string_0;
	}

	public virtual string GetDisplayText()
	{
		return DisplayText;
	}

	public override string ToString()
	{
		return DisplayText;
	}
}
