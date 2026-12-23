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
internal class PonDMPJcATvirTBaIRmeiuuspjHGb
{
	private static ResourceManager LnHfcKMboASfUdKLiFWzbyCNmGupA;

	private static CultureInfo dIEDNujxAaepEnTcowYqBmFjUlBJ;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager QlphwfphZmlPwbWSXtSOIqOHSywb
	{
		get
		{
			if (LnHfcKMboASfUdKLiFWzbyCNmGupA == null)
			{
				LnHfcKMboASfUdKLiFWzbyCNmGupA = smethod_2("PonDMPJcATvirTBaIRmeiuuspjHGb", smethod_1(smethod_0(typeof(PonDMPJcATvirTBaIRmeiuuspjHGb).TypeHandle)));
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

	internal static string tCEkdJeYFAurDqFiINmuYGptbGPK => smethod_3(QlphwfphZmlPwbWSXtSOIqOHSywb, "strVersion", dIEDNujxAaepEnTcowYqBmFjUlBJ);

	internal PonDMPJcATvirTBaIRmeiuuspjHGb()
	{
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Assembly smethod_1(Type type_0)
	{
		return type_0.Assembly;
	}

	static ResourceManager smethod_2(string string_0, Assembly assembly_0)
	{
		return new ResourceManager(string_0, assembly_0);
	}

	static string smethod_3(ResourceManager resourceManager_0, string string_0, CultureInfo cultureInfo_0)
	{
		return resourceManager_0.GetString(string_0, cultureInfo_0);
	}
}
