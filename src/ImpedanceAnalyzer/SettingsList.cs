using System;
using System.Collections.Generic;
using System.Reflection;

public abstract class SettingsList<T> : List<T> where T : SettingsItemBase, new()
{
	public void Load(IDictionary<string, string> idictionary_0)
	{
		string prefix = GetConfigSection();
		string key = prefix + "/count";
		if (idictionary_0.ContainsKey(key) && int.TryParse(idictionary_0[key], out int result))
		{
			for (int i = 1; i <= result; i++)
			{
				T val = new T();
				val.Load(idictionary_0, i, prefix);
				Add(val);
			}
		}
	}

	public void Save(IDictionary<string, string> idictionary_0)
	{
		int num = 1;
		string prefix = GetConfigSection();
		string key = prefix + "/count";
		if (!idictionary_0.ContainsKey(key))
		{
			idictionary_0.Add(key, base.Count.ToString());
		}
		else
		{
			idictionary_0[key] = base.Count.ToString();
		}
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Save(idictionary_0, num++, prefix);
		}
	}

	private string GetConfigSection()
	{
		SettingsKeyAttribute attribute = (SettingsKeyAttribute)Attribute.GetCustomAttribute(GetType(), typeof(SettingsKeyAttribute));
		return attribute.Key;
	}
}
