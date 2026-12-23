using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;

public abstract class SettingsItemBase
{
	public string Id { get; set; }

	public int Index { get; set; }

	public SettingsItemBase()
	{
		Id = Guid.NewGuid().ToString();
		Index = 0;
	}

	public void Save(IDictionary<string, string> settings, int itemIndex, string pathPrefix)
	{
		string baseKey = pathPrefix + "/" + GetSectionName() + "/" + itemIndex + "/";
		foreach (string key in GetPropertyKeys())
		{
			if (settings.ContainsKey(baseKey + key))
			{
				settings[baseKey + key] = GetSettingValue(key);
			}
			else
			{
				settings.Add(baseKey + key, GetSettingValue(key));
			}
		}
	}

	public void Load(IDictionary<string, string> settings, int itemIndex, string pathPrefix)
	{
		string baseKey = pathPrefix + "/" + GetSectionName() + "/" + itemIndex + "/";
		foreach (string key in GetPropertyKeys())
		{
			if (settings.ContainsKey(baseKey + key))
			{
				SetSettingValue(key, settings[baseKey + key]);
			}
		}
	}

	private string GetSettingValue(string key)
	{
		PropertyInfo propertyInfo = FindPropertyByKey(key);
		if ((propertyInfo.PropertyType == typeof(string)))
		{
			return (string)propertyInfo.GetValue(this, null);
		}
		if (!(propertyInfo.PropertyType == typeof(int)))
		{
			if ((propertyInfo.PropertyType == typeof(bool)))
			{
				return propertyInfo.GetValue(this, null).ToString();
			}
			if (!(propertyInfo.PropertyType == typeof(double)))
			{
				if (!(propertyInfo.PropertyType == typeof(Color)))
				{
					throw new InvalidOperationException(("Type: " + propertyInfo.PropertyType.ToString() + " not implemented"));
				}
				return ColorTranslator.ToHtml(((Color)propertyInfo.GetValue(this, null)));
			}
			return propertyInfo.GetValue(this, null).ToString();
		}
		return propertyInfo.GetValue(this, null).ToString();
	}

	private void SetSettingValue(string key, string rawValue)
	{
		PropertyInfo propertyInfo = FindPropertyByKey(key);
		int intValue;
		if ((propertyInfo.PropertyType == typeof(string)))
		{
			propertyInfo.SetValue(this, rawValue, null);
		}
		else if (!(propertyInfo.PropertyType == typeof(int)))
		{
			bool boolValue;
			if (!(propertyInfo.PropertyType == typeof(bool)))
			{
				double doubleValue;
				if (!(propertyInfo.PropertyType == typeof(double)))
				{
					if (!(propertyInfo.PropertyType == typeof(Color)))
					{
						throw new InvalidOperationException(("Type: " + propertyInfo.PropertyType.ToString() + " not implemented"));
					}
					Color color = ColorTranslator.FromHtml(rawValue);
					propertyInfo.SetValue(this, color, null);
				}
				else if (double.TryParse(rawValue, out doubleValue))
				{
					propertyInfo.SetValue(this, doubleValue, null);
				}
			}
			else if (bool.TryParse(rawValue, out boolValue))
			{
				propertyInfo.SetValue(this, boolValue, null);
			}
		}
		else if (int.TryParse(rawValue, out intValue))
		{
			propertyInfo.SetValue(this, intValue, null);
		}
	}

	private PropertyInfo FindPropertyByKey(string key)
	{
		PropertyInfo[] properties = this.GetType().GetProperties();
		foreach (PropertyInfo property in properties)
		{
			object[] attributes = property.GetCustomAttributes(typeof(SettingsKeyAttribute), true);
			for (int attributeIndex = 0; attributeIndex < attributes.Length; attributeIndex++)
			{
				if ((((SettingsKeyAttribute)attributes[attributeIndex]).Key == key))
				{
					return property;
				}
			}
		}
		return null;
	}

	private List<string> GetPropertyKeys()
	{
		List<string> keys = new List<string>();
		PropertyInfo[] properties = this.GetType().GetProperties();
		for (int propertyIndex = 0; propertyIndex < properties.Length; propertyIndex++)
		{
			object[] attributes = properties[propertyIndex].GetCustomAttributes(typeof(SettingsKeyAttribute), true);
			for (int attributeIndex = 0; attributeIndex < attributes.Length; attributeIndex++)
			{
				SettingsKeyAttribute attribute = (SettingsKeyAttribute)attributes[attributeIndex];
				keys.Add(attribute.Key);
			}
		}
		return keys;
	}

	private string GetSectionName()
	{
		return ((SettingsKeyAttribute)Attribute.GetCustomAttribute(this.GetType(), typeof(SettingsKeyAttribute))).Key;
	}
}
