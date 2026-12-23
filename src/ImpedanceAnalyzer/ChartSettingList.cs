using System.Linq;
using System.Runtime.CompilerServices;

[SettingsKeyAttribute(Key = "ChartSettingList")]
public class ChartSettingList : SettingsList<ChartSetting>
{
	[CompilerGenerated]
	private sealed class guMPBSjtviFEzaVQRanmMAFesGNO
	{
		public string RBnBGDkemGInugdfjPWsqDxEmqaBA;

		internal bool NnvOswUwnABvceHiZLelFtNXrlhp(ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0)
		{
			return smethod_0(qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity, RBnBGDkemGInugdfjPWsqDxEmqaBA);
		}

		internal static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	public ChartSetting mXWgkoeomTHQHeDvVAAACAPmnccwA(string string_0)
	{
		return this.FirstOrDefault((ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0) => guMPBSjtviFEzaVQRanmMAFesGNO.smethod_0(qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity, string_0));
	}
}
