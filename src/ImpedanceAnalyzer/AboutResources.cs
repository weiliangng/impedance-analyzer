using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
internal class AboutResources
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
				LnHfcKMboASfUdKLiFWzbyCNmGupA = CreateResourceManager("AboutResources", GetAssembly(GetTypeFromHandle2(typeof(AboutResources).TypeHandle)));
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

	internal static string tCEkdJeYFAurDqFiINmuYGptbGPK => GetString2(QlphwfphZmlPwbWSXtSOIqOHSywb, "strVersion", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal AboutResources()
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

	internal static string GetString2(ResourceManager resourceManager_0, string string_0, CultureInfo cultureInfo_0)
	{
		return resourceManager_0.GetString(string_0, cultureInfo_0);
	}
}
