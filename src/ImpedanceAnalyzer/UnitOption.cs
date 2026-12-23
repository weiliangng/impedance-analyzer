using System.Runtime.CompilerServices;

public class UnitOption
{
	[CompilerGenerated]
	private double optionValue;

	[CompilerGenerated]
	private string displayText;

	public double Value
	{
		[CompilerGenerated]
		get
		{
			return optionValue;
		}
		[CompilerGenerated]
		set
		{
			optionValue = value;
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

	public UnitOption(string displayText, double value)
	{
		Value = value;
		DisplayText = displayText;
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
