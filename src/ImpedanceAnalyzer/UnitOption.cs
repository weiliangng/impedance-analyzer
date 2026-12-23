
public class UnitOption
{
	public double Value { get; set; }

	public string DisplayText { get; set; }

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
