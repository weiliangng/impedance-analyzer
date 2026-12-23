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
			return GetCanRead(propertyInfo_0);
		}

		internal string GetPropertyName(PropertyInfo propertyInfo_0)
		{
			return GetName((MemberInfo)propertyInfo_0);
		}

		internal static bool GetCanRead(PropertyInfo propertyInfo_0)
		{
			return propertyInfo_0.CanRead;
		}

		internal static string GetName(MemberInfo memberInfo_0)
		{
			return memberInfo_0.Name;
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
		if (StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(string).TypeHandle)))
		{
			return (string)GetValue2(propertyInfo_, (object)this, (object[])null);
		}
		if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(int).TypeHandle)))
		{
			if (StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(bool).TypeHandle)))
			{
				return ToString2(GetValue2(propertyInfo_, (object)this, (object[])null));
			}
			if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(double).TypeHandle)))
			{
				if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(Color).TypeHandle)))
				{
					throw CreateInvalidOperationException(ConcatStrings("Type: ", ToString2((object)GetPropertyType(propertyInfo_)), " not implemented"));
				}
				return ToHtml2((Color)GetValue2(propertyInfo_, (object)this, (object[])null));
			}
			return ToString2(GetValue2(propertyInfo_, (object)this, (object[])null));
		}
		return ToString2(GetValue2(propertyInfo_, (object)this, (object[])null));
	}

	private void SetSettingValue(string string_0, string string_1)
	{
		PropertyInfo propertyInfo_ = FindPropertyByKey(string_0);
		int result3;
		if (StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(string).TypeHandle)))
		{
			SetValue2(propertyInfo_, (object)this, (object)string_1, (object[])null);
		}
		else if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(int).TypeHandle)))
		{
			bool result2;
			if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(bool).TypeHandle)))
			{
				double result;
				if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(double).TypeHandle)))
				{
					if (!StringEquals(GetPropertyType(propertyInfo_), GetTypeFromHandle2(typeof(Color).TypeHandle)))
					{
						throw CreateInvalidOperationException(ConcatStrings("Type: ", ToString2((object)GetPropertyType(propertyInfo_)), " not implemented"));
					}
					Color color = FromHtml2(string_1);
					SetValue2(propertyInfo_, (object)this, (object)color, (object[])null);
				}
				else if (double.TryParse(string_1, out result))
				{
					SetValue2(propertyInfo_, (object)this, (object)result, (object[])null);
				}
			}
			else if (bool.TryParse(string_1, out result2))
			{
				SetValue2(propertyInfo_, (object)this, (object)result2, (object[])null);
			}
		}
		else if (int.TryParse(string_1, out result3))
		{
			SetValue2(propertyInfo_, (object)this, (object)result3, (object[])null);
		}
	}

	private PropertyInfo FindPropertyByKey(string string_0)
	{
		PropertyInfo[] array = GetProperties2(GetType2((object)this));
		foreach (PropertyInfo propertyInfo in array)
		{
			object[] array2 = GetCustomAttributes2((MemberInfo)propertyInfo, GetTypeFromHandle2(typeof(SettingsKeyAttribute).TypeHandle), bool_0: true);
			for (int j = 0; j < array2.Length; j++)
			{
				if (StringEquals2(((SettingsKeyAttribute)array2[j]).Key, string_0))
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
		PropertyInfo[] array = GetProperties2(GetType2((object)this));
		for (int i = 0; i < array.Length; i++)
		{
			object[] array2 = GetCustomAttributes2((MemberInfo)array[i], GetTypeFromHandle2(typeof(SettingsKeyAttribute).TypeHandle), bool_0: true);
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
		return (from propertyInfo_0 in GetProperties2(GetType2((object)this))
			where MxaILqwHelaDYkGgqPtMWvDgnKGu.GetCanRead(propertyInfo_0)
			select propertyInfo_0).ToDictionary((PropertyInfo propertyInfo_0) => MxaILqwHelaDYkGgqPtMWvDgnKGu.GetName((MemberInfo)propertyInfo_0), (PropertyInfo propertyInfo_0) => GetValue2(propertyInfo_0, (object)this, (object[])null));
	}

	private string GetSectionName()
	{
		return ((SettingsKeyAttribute)GetCustomAttribute2((MemberInfo)GetType2((object)this), GetTypeFromHandle2(typeof(SettingsKeyAttribute).TypeHandle))).Key;
	}

	[CompilerGenerated]
	private object GetPropertyValue(PropertyInfo propertyInfo_0)
	{
		return GetValue2(propertyInfo_0, (object)this, (object[])null);
	}

	internal static Type GetPropertyType(PropertyInfo propertyInfo_0)
	{
		return propertyInfo_0.PropertyType;
	}

	internal static Type GetTypeFromHandle2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	internal static bool StringEquals(Type type_0, Type type_1)
	{
		return type_0 == type_1;
	}

	internal static object GetValue2(PropertyInfo propertyInfo_0, object object_0, object[] object_1)
	{
		return propertyInfo_0.GetValue(object_0, object_1);
	}

	internal static string ToString2(object object_0)
	{
		return object_0.ToString();
	}

	internal static string ToHtml2(Color color_0)
	{
		return ColorTranslator.ToHtml(color_0);
	}

	internal static string ConcatStrings(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static InvalidOperationException CreateInvalidOperationException(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	internal static void SetValue2(PropertyInfo propertyInfo_0, object object_0, object object_1, object[] object_2)
	{
		propertyInfo_0.SetValue(object_0, object_1, object_2);
	}

	internal static Color FromHtml2(string string_0)
	{
		return ColorTranslator.FromHtml(string_0);
	}

	internal static Type GetType2(object object_0)
	{
		return object_0.GetType();
	}

	internal static PropertyInfo[] GetProperties2(Type type_0)
	{
		return type_0.GetProperties();
	}

	internal static object[] GetCustomAttributes2(MemberInfo memberInfo_0, Type type_0, bool bool_0)
	{
		return memberInfo_0.GetCustomAttributes(type_0, bool_0);
	}

	internal static bool StringEquals2(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	internal static Attribute GetCustomAttribute2(MemberInfo memberInfo_0, Type type_0)
	{
		return Attribute.GetCustomAttribute(memberInfo_0, type_0);
	}
}
