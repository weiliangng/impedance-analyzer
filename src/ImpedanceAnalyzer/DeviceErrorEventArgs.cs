using System;

public class DeviceErrorEventArgs : EventArgs
{
	public string ErrorMessage { get; private set; }

	public DeviceErrorEventArgs(string errorMessage)
	{
		ErrorMessage = errorMessage;
	}
}
