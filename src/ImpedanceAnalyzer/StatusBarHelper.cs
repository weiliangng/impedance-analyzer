using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public static class StatusBarHelper
{
	[Serializable]
	[CompilerGenerated]
	private sealed class UpdateLabelClosure
	{
		public static readonly UpdateLabelClosure _003C_003E9 = new UpdateLabelClosure();

		public static Action _003C_003E9__6_0;

		internal void UpdateStatusLabel()
		{
			((Control)statusLabel).Text = (statusText + "     " + calibrationText);
		}
	}

	internal static Label statusLabel;

	internal static string statusText = "Status: N/A";

	internal static string calibrationText = "Cal: N/A";

	public static void InitializeStatusLabel(Label label_0)
	{
		statusLabel = label_0;
		RefreshStatusLabel();
	}

	public static void SetStatusText(string string_0)
	{
		statusText = ("Status: " + string_0);
		RefreshStatusLabel();
	}

	public static void SetCalibrationText(double double_0, double double_1)
	{
		if (double.IsNaN(double_0) | double.IsNaN(double_1))
		{
			calibrationText = ("Cal: " + MeasurementEngine.GetCalibrationDescription());
		}
		else
		{
			calibrationText = string.Concat((new string[7]
			{
				"Cal: ",
				UnitFormatter.FormatValue(double_0, 3, 0, bool_0: true, "Hz", bool_1: true),
				" - ",
				UnitFormatter.FormatValue(double_1, 3, 0, bool_0: true, "Hz", bool_1: true),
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
