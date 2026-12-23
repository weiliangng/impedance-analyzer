using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public static class GQOuLIyXUmxUYtcMrGZsqKGovUhG
{
	[Serializable]
	[CompilerGenerated]
	private sealed class DEKSZBrIqyPWoiOJYIzYhdkVrSrJ
	{
		public static readonly DEKSZBrIqyPWoiOJYIzYhdkVrSrJ _003C_003E9 = new DEKSZBrIqyPWoiOJYIzYhdkVrSrJ();

		public static Action _003C_003E9__6_0;

		internal void vqApiCPhPWJpCKTdasDjHNhHUGNW()
		{
			smethod_1((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb, smethod_0(iFACSProddoFNcYtzjBnsBWDZiuG, "     ", hRhORXApocpQECXXtrcTrKbZyFVj));
		}

		static string smethod_0(string string_0, string string_1, string string_2)
		{
			return string_0 + string_1 + string_2;
		}

		static void smethod_1(Control control_0, string string_0)
		{
			control_0.Text = string_0;
		}
	}

	private static Label YhyqoMCJmFHjZfrVdRHwovPESxwb;

	private static string iFACSProddoFNcYtzjBnsBWDZiuG = "Status: N/A";

	private static string hRhORXApocpQECXXtrcTrKbZyFVj = "Cal: N/A";

	public static void cmoAUCBYBfazFueqoXfUIhOaNJmgA(Label label_0)
	{
		YhyqoMCJmFHjZfrVdRHwovPESxwb = label_0;
		cHWdAsxcvozDjtudgmieNmFBPQzt();
	}

	public static void mjBFXaLPrpFqgRRvfLuzPOHaStij(string string_0)
	{
		iFACSProddoFNcYtzjBnsBWDZiuG = smethod_0("Status: ", string_0);
		cHWdAsxcvozDjtudgmieNmFBPQzt();
	}

	public static void FfVFLDjKbRGFFARihdMKosJjoLFLb(double double_0, double double_1)
	{
		if (double.IsNaN(double_0) | double.IsNaN(double_1))
		{
			hRhORXApocpQECXXtrcTrKbZyFVj = smethod_0("Cal: ", tnKErEgKbcCkWVFzdXgpeGFppfuh.YizzxZVfaSgZvQGTqhDtocpApVaD());
		}
		else
		{
			hRhORXApocpQECXXtrcTrKbZyFVj = smethod_1(new string[7]
			{
				"Cal: ",
				MBJstmXrYPXxwwHGYlLstAqYBtv.CCYxfiQNNdfrowXOkyWBZWAfAyGu(double_0, 3, 0, bool_0: true, "Hz", bool_1: true),
				" - ",
				MBJstmXrYPXxwwHGYlLstAqYBtv.CCYxfiQNNdfrowXOkyWBZWAfAyGu(double_1, 3, 0, bool_0: true, "Hz", bool_1: true),
				"  (",
				tnKErEgKbcCkWVFzdXgpeGFppfuh.YizzxZVfaSgZvQGTqhDtocpApVaD(),
				")"
			});
		}
		cHWdAsxcvozDjtudgmieNmFBPQzt();
	}

	private static void cHWdAsxcvozDjtudgmieNmFBPQzt()
	{
		if (YhyqoMCJmFHjZfrVdRHwovPESxwb != null && smethod_2((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb))
		{
			smethod_3((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb, (Delegate)(Action)delegate
			{
				DEKSZBrIqyPWoiOJYIzYhdkVrSrJ.smethod_1((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb, DEKSZBrIqyPWoiOJYIzYhdkVrSrJ.smethod_0(iFACSProddoFNcYtzjBnsBWDZiuG, "     ", hRhORXApocpQECXXtrcTrKbZyFVj));
			});
		}
	}

	static string smethod_0(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static string smethod_1(string[] string_0)
	{
		return string.Concat(string_0);
	}

	static bool smethod_2(Control control_0)
	{
		return control_0.IsHandleCreated;
	}

	static object smethod_3(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}
}
