
public class DataItem
{
	public int GroupId { get; set; }

	public double Frequency { get; set; }

	public double Value { get; set; }

	public string Identity { get; set; }

	public string Unit { get; set; }

	public string ShortCode { get; set; }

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
