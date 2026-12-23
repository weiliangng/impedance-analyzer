using System.Collections.Generic;

public static class AppSettings
{
	private static MainSettings mainSettings;

	private static ChartSettingList chartSettings;

	internal static IDictionary<string, string> configValues;

	public static ChartSettingList Charts => chartSettings;

	public static MainSettings Main => mainSettings;

	static AppSettings()
	{
		configValues = new Dictionary<string, string>();
		chartSettings = new ChartSettingList();
		mainSettings = new MainSettings();
		LoadFromConfig();
	}

	public static void LoadFromConfig()
	{
		configValues = AppConfigFile.GetAllSettings();
		chartSettings.Load(configValues);
		mainSettings.Load(configValues, 0, "main");
	}

	public static void SaveToConfig()
	{
		chartSettings.Save(configValues);
		mainSettings.Save(configValues, 0, "main");
		AppConfigFile.SaveAllSettings(configValues);
	}
}
