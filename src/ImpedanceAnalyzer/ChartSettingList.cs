using System.Linq;
using System.Runtime.CompilerServices;

[SettingsKeyAttribute(Key = "ChartSettingList")]
public class ChartSettingList : SettingsList<ChartSetting>
{
	[CompilerGenerated]
	private sealed class guMPBSjtviFEzaVQRanmMAFesGNO
	{
		public string RBnBGDkemGInugdfjPWsqDxEmqaBA;

		internal bool MatchesIdentity(ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0)
		{
			return StringEquals(qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity, RBnBGDkemGInugdfjPWsqDxEmqaBA);
		}

		internal static bool StringEquals(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	public ChartSetting FindByIdentity(string string_0)
	{
		return this.FirstOrDefault((ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0) => guMPBSjtviFEzaVQRanmMAFesGNO.StringEquals(qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity, string_0));
	}
}
