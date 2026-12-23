using System;
using System.Runtime.CompilerServices;

public class SettingsKeyAttribute : Attribute
{
	[CompilerGenerated]
	private string key;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return key;
		}
		[CompilerGenerated]
		set
		{
			key = value;
		}
	}
}
