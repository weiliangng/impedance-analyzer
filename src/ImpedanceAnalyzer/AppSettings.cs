using System.Collections.Generic;

public static class AppSettings
{
	private static MainSettings mainSettings;

	private static ChartSettingList chartSettings;

	internal static IDictionary<string, string> SnBdTRDgUSfnVCgdOtOqcnZxYMht;

	public static ChartSettingList Charts => chartSettings;

	public static MainSettings Main => mainSettings;

	static AppSettings()
	{
		SnBdTRDgUSfnVCgdOtOqcnZxYMht = new Dictionary<string, string>();
		chartSettings = new ChartSettingList();
		mainSettings = new MainSettings();
		LoadFromConfig();
	}

	public static void LoadFromConfig()
	{
		SnBdTRDgUSfnVCgdOtOqcnZxYMht = AppConfigFile.plKeIHRsTQLFzbYnpAaVRPqJPSUU();
		chartSettings.Load(SnBdTRDgUSfnVCgdOtOqcnZxYMht);
		mainSettings.Load(SnBdTRDgUSfnVCgdOtOqcnZxYMht, 0, "main");
	}

	public static void SaveToConfig()
	{
		chartSettings.Save(SnBdTRDgUSfnVCgdOtOqcnZxYMht);
		mainSettings.Save(SnBdTRDgUSfnVCgdOtOqcnZxYMht, 0, "main");
		AppConfigFile.DQHCKIFaqfgEfSdwppjvIjbfKUGZA(SnBdTRDgUSfnVCgdOtOqcnZxYMht);
	}
}
