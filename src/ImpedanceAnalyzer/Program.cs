using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal static class Program
{
	internal static string gGWFHfAKlqaBMudPmxFRldzqgAfj = "D4EB55AE-F808-40C5-B628-066F027C9F45";

	[DllImport("user32.dll")]
	internal static extern bool SetProcessDPIAware();

	[STAThread]
	internal static void Main()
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
		AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
		Application.Run(new MainForm());
	}

	internal static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		if (e.ExceptionObject is Exception exception_)
		{
			MessageBox.Show(("Fatal Error: " + exception_.Message), "Impedance Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Environment.Exit((-1));
		}
		else
		{
			MessageBox.Show("Unknown Error", "Impedance Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Environment.Exit((-1));
		}
	}
}
