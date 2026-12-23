using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class AppImages
{
	internal static ResourceManager LnHfcKMboASfUdKLiFWzbyCNmGupA;

	internal static CultureInfo dIEDNujxAaepEnTcowYqBmFjUlBJ;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager QlphwfphZmlPwbWSXtSOIqOHSywb
	{
		get
		{
			if (LnHfcKMboASfUdKLiFWzbyCNmGupA == null)
			{
				LnHfcKMboASfUdKLiFWzbyCNmGupA = CreateResourceManager("AppImages", GetAssembly(GetTypeFromHandle2(typeof(AppImages).TypeHandle)));
			}
			return LnHfcKMboASfUdKLiFWzbyCNmGupA;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo rBYBKTUQGOTnQrvFXasljuHaQGWs
	{
		set
		{
			dIEDNujxAaepEnTcowYqBmFjUlBJ = value;
		}
	}

	internal static Bitmap HCiEtrSPbmEXabmKcgGtDJyZInvO => (Bitmap)GetObject2(QlphwfphZmlPwbWSXtSOIqOHSywb, "clear", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal static Bitmap OtIYOJlMtTqErUGmyNTfROjLnoye => (Bitmap)GetObject2(QlphwfphZmlPwbWSXtSOIqOHSywb, "Data-Export", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal static Bitmap gkIyvCsNejweNejsYbeBJLpeAfZz => (Bitmap)GetObject2(QlphwfphZmlPwbWSXtSOIqOHSywb, "Data-Export1", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal static Bitmap hCyQvRZxemxgJalGgkgltZqNoPME => (Bitmap)GetObject2(QlphwfphZmlPwbWSXtSOIqOHSywb, "import", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal static Bitmap ixNlSIswdlOIpiZSptxCZnyQMHzl => (Bitmap)GetObject2(QlphwfphZmlPwbWSXtSOIqOHSywb, "ohm", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal static string tCEkdJeYFAurDqFiINmuYGptbGPK => GetString2(QlphwfphZmlPwbWSXtSOIqOHSywb, "strVersion", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal AppImages()
	{
	}

	internal static Type GetTypeFromHandle2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	internal static Assembly GetAssembly(Type type_0)
	{
		return type_0.Assembly;
	}

	internal static ResourceManager CreateResourceManager(string string_0, Assembly assembly_0)
	{
		return new ResourceManager(string_0, assembly_0);
	}

	internal static object GetObject2(ResourceManager resourceManager_0, string string_0, CultureInfo cultureInfo_0)
	{
		return resourceManager_0.GetObject(string_0, cultureInfo_0);
	}

	internal static string GetString2(ResourceManager resourceManager_0, string string_0, CultureInfo cultureInfo_0)
	{
		return resourceManager_0.GetString(string_0, cultureInfo_0);
	}
}
