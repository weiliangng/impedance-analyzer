using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

public abstract class SettingsItemBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class MxaILqwHelaDYkGgqPtMWvDgnKGu
	{
		public static readonly MxaILqwHelaDYkGgqPtMWvDgnKGu _003C_003E9 = new MxaILqwHelaDYkGgqPtMWvDgnKGu();

		public static Func<PropertyInfo, bool> _003C_003E9__15_0;

		public static Func<PropertyInfo, string> _003C_003E9__15_1;

		internal bool CanReadProperty(PropertyInfo propertyInfo_0)
		{
			return propertyInfo_0.CanRead;
		}

		internal string GetPropertyName(PropertyInfo propertyInfo_0)
		{
			return ((MemberInfo)propertyInfo_0).Name;
		}
	}

	[CompilerGenerated]
	private string mcKzhpUlXDmoHBTqZyVpNWoALSRL;

	[CompilerGenerated]
	private int snDrswpHfDfqOHzEOPZgeQXEkWBUA;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return mcKzhpUlXDmoHBTqZyVpNWoALSRL;
		}
		[CompilerGenerated]
		set
		{
			mcKzhpUlXDmoHBTqZyVpNWoALSRL = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return snDrswpHfDfqOHzEOPZgeQXEkWBUA;
		}
		[CompilerGenerated]
		set
		{
			snDrswpHfDfqOHzEOPZgeQXEkWBUA = value;
		}
	}

	public SettingsItemBase()
	{
		Id = Guid.NewGuid().ToString();
		Index = 0;
	}

	public void Save(IDictionary<string, string> idictionary_0, int int_0, string string_0)
	{
		string text = string_0 + "/" + GetSectionName() + "/" + int_0 + "/";
		foreach (string item in GetPropertyKeys())
		{
			if (idictionary_0.ContainsKey(text + item))
			{
				idictionary_0[text + item] = GetSettingValue(item);
			}
			else
			{
				idictionary_0.Add(text + item, GetSettingValue(item));
			}
		}
	}

	public void Load(IDictionary<string, string> idictionary_0, int int_0, string string_0)
	{
		string text = string_0 + "/" + GetSectionName() + "/" + int_0 + "/";
		foreach (string item in GetPropertyKeys())
		{
			if (idictionary_0.ContainsKey(text + item))
			{
				SetSettingValue(item, idictionary_0[text + item]);
			}
		}
	}

	private string GetSettingValue(string string_0)
	{
		PropertyInfo propertyInfo_ = FindPropertyByKey(string_0);
		if ((propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(string).TypeHandle)))
		{
			return (string)propertyInfo_.GetValue(((object)this), ((object[])null));
		}
		if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(int).TypeHandle)))
		{
			if ((propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(bool).TypeHandle)))
			{
				return propertyInfo_.GetValue(((object)this), ((object[])null)).ToString();
			}
			if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(double).TypeHandle)))
			{
				if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(Color).TypeHandle)))
				{
					throw new InvalidOperationException(("Type: " + ((object)propertyInfo_.PropertyType).ToString() + " not implemented"));
				}
				return ColorTranslator.ToHtml(((Color)propertyInfo_.GetValue(((object)this), ((object[])null))));
			}
			return propertyInfo_.GetValue(((object)this), ((object[])null)).ToString();
		}
		return propertyInfo_.GetValue(((object)this), ((object[])null)).ToString();
	}

	private void SetSettingValue(string string_0, string string_1)
	{
		PropertyInfo propertyInfo_ = FindPropertyByKey(string_0);
		int result3;
		if ((propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(string).TypeHandle)))
		{
			propertyInfo_.SetValue(((object)this), ((object)string_1), ((object[])null));
		}
		else if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(int).TypeHandle)))
		{
			bool result2;
			if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(bool).TypeHandle)))
			{
				double result;
				if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(double).TypeHandle)))
				{
					if (!(propertyInfo_.PropertyType == Type.GetTypeFromHandle(typeof(Color).TypeHandle)))
					{
						throw new InvalidOperationException(("Type: " + ((object)propertyInfo_.PropertyType).ToString() + " not implemented"));
					}
					Color color = ColorTranslator.FromHtml(string_1);
					propertyInfo_.SetValue(((object)this), ((object)color), ((object[])null));
				}
				else if (double.TryParse(string_1, out result))
				{
					propertyInfo_.SetValue(((object)this), ((object)result), ((object[])null));
				}
			}
			else if (bool.TryParse(string_1, out result2))
			{
				propertyInfo_.SetValue(((object)this), ((object)result2), ((object[])null));
			}
		}
		else if (int.TryParse(string_1, out result3))
		{
			propertyInfo_.SetValue(((object)this), ((object)result3), ((object[])null));
		}
	}

	private PropertyInfo FindPropertyByKey(string string_0)
	{
		PropertyInfo[] array = ((object)this).GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in array)
		{
			object[] array2 = ((MemberInfo)propertyInfo).GetCustomAttributes(Type.GetTypeFromHandle(typeof(SettingsKeyAttribute).TypeHandle), true);
			for (int j = 0; j < array2.Length; j++)
			{
				if ((((SettingsKeyAttribute)array2[j]).Key == string_0))
				{
					return propertyInfo;
				}
			}
		}
		return null;
	}

	private List<string> GetPropertyKeys()
	{
		List<string> list = new List<string>();
		PropertyInfo[] array = ((object)this).GetType().GetProperties();
		for (int i = 0; i < array.Length; i++)
		{
			object[] array2 = ((MemberInfo)array[i]).GetCustomAttributes(Type.GetTypeFromHandle(typeof(SettingsKeyAttribute).TypeHandle), true);
			for (int j = 0; j < array2.Length; j++)
			{
				SettingsKeyAttribute yQZJyRBBJHRYhftgYEeeofpKChkK2 = (SettingsKeyAttribute)array2[j];
				list.Add(yQZJyRBBJHRYhftgYEeeofpKChkK2.Key);
			}
		}
		return list;
	}

	private IDictionary<string, object> TgHHTDSdrwRmLEPbXQbmajNOgPAf()
	{
		return (from propertyInfo_0 in ((object)this).GetType().GetProperties()
			where propertyInfo_0.CanRead
			select propertyInfo_0).ToDictionary((PropertyInfo propertyInfo_0) => ((MemberInfo)propertyInfo_0).Name, (PropertyInfo propertyInfo_0) => propertyInfo_0.GetValue(((object)this), ((object[])null)));
	}

	private string GetSectionName()
	{
		return ((SettingsKeyAttribute)Attribute.GetCustomAttribute(((MemberInfo)((object)this).GetType()), Type.GetTypeFromHandle(typeof(SettingsKeyAttribute).TypeHandle))).Key;
	}

	[CompilerGenerated]
	private object GetPropertyValue(PropertyInfo propertyInfo_0)
	{
		return propertyInfo_0.GetValue(((object)this), ((object[])null));
	}
}
