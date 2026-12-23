using System;
using System.Collections.Generic;

public abstract class SettingsList<T> : List<T> where T : SettingsItemBase, new()
{
	public void Load(IDictionary<string, string> settings)
	{
		string prefix = GetConfigSection();
		string key = prefix + "/count";
		if (settings.ContainsKey(key) && int.TryParse(settings[key], out int count))
		{
			for (int i = 1; i <= count; i++)
			{
				T item = new T();
				item.Load(settings, i, prefix);
				Add(item);
			}
		}
	}

	public void Save(IDictionary<string, string> settings)
	{
		int index = 1;
		string prefix = GetConfigSection();
		string key = prefix + "/count";
		if (!settings.ContainsKey(key))
		{
			settings.Add(key, base.Count.ToString());
		}
		else
		{
			settings[key] = base.Count.ToString();
		}
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Save(settings, index++, prefix);
		}
	}

	private string GetConfigSection()
	{
		SettingsKeyAttribute attribute = (SettingsKeyAttribute)Attribute.GetCustomAttribute(GetType(), typeof(SettingsKeyAttribute));
		return attribute.Key;
	}
}
