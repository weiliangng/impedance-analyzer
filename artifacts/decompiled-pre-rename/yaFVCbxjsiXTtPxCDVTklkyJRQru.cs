using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal static class yaFVCbxjsiXTtPxCDVTklkyJRQru
{
	private static string gGWFHfAKlqaBMudPmxFRldzqgAfj = "D4EB55AE-F808-40C5-B628-066F027C9F45";

	[DllImport("user32.dll")]
	private static extern bool SetProcessDPIAware();

	[STAThread]
	private static void NdrzmJgIBBgtPtjAZFBOujnSxdKb()
	{
		if (Environment.OSVersion.Version.Major >= 6)
		{
			SetProcessDPIAware();
		}
		using Mutex mutex = new Mutex(initiallyOwned: false, "Global\\" + gGWFHfAKlqaBMudPmxFRldzqgAfj);
		if (!mutex.WaitOne(0, exitContext: false))
		{
			MessageBox.Show("Instance already running", "Impedance Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Environment.Exit(-1);
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		AppDomain.CurrentDomain.UnhandledException += NWNeVQUwvOqkzuSolEArOLAgSqzW;
		Application.Run(new HparuPacyGkXFxabDfTGbcNSVTGcA());
	}

	private static void NWNeVQUwvOqkzuSolEArOLAgSqzW(object sender, UnhandledExceptionEventArgs e)
	{
		if (smethod_3(e) is Exception exception_)
		{
			smethod_1(smethod_0("Fatal Error: ", smethod_4(exception_)), "Impedance Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			smethod_2(-1);
		}
		else
		{
			smethod_1("Unknown Error", "Impedance Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			smethod_2(-1);
		}
	}

	static string smethod_0(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static DialogResult smethod_1(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_2(int int_0)
	{
		Environment.Exit(int_0);
	}

	static object smethod_3(UnhandledExceptionEventArgs unhandledExceptionEventArgs_0)
	{
		return unhandledExceptionEventArgs_0.ExceptionObject;
	}

	static string smethod_4(Exception exception_0)
	{
		return exception_0.Message;
	}
}
