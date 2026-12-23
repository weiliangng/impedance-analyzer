using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class ThemedCheckBox : CheckBox
{
	[CompilerGenerated]
	private bool BSmsBoDskJYKToAriDWvRaMvXnYP;

	[CompilerGenerated]
	private int snDrswpHfDfqOHzEOPZgeQXEkWBUA;

	public bool kxRpwvPTUwTBHYbnjWKNuUGzEHgx
	{
		[CompilerGenerated]
		get
		{
			return BSmsBoDskJYKToAriDWvRaMvXnYP;
		}
		[CompilerGenerated]
		set
		{
			BSmsBoDskJYKToAriDWvRaMvXnYP = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return snDrswpHfDfqOHzEOPZgeQXEkWBUA;
		}
		[CompilerGenerated]
		set
		{
			snDrswpHfDfqOHzEOPZgeQXEkWBUA = value;
		}
	}

	public ThemedCheckBox()
	{
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
	}

	protected virtual void xxfDrBIHvKPUVkdyzYXidayBCrob(EventArgs e)
	{
		switch (smethod_0((CheckBox)this))
		{
		case CheckState.Unchecked:
			smethod_1((CheckBox)this, CheckState.Indeterminate);
			break;
		case CheckState.Checked:
			smethod_1((CheckBox)this, CheckState.Unchecked);
			break;
		case CheckState.Indeterminate:
			smethod_1((CheckBox)this, CheckState.Checked);
			break;
		}
		OnClick(e);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		smethod_2((Control)this);
		smethod_3((CheckBox)this, Appearance.Button);
		smethod_4((CheckBox)this, bool_0: false);
		smethod_5((Control)this, Color.SteelBlue);
		smethod_7(smethod_6((ButtonBase)this), 0);
		smethod_8(smethod_6((ButtonBase)this), Color.FromArgb(255, 128, 0));
		smethod_9((ButtonBase)this, FlatStyle.Flat);
		smethod_11((Control)this, smethod_10("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, (byte)0));
		smethod_12((Control)this, Color.White);
		base.Size = new Size(28, 24);
		TextAlign = ContentAlignment.MiddleCenter;
		base.ThreeState = true;
		base.UseVisualStyleBackColor = false;
		ResumeLayout(performLayout: false);
	}

	internal static CheckState smethod_0(CheckBox checkBox_0)
	{
		return checkBox_0.CheckState;
	}

	internal static void smethod_1(CheckBox checkBox_0, CheckState checkState_0)
	{
		checkBox_0.CheckState = checkState_0;
	}

	internal static void smethod_2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_3(CheckBox checkBox_0, Appearance appearance_0)
	{
		checkBox_0.Appearance = appearance_0;
	}

	internal static void smethod_4(CheckBox checkBox_0, bool bool_0)
	{
		checkBox_0.AutoCheck = bool_0;
	}

	internal static void smethod_5(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static FlatButtonAppearance smethod_6(ButtonBase buttonBase_0)
	{
		return buttonBase_0.FlatAppearance;
	}

	internal static void smethod_7(FlatButtonAppearance flatButtonAppearance_0, int int_0)
	{
		flatButtonAppearance_0.BorderSize = int_0;
	}

	internal static void smethod_8(FlatButtonAppearance flatButtonAppearance_0, Color color_0)
	{
		flatButtonAppearance_0.CheckedBackColor = color_0;
	}

	internal static void smethod_9(ButtonBase buttonBase_0, FlatStyle flatStyle_0)
	{
		buttonBase_0.FlatStyle = flatStyle_0;
	}

	internal static Font smethod_10(string string_0, float float_0, FontStyle fontStyle_0, GraphicsUnit graphicsUnit_0, byte byte_0)
	{
		return new Font(string_0, float_0, fontStyle_0, graphicsUnit_0, byte_0);
	}

	internal static void smethod_11(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	internal static void smethod_12(Control control_0, Color color_0)
	{
		control_0.ForeColor = color_0;
	}
}
