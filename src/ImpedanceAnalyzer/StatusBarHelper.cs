using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public static class StatusBarHelper
{
	internal static Label statusLabel;

	internal static string statusText = "Status: N/A";

	internal static string calibrationText = "Cal: N/A";

	public static void InitializeStatusLabel(Label label)
	{
		statusLabel = label;
		RefreshStatusLabel();
	}

	public static void SetStatusText(string status)
	{
		statusText = ("Status: " + status);
		RefreshStatusLabel();
	}

	public static void SetCalibrationText(double startFrequency, double endFrequency)
	{
		if (double.IsNaN(startFrequency) | double.IsNaN(endFrequency))
		{
			calibrationText = ("Cal: " + MeasurementEngine.GetCalibrationDescription());
		}
		else
		{
			calibrationText = string.Concat((new string[7]
			{
				"Cal: ",
				UnitFormatter.FormatValue(startFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true),
				" - ",
				UnitFormatter.FormatValue(endFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true),
				"  (",
				MeasurementEngine.GetCalibrationDescription(),
				")"
			}));
		}
		RefreshStatusLabel();
	}

	internal static void RefreshStatusLabel()
	{
		if (statusLabel != null && ((Control)statusLabel).IsHandleCreated)
		{
			((Control)statusLabel).Invoke(((Delegate)(Action)delegate
			{
				((Control)statusLabel).Text = (statusText + "     " + calibrationText);
			}));
		}
	}
}
