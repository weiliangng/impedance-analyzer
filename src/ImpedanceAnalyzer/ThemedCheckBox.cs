using System;
using System.Drawing;
using System.Windows.Forms;

public class ThemedCheckBox : CheckBox
{
	public bool IsActiveMemory { get; set; }

	public int Index { get; set; }

	public ThemedCheckBox()
	{
		InitializeComponent();
	}

	protected override void OnClick(EventArgs e)
	{
		switch (this.CheckState)
		{
		case CheckState.Unchecked:
			this.CheckState = CheckState.Indeterminate;
			break;
		case CheckState.Checked:
			this.CheckState = CheckState.Unchecked;
			break;
		case CheckState.Indeterminate:
			this.CheckState = CheckState.Checked;
			break;
		}
		base.OnClick(e);
	}

	private void InitializeComponent()
	{
		this.SuspendLayout();
		Appearance = Appearance.Button;
		AutoCheck = false;
		this.BackColor = Color.SteelBlue;
		this.FlatAppearance.BorderSize = 0;
		this.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		this.FlatStyle = FlatStyle.Flat;
		this.Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, ((byte)0));
		this.ForeColor = Color.White;
		base.Size = new Size(28, 24);
		TextAlign = ContentAlignment.MiddleCenter;
		base.ThreeState = true;
		base.UseVisualStyleBackColor = false;
		ResumeLayout(performLayout: false);
	}
}
