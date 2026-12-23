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
		InitializeComponent();
	}

	protected override void OnClick(EventArgs e)
	{
		switch (GetCheckState((CheckBox)this))
		{
		case CheckState.Unchecked:
			SetCheckState((CheckBox)this, CheckState.Indeterminate);
			break;
		case CheckState.Checked:
			SetCheckState((CheckBox)this, CheckState.Unchecked);
			break;
		case CheckState.Indeterminate:
			SetCheckState((CheckBox)this, CheckState.Checked);
			break;
		}
		base.OnClick(e);
	}

	private void InitializeComponent()
	{
		SuspendLayout2((Control)this);
		SetAppearance((CheckBox)this, Appearance.Button);
		SetAutoCheck((CheckBox)this, bool_0: false);
		SetBackColor((Control)this, Color.SteelBlue);
		SetBorderSize(GetFlatAppearance((ButtonBase)this), 0);
		SetCheckedBackColor(GetFlatAppearance((ButtonBase)this), Color.FromArgb(255, 128, 0));
		SetFlatStyle((ButtonBase)this, FlatStyle.Flat);
		SetFont((Control)this, CreateFont("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, (byte)0));
		SetForeColor((Control)this, Color.White);
		base.Size = new Size(28, 24);
		TextAlign = ContentAlignment.MiddleCenter;
		base.ThreeState = true;
		base.UseVisualStyleBackColor = false;
		ResumeLayout(performLayout: false);
	}

	internal static CheckState GetCheckState(CheckBox checkBox_0)
	{
		return checkBox_0.CheckState;
	}

	internal static void SetCheckState(CheckBox checkBox_0, CheckState checkState_0)
	{
		checkBox_0.CheckState = checkState_0;
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SetAppearance(CheckBox checkBox_0, Appearance appearance_0)
	{
		checkBox_0.Appearance = appearance_0;
	}

	internal static void SetAutoCheck(CheckBox checkBox_0, bool bool_0)
	{
		checkBox_0.AutoCheck = bool_0;
	}

	internal static void SetBackColor(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static FlatButtonAppearance GetFlatAppearance(ButtonBase buttonBase_0)
	{
		return buttonBase_0.FlatAppearance;
	}

	internal static void SetBorderSize(FlatButtonAppearance flatButtonAppearance_0, int int_0)
	{
		flatButtonAppearance_0.BorderSize = int_0;
	}

	internal static void SetCheckedBackColor(FlatButtonAppearance flatButtonAppearance_0, Color color_0)
	{
		flatButtonAppearance_0.CheckedBackColor = color_0;
	}

	internal static void SetFlatStyle(ButtonBase buttonBase_0, FlatStyle flatStyle_0)
	{
		buttonBase_0.FlatStyle = flatStyle_0;
	}

	internal static Font CreateFont(string string_0, float float_0, FontStyle fontStyle_0, GraphicsUnit graphicsUnit_0, byte byte_0)
	{
		return new Font(string_0, float_0, fontStyle_0, graphicsUnit_0, byte_0);
	}

	internal static void SetFont(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	internal static void SetForeColor(Control control_0, Color color_0)
	{
		control_0.ForeColor = color_0;
	}
}
