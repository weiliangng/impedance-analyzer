using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class CalibrationModeForm : Form
{
	[CompilerGenerated]
	private bool jNEChwrSQoARlMtkUxBnUdZYRVEb;

	[CompilerGenerated]
	private bool VTdKQbPUgDpNCvVhgPcHjFpNqcFR;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Button rSynsIBdYErXyOzptJKUMlzOVqjx;

	private Button PAcWYEJznnJhjolgxdbvcSrqnWyI;

	private Button JOWChqfjrzwjOjHYHhfGvLOrFcvIA;

	private Label hynTgjagoXrizrkJvqgPyaNCwOAu;

	private Panel JNZfOUbtvVuRQKuKZOMBXpsOspFs;

	public bool alvMZOXaCcEahkYSDErRQEEEGVSSA
	{
		[CompilerGenerated]
		get
		{
			return jNEChwrSQoARlMtkUxBnUdZYRVEb;
		}
		[CompilerGenerated]
		private set
		{
			jNEChwrSQoARlMtkUxBnUdZYRVEb = value;
		}
	}

	public bool NXESxCZjFIjtdNYdRDlHnBUSUyOc
	{
		[CompilerGenerated]
		get
		{
			return VTdKQbPUgDpNCvVhgPcHjFpNqcFR;
		}
		[CompilerGenerated]
		private set
		{
			VTdKQbPUgDpNCvVhgPcHjFpNqcFR = value;
		}
	}

	public CalibrationModeForm()
	{
		InitializeComponent();
		alvMZOXaCcEahkYSDErRQEEEGVSSA = false;
		NXESxCZjFIjtdNYdRDlHnBUSUyOc = false;
	}

	private void OnOpenShortCalibrationClick(object sender, EventArgs e)
	{
		alvMZOXaCcEahkYSDErRQEEEGVSSA = true;
		SetDialogResult((Form)this, DialogResult.OK);
	}

	private void OnOpenShortRefCalibrationClick(object sender, EventArgs e)
	{
		NXESxCZjFIjtdNYdRDlHnBUSUyOc = true;
		SetDialogResult((Form)this, DialogResult.OK);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			DisposeObject((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		rSynsIBdYErXyOzptJKUMlzOVqjx = CreateButton();
		PAcWYEJznnJhjolgxdbvcSrqnWyI = CreateButton();
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA = CreateButton();
		hynTgjagoXrizrkJvqgPyaNCwOAu = CreateLabel();
		JNZfOUbtvVuRQKuKZOMBXpsOspFs = CreatePanel();
		SuspendLayout2((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		SuspendLayout3((Control)this);
		SetBackColor((Control)rSynsIBdYErXyOzptJKUMlzOVqjx, Color.White);
		SetFlatStyle((ButtonBase)rSynsIBdYErXyOzptJKUMlzOVqjx, FlatStyle.Flat);
		rSynsIBdYErXyOzptJKUMlzOVqjx.Location = new Point(12, 12);
		rSynsIBdYErXyOzptJKUMlzOVqjx.Name = "buttonOpenShort";
		rSynsIBdYErXyOzptJKUMlzOVqjx.Size = new Size(408, 39);
		rSynsIBdYErXyOzptJKUMlzOVqjx.TabIndex = 0;
		rSynsIBdYErXyOzptJKUMlzOVqjx.Text = "Perform Open/Short Calibration";
		rSynsIBdYErXyOzptJKUMlzOVqjx.UseVisualStyleBackColor = false;
		rSynsIBdYErXyOzptJKUMlzOVqjx.Click += OnOpenShortCalibrationClick;
		PAcWYEJznnJhjolgxdbvcSrqnWyI.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		PAcWYEJznnJhjolgxdbvcSrqnWyI.BackColor = Color.FromArgb(13, 119, 182);
		PAcWYEJznnJhjolgxdbvcSrqnWyI.DialogResult = DialogResult.Cancel;
		PAcWYEJznnJhjolgxdbvcSrqnWyI.FlatStyle = FlatStyle.Flat;
		PAcWYEJznnJhjolgxdbvcSrqnWyI.ForeColor = Color.White;
		PAcWYEJznnJhjolgxdbvcSrqnWyI.Location = new Point(334, 16);
		PAcWYEJznnJhjolgxdbvcSrqnWyI.Name = "buttonCancel";
		PAcWYEJznnJhjolgxdbvcSrqnWyI.Size = new Size(86, 34);
		PAcWYEJznnJhjolgxdbvcSrqnWyI.TabIndex = 1;
		PAcWYEJznnJhjolgxdbvcSrqnWyI.Text = "Cancel";
		PAcWYEJznnJhjolgxdbvcSrqnWyI.UseVisualStyleBackColor = false;
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.BackColor = Color.White;
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.FlatStyle = FlatStyle.Flat;
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.Location = new Point(12, 57);
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.Name = "buttonOpenShortRef";
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.Size = new Size(408, 39);
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.TabIndex = 2;
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.Text = "Perform Open/Short/Reference Calibration";
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.UseVisualStyleBackColor = false;
		JOWChqfjrzwjOjHYHhfGvLOrFcvIA.Click += OnOpenShortRefCalibrationClick;
		hynTgjagoXrizrkJvqgPyaNCwOAu.ForeColor = SystemColors.Highlight;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Location = new Point(12, 106);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Name = "label1";
		hynTgjagoXrizrkJvqgPyaNCwOAu.Size = new Size(408, 44);
		hynTgjagoXrizrkJvqgPyaNCwOAu.TabIndex = 3;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Text = "Note: The Open/Short/Reference mothod requires a reference resistor.";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.BackColor = Color.Gainsboro;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Controls.Add(PAcWYEJznnJhjolgxdbvcSrqnWyI);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Dock = DockStyle.Bottom;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Location = new Point(0, 153);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Name = "panel1";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Size = new Size(432, 62);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.TabIndex = 4;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.WhiteSmoke;
		base.CancelButton = PAcWYEJznnJhjolgxdbvcSrqnWyI;
		base.ClientSize = new Size(432, 215);
		base.Controls.Add(JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		base.Controls.Add(hynTgjagoXrizrkJvqgPyaNCwOAu);
		base.Controls.Add(JOWChqfjrzwjOjHYHhfGvLOrFcvIA);
		base.Controls.Add(rSynsIBdYErXyOzptJKUMlzOVqjx);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FormCalibration";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Calibration";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	internal static void SetDialogResult(Form form_0, DialogResult dialogResult_0)
	{
		form_0.DialogResult = dialogResult_0;
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static Button CreateButton()
	{
		return new Button();
	}

	internal static Label CreateLabel()
	{
		return new Label();
	}

	internal static Panel CreatePanel()
	{
		return new Panel();
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SuspendLayout3(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SetBackColor(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static void SetFlatStyle(ButtonBase buttonBase_0, FlatStyle flatStyle_0)
	{
		buttonBase_0.FlatStyle = flatStyle_0;
	}
}
