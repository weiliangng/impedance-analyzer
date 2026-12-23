using System.Linq;
using System.Runtime.CompilerServices;

[SettingsKeyAttribute(Key = "ChartSettingList")]
public class ChartSettingList : SettingsList<ChartSetting>
{
	[CompilerGenerated]
	private sealed class IdentityMatcher
	{
		public string identity;

		internal bool MatchesIdentity(ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0)
		{
			return (qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity == identity);
		}
	}

	public ChartSetting FindByIdentity(string string_0)
	{
		return this.FirstOrDefault((ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0) => (qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity == string_0));
	}
}
