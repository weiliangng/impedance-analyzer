using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class ThemedCheckBox : CheckBox
{
	[CompilerGenerated]
	private bool isActiveMemory;

	[CompilerGenerated]
	private int index;

	public bool IsActiveMemory
	{
		[CompilerGenerated]
		get
		{
			return isActiveMemory;
		}
		[CompilerGenerated]
		set
		{
			isActiveMemory = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return index;
		}
		[CompilerGenerated]
		set
		{
			index = value;
		}
	}

	public ThemedCheckBox()
	{
		InitializeComponent();
	}

	protected override void OnClick(EventArgs e)
	{
		switch (((CheckBox)this).CheckState)
		{
		case CheckState.Unchecked:
			((CheckBox)this).CheckState = CheckState.Indeterminate;
			break;
		case CheckState.Checked:
			((CheckBox)this).CheckState = CheckState.Unchecked;
			break;
		case CheckState.Indeterminate:
			((CheckBox)this).CheckState = CheckState.Checked;
			break;
		}
		base.OnClick(e);
	}

	private void InitializeComponent()
	{
		((Control)this).SuspendLayout();
		((CheckBox)this).Appearance = Appearance.Button;
		((CheckBox)this).AutoCheck = false;
		((Control)this).BackColor = Color.SteelBlue;
		((ButtonBase)this).FlatAppearance.BorderSize = 0;
		((ButtonBase)this).FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		((ButtonBase)this).FlatStyle = FlatStyle.Flat;
		((Control)this).Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, ((byte)0));
		((Control)this).ForeColor = Color.White;
		base.Size = new Size(28, 24);
		TextAlign = ContentAlignment.MiddleCenter;
		base.ThreeState = true;
		base.UseVisualStyleBackColor = false;
		ResumeLayout(performLayout: false);
	}
}
