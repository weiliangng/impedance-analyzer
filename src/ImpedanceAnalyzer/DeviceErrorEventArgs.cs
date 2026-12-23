using System;
using System.Runtime.CompilerServices;

public class DeviceErrorEventArgs : EventArgs
{
	[CompilerGenerated]
	private string errorMessage;

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return errorMessage;
		}
		[CompilerGenerated]
		private set
		{
			errorMessage = value;
		}
	}

	public DeviceErrorEventArgs(string string_0)
	{
		ErrorMessage = string_0;
	}
}
