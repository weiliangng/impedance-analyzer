using System.Linq;

[SettingsKeyAttribute(Key = "ChartSettingList")]
public class ChartSettingList : SettingsList<ChartSetting>
{
	public ChartSetting FindByIdentity(string identity)
	{
		return this.FirstOrDefault((ChartSetting setting) => (setting.Identity == identity));
	}
}
