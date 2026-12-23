using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

public abstract class SettingsItemBase
{
	[CompilerGenerated]
	private string id;

	[CompilerGenerated]
	private int index;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return id;
		}
		[CompilerGenerated]
		set
		{
			id = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return index;
		}
		[CompilerGenerated]
		set
		{
			index = value;
		}
	}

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
		if ((propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(string).TypeHandle)))
		{
			return (string)propertyInfo.GetValue(((object)this), ((object[])null));
		}
		if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(int).TypeHandle)))
		{
			if ((propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(bool).TypeHandle)))
			{
				return propertyInfo.GetValue(((object)this), ((object[])null)).ToString();
			}
			if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(double).TypeHandle)))
			{
				if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(Color).TypeHandle)))
				{
					throw new InvalidOperationException(("Type: " + ((object)propertyInfo.PropertyType).ToString() + " not implemented"));
				}
				return ColorTranslator.ToHtml(((Color)propertyInfo.GetValue(((object)this), ((object[])null))));
			}
			return propertyInfo.GetValue(((object)this), ((object[])null)).ToString();
		}
		return propertyInfo.GetValue(((object)this), ((object[])null)).ToString();
	}

	private void SetSettingValue(string key, string rawValue)
	{
		PropertyInfo propertyInfo = FindPropertyByKey(key);
		int intValue;
		if ((propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(string).TypeHandle)))
		{
			propertyInfo.SetValue(((object)this), ((object)rawValue), ((object[])null));
		}
		else if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(int).TypeHandle)))
		{
			bool boolValue;
			if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(bool).TypeHandle)))
			{
				double doubleValue;
				if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(double).TypeHandle)))
				{
					if (!(propertyInfo.PropertyType == Type.GetTypeFromHandle(typeof(Color).TypeHandle)))
					{
						throw new InvalidOperationException(("Type: " + ((object)propertyInfo.PropertyType).ToString() + " not implemented"));
					}
					Color color = ColorTranslator.FromHtml(rawValue);
					propertyInfo.SetValue(((object)this), ((object)color), ((object[])null));
				}
				else if (double.TryParse(rawValue, out doubleValue))
				{
					propertyInfo.SetValue(((object)this), ((object)doubleValue), ((object[])null));
				}
			}
			else if (bool.TryParse(rawValue, out boolValue))
			{
				propertyInfo.SetValue(((object)this), ((object)boolValue), ((object[])null));
			}
		}
		else if (int.TryParse(rawValue, out intValue))
		{
			propertyInfo.SetValue(((object)this), ((object)intValue), ((object[])null));
		}
	}

	private PropertyInfo FindPropertyByKey(string key)
	{
		PropertyInfo[] properties = ((object)this).GetType().GetProperties();
		foreach (PropertyInfo property in properties)
		{
			object[] attributes = ((MemberInfo)property).GetCustomAttributes(Type.GetTypeFromHandle(typeof(SettingsKeyAttribute).TypeHandle), true);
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
		PropertyInfo[] properties = ((object)this).GetType().GetProperties();
		for (int propertyIndex = 0; propertyIndex < properties.Length; propertyIndex++)
		{
			object[] attributes = ((MemberInfo)properties[propertyIndex]).GetCustomAttributes(Type.GetTypeFromHandle(typeof(SettingsKeyAttribute).TypeHandle), true);
			for (int attributeIndex = 0; attributeIndex < attributes.Length; attributeIndex++)
			{
				SettingsKeyAttribute attribute = (SettingsKeyAttribute)attributes[attributeIndex];
				keys.Add(attribute.Key);
			}
		}
		return keys;
	}

	private IDictionary<string, object> GetReadableProperties()
	{
		return (from property in ((object)this).GetType().GetProperties()
			where property.CanRead
			select property).ToDictionary((PropertyInfo property) => ((MemberInfo)property).Name, (PropertyInfo property) => property.GetValue(((object)this), ((object[])null)));
	}

	private string GetSectionName()
	{
		return ((SettingsKeyAttribute)Attribute.GetCustomAttribute(((MemberInfo)((object)this).GetType()), Type.GetTypeFromHandle(typeof(SettingsKeyAttribute).TypeHandle))).Key;
	}

	[CompilerGenerated]
	private object GetPropertyValue(PropertyInfo propertyInfo)
	{
		return propertyInfo.GetValue(((object)this), ((object[])null));
	}
}
