using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class CalibrationModeForm : Form
{
	[CompilerGenerated]
	private bool openShortSelected;

	[CompilerGenerated]
	private bool openShortRefSelected;

	private IContainer components;

	private Button openShortButton;

	private Button cancelButton;

	private Button openShortRefButton;

	private Label noteLabel;

	private Panel buttonPanel;

	public bool IsOpenShortSelected
	{
		[CompilerGenerated]
		get
		{
			return openShortSelected;
		}
		[CompilerGenerated]
		private set
		{
			openShortSelected = value;
		}
	}

	public bool IsOpenShortRefSelected
	{
		[CompilerGenerated]
		get
		{
			return openShortRefSelected;
		}
		[CompilerGenerated]
		private set
		{
			openShortRefSelected = value;
		}
	}

	public CalibrationModeForm()
	{
		InitializeComponent();
		IsOpenShortSelected = false;
		IsOpenShortRefSelected = false;
	}

	private void OnOpenShortCalibrationClick(object sender, EventArgs e)
	{
		IsOpenShortSelected = true;
		((Form)this).DialogResult = DialogResult.OK;
	}

	private void OnOpenShortRefCalibrationClick(object sender, EventArgs e)
	{
		IsOpenShortRefSelected = true;
		((Form)this).DialogResult = DialogResult.OK;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			((IDisposable)components).Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		openShortButton = new Button();
		cancelButton = new Button();
		openShortRefButton = new Button();
		noteLabel = new Label();
		buttonPanel = new Panel();
		((Control)buttonPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)openShortButton).BackColor = Color.White;
		((ButtonBase)openShortButton).FlatStyle = FlatStyle.Flat;
		openShortButton.Location = new Point(12, 12);
		openShortButton.Name = "buttonOpenShort";
		openShortButton.Size = new Size(408, 39);
		openShortButton.TabIndex = 0;
		openShortButton.Text = "Perform Open/Short Calibration";
		openShortButton.UseVisualStyleBackColor = false;
		openShortButton.Click += OnOpenShortCalibrationClick;
		cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		cancelButton.BackColor = Color.FromArgb(13, 119, 182);
		cancelButton.DialogResult = DialogResult.Cancel;
		cancelButton.FlatStyle = FlatStyle.Flat;
		cancelButton.ForeColor = Color.White;
		cancelButton.Location = new Point(334, 16);
		cancelButton.Name = "buttonCancel";
		cancelButton.Size = new Size(86, 34);
		cancelButton.TabIndex = 1;
		cancelButton.Text = "Cancel";
		cancelButton.UseVisualStyleBackColor = false;
		openShortRefButton.BackColor = Color.White;
		openShortRefButton.FlatStyle = FlatStyle.Flat;
		openShortRefButton.Location = new Point(12, 57);
		openShortRefButton.Name = "buttonOpenShortRef";
		openShortRefButton.Size = new Size(408, 39);
		openShortRefButton.TabIndex = 2;
		openShortRefButton.Text = "Perform Open/Short/Reference Calibration";
		openShortRefButton.UseVisualStyleBackColor = false;
		openShortRefButton.Click += OnOpenShortRefCalibrationClick;
		noteLabel.ForeColor = SystemColors.Highlight;
		noteLabel.Location = new Point(12, 106);
		noteLabel.Name = "label1";
		noteLabel.Size = new Size(408, 44);
		noteLabel.TabIndex = 3;
		noteLabel.Text = "Note: The Open/Short/Reference mothod requires a reference resistor.";
		buttonPanel.BackColor = Color.Gainsboro;
		buttonPanel.Controls.Add(cancelButton);
		buttonPanel.Dock = DockStyle.Bottom;
		buttonPanel.Location = new Point(0, 153);
		buttonPanel.Name = "panel1";
		buttonPanel.Size = new Size(432, 62);
		buttonPanel.TabIndex = 4;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.WhiteSmoke;
		base.CancelButton = cancelButton;
		base.ClientSize = new Size(432, 215);
		base.Controls.Add(buttonPanel);
		base.Controls.Add(noteLabel);
		base.Controls.Add(openShortRefButton);
		base.Controls.Add(openShortButton);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FormCalibration";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Calibration";
		buttonPanel.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}
}
