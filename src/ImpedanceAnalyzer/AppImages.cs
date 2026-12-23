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
	internal static ResourceManager resourceMan;

	internal static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("AppImages", Type.GetTypeFromHandle(typeof(AppImages).TypeHandle).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		set
		{
			resourceCulture = value;
		}
	}

	internal static Bitmap Clear => (Bitmap)ResourceManager.GetObject("clear", resourceCulture);

	internal static Bitmap DataExport => (Bitmap)ResourceManager.GetObject("Data-Export", resourceCulture);

	internal static Bitmap DataExportAlt => (Bitmap)ResourceManager.GetObject("Data-Export1", resourceCulture);

	internal static Bitmap Import => (Bitmap)ResourceManager.GetObject("import", resourceCulture);

	internal static Bitmap Ohm => (Bitmap)ResourceManager.GetObject("ohm", resourceCulture);

	internal static string VersionText => ResourceManager.GetString("strVersion", resourceCulture);

	internal AppImages()
	{
	}
}
