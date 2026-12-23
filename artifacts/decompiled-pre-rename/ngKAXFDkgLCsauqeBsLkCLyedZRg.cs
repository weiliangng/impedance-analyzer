using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

public abstract class ngKAXFDkgLCsauqeBsLkCLyedZRg
{
	[Serializable]
	[CompilerGenerated]
	private sealed class MxaILqwHelaDYkGgqPtMWvDgnKGu
	{
		public static readonly MxaILqwHelaDYkGgqPtMWvDgnKGu _003C_003E9 = new MxaILqwHelaDYkGgqPtMWvDgnKGu();

		public static Func<PropertyInfo, bool> _003C_003E9__15_0;

		public static Func<PropertyInfo, string> _003C_003E9__15_1;

		internal bool kquTPlUTLTqKFDiekiTAKoTtniIj(PropertyInfo propertyInfo_0)
		{
			return smethod_0(propertyInfo_0);
		}

		internal string PsMsQsOEPUuySoDJDBiMNDVZnFMG(PropertyInfo propertyInfo_0)
		{
			return smethod_1((MemberInfo)propertyInfo_0);
		}

		static bool smethod_0(PropertyInfo propertyInfo_0)
		{
			return propertyInfo_0.CanRead;
		}

		static string smethod_1(MemberInfo memberInfo_0)
		{
			return memberInfo_0.Name;
		}
	}

	[CompilerGenerated]
	private string mcKzhpUlXDmoHBTqZyVpNWoALSRL;

	[CompilerGenerated]
	private int snDrswpHfDfqOHzEOPZgeQXEkWBUA;

	public string ZGZazaCtySWbFhJTmfprZVaTDikT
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

	public int igkoVAAJdYMZIPafnyNIEPTcZTzl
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

	public ngKAXFDkgLCsauqeBsLkCLyedZRg()
	{
		ZGZazaCtySWbFhJTmfprZVaTDikT = Guid.NewGuid().ToString();
		igkoVAAJdYMZIPafnyNIEPTcZTzl = 0;
	}

	public void qVHxjkIlSEHqanUIIxSEJvsaWPTl(IDictionary<string, string> idictionary_0, int int_0, string string_0)
	{
		string text = string_0 + "/" + FXnkKhcgvmCsqWSxhRtkFFMwZXYk() + "/" + int_0 + "/";
		foreach (string item in EzVfswOaqbyeSezZABpZwLQLYPUV())
		{
			if (idictionary_0.ContainsKey(text + item))
			{
				idictionary_0[text + item] = gjKpTEUYtVCcvbBPtjBjrzuMaksQ(item);
			}
			else
			{
				idictionary_0.Add(text + item, gjKpTEUYtVCcvbBPtjBjrzuMaksQ(item));
			}
		}
	}

	public void GULSUzLCURneXuntpDZpuIhEVuZd(IDictionary<string, string> idictionary_0, int int_0, string string_0)
	{
		string text = string_0 + "/" + FXnkKhcgvmCsqWSxhRtkFFMwZXYk() + "/" + int_0 + "/";
		foreach (string item in EzVfswOaqbyeSezZABpZwLQLYPUV())
		{
			if (idictionary_0.ContainsKey(text + item))
			{
				QTncKeSPKCiFCdUrWgRzeUjrsXNjA(item, idictionary_0[text + item]);
			}
		}
	}

	private string gjKpTEUYtVCcvbBPtjBjrzuMaksQ(string string_0)
	{
		PropertyInfo propertyInfo_ = pEWzFJOfwkXVNfyeXAhHvZyYbYTt(string_0);
		if (smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(string).TypeHandle)))
		{
			return (string)smethod_3(propertyInfo_, (object)this, (object[])null);
		}
		if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(int).TypeHandle)))
		{
			if (smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(bool).TypeHandle)))
			{
				return smethod_4(smethod_3(propertyInfo_, (object)this, (object[])null));
			}
			if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(double).TypeHandle)))
			{
				if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(Color).TypeHandle)))
				{
					throw smethod_7(smethod_6("Type: ", smethod_4((object)smethod_0(propertyInfo_)), " not implemented"));
				}
				return smethod_5((Color)smethod_3(propertyInfo_, (object)this, (object[])null));
			}
			return smethod_4(smethod_3(propertyInfo_, (object)this, (object[])null));
		}
		return smethod_4(smethod_3(propertyInfo_, (object)this, (object[])null));
	}

	private void QTncKeSPKCiFCdUrWgRzeUjrsXNjA(string string_0, string string_1)
	{
		PropertyInfo propertyInfo_ = pEWzFJOfwkXVNfyeXAhHvZyYbYTt(string_0);
		int result3;
		if (smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(string).TypeHandle)))
		{
			smethod_8(propertyInfo_, (object)this, (object)string_1, (object[])null);
		}
		else if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(int).TypeHandle)))
		{
			bool result2;
			if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(bool).TypeHandle)))
			{
				double result;
				if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(double).TypeHandle)))
				{
					if (!smethod_2(smethod_0(propertyInfo_), smethod_1(typeof(Color).TypeHandle)))
					{
						throw smethod_7(smethod_6("Type: ", smethod_4((object)smethod_0(propertyInfo_)), " not implemented"));
					}
					Color color = smethod_9(string_1);
					smethod_8(propertyInfo_, (object)this, (object)color, (object[])null);
				}
				else if (double.TryParse(string_1, out result))
				{
					smethod_8(propertyInfo_, (object)this, (object)result, (object[])null);
				}
			}
			else if (bool.TryParse(string_1, out result2))
			{
				smethod_8(propertyInfo_, (object)this, (object)result2, (object[])null);
			}
		}
		else if (int.TryParse(string_1, out result3))
		{
			smethod_8(propertyInfo_, (object)this, (object)result3, (object[])null);
		}
	}

	private PropertyInfo pEWzFJOfwkXVNfyeXAhHvZyYbYTt(string string_0)
	{
		PropertyInfo[] array = smethod_11(smethod_10((object)this));
		foreach (PropertyInfo propertyInfo in array)
		{
			object[] array2 = smethod_12((MemberInfo)propertyInfo, smethod_1(typeof(yQZJyRBBJHRYhftgYEeeofpKChkK).TypeHandle), bool_0: true);
			for (int j = 0; j < array2.Length; j++)
			{
				if (smethod_13(((yQZJyRBBJHRYhftgYEeeofpKChkK)array2[j]).WlkrIynYqseivanDFZcTzlzDLsSd, string_0))
				{
					return propertyInfo;
				}
			}
		}
		return null;
	}

	private List<string> EzVfswOaqbyeSezZABpZwLQLYPUV()
	{
		List<string> list = new List<string>();
		PropertyInfo[] array = smethod_11(smethod_10((object)this));
		for (int i = 0; i < array.Length; i++)
		{
			object[] array2 = smethod_12((MemberInfo)array[i], smethod_1(typeof(yQZJyRBBJHRYhftgYEeeofpKChkK).TypeHandle), bool_0: true);
			for (int j = 0; j < array2.Length; j++)
			{
				yQZJyRBBJHRYhftgYEeeofpKChkK yQZJyRBBJHRYhftgYEeeofpKChkK2 = (yQZJyRBBJHRYhftgYEeeofpKChkK)array2[j];
				list.Add(yQZJyRBBJHRYhftgYEeeofpKChkK2.WlkrIynYqseivanDFZcTzlzDLsSd);
			}
		}
		return list;
	}

	private IDictionary<string, object> TgHHTDSdrwRmLEPbXQbmajNOgPAf()
	{
		return (from propertyInfo_0 in smethod_11(smethod_10((object)this))
			where MxaILqwHelaDYkGgqPtMWvDgnKGu.smethod_0(propertyInfo_0)
			select propertyInfo_0).ToDictionary((PropertyInfo propertyInfo_0) => MxaILqwHelaDYkGgqPtMWvDgnKGu.smethod_1((MemberInfo)propertyInfo_0), (PropertyInfo propertyInfo_0) => smethod_3(propertyInfo_0, (object)this, (object[])null));
	}

	private string FXnkKhcgvmCsqWSxhRtkFFMwZXYk()
	{
		return ((yQZJyRBBJHRYhftgYEeeofpKChkK)smethod_14((MemberInfo)smethod_10((object)this), smethod_1(typeof(yQZJyRBBJHRYhftgYEeeofpKChkK).TypeHandle))).WlkrIynYqseivanDFZcTzlzDLsSd;
	}

	[CompilerGenerated]
	private object zHkdwVuwkNIhiEHuHdJliPmdehyQB(PropertyInfo propertyInfo_0)
	{
		return smethod_3(propertyInfo_0, (object)this, (object[])null);
	}

	static Type smethod_0(PropertyInfo propertyInfo_0)
	{
		return propertyInfo_0.PropertyType;
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static bool smethod_2(Type type_0, Type type_1)
	{
		return type_0 == type_1;
	}

	static object smethod_3(PropertyInfo propertyInfo_0, object object_0, object[] object_1)
	{
		return propertyInfo_0.GetValue(object_0, object_1);
	}

	static string smethod_4(object object_0)
	{
		return object_0.ToString();
	}

	static string smethod_5(Color color_0)
	{
		return ColorTranslator.ToHtml(color_0);
	}

	static string smethod_6(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static InvalidOperationException smethod_7(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static void smethod_8(PropertyInfo propertyInfo_0, object object_0, object object_1, object[] object_2)
	{
		propertyInfo_0.SetValue(object_0, object_1, object_2);
	}

	static Color smethod_9(string string_0)
	{
		return ColorTranslator.FromHtml(string_0);
	}

	static Type smethod_10(object object_0)
	{
		return object_0.GetType();
	}

	static PropertyInfo[] smethod_11(Type type_0)
	{
		return type_0.GetProperties();
	}

	static object[] smethod_12(MemberInfo memberInfo_0, Type type_0, bool bool_0)
	{
		return memberInfo_0.GetCustomAttributes(type_0, bool_0);
	}

	static bool smethod_13(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static Attribute smethod_14(MemberInfo memberInfo_0, Type type_0)
	{
		return Attribute.GetCustomAttribute(memberInfo_0, type_0);
	}
}
