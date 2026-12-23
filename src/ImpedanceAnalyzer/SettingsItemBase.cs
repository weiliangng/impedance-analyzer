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
		Type propertyType = propertyInfo.PropertyType;
		if (propertyType == typeof(string))
		{
			return (string)propertyInfo.GetValue(this, null);
		}
		if (propertyType == typeof(bool) || propertyType == typeof(int) || propertyType == typeof(double))
		{
			return propertyInfo.GetValue(this, null).ToString();
		}
		if (propertyType == typeof(Color))
		{
			return ColorTranslator.ToHtml((Color)propertyInfo.GetValue(this, null));
		}
		throw new InvalidOperationException("Type: " + propertyType.ToString() + " not implemented");
	}

	private void SetSettingValue(string key, string rawValue)
	{
		PropertyInfo propertyInfo = FindPropertyByKey(key);
		Type propertyType = propertyInfo.PropertyType;
		if (propertyType == typeof(string))
		{
			propertyInfo.SetValue(this, rawValue, null);
		}
		else if (propertyType == typeof(int))
		{
			if (int.TryParse(rawValue, out int intValue))
			{
				propertyInfo.SetValue(this, intValue, null);
			}
		}
		else if (propertyType == typeof(bool))
		{
			if (bool.TryParse(rawValue, out bool boolValue))
			{
				propertyInfo.SetValue(this, boolValue, null);
			}
		}
		else if (propertyType == typeof(double))
		{
			if (double.TryParse(rawValue, out double doubleValue))
			{
				propertyInfo.SetValue(this, doubleValue, null);
			}
		}
		else if (propertyType == typeof(Color))
		{
			Color color = ColorTranslator.FromHtml(rawValue);
			propertyInfo.SetValue(this, color, null);
		}
		else
		{
			throw new InvalidOperationException("Type: " + propertyType.ToString() + " not implemented");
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
				if (((SettingsKeyAttribute)attributes[attributeIndex]).Key == key)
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
