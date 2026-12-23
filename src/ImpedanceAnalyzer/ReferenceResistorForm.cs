using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class ReferenceResistorForm : Form
{
	[CompilerGenerated]
	private double resistorValue;

	private IContainer components;

	private Panel buttonPanel;

	private Button okButton;

	private Label instructionsLabel;

	private Label valuePromptLabel;

	private TextBox valueTextBox;

	private Label ohmLabel;

	private Label noteLabel;

	public double ResistorValue
	{
		[CompilerGenerated]
		get
		{
			return resistorValue;
		}
		[CompilerGenerated]
		private set
		{
			resistorValue = value;
		}
	}

	public ReferenceResistorForm()
	{
		InitializeComponent();
	}

	public void UpdateView(double value)
	{
		valueTextBox.Text = value.ToString("0.0");
	}

	private void OnOkClick(object sender, EventArgs e)
	{
		if (double.TryParse(((Control)valueTextBox).Text, out var parsedValue))
		{
			ResistorValue = parsedValue;
			((Form)this).DialogResult = DialogResult.OK;
		}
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
		buttonPanel = new Panel();
		okButton = new Button();
		instructionsLabel = new Label();
		valuePromptLabel = new Label();
		valueTextBox = new TextBox();
		ohmLabel = new Label();
		noteLabel = new Label();
		((Control)buttonPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)buttonPanel).BackColor = Color.FromArgb(224, 224, 224);
		((Control)buttonPanel).Controls.Add(((Control)okButton));
		((Control)buttonPanel).Dock = DockStyle.Bottom;
		buttonPanel.Location = new Point(0, 140);
		buttonPanel.Margin = new Padding(2, 2, 2, 2);
		buttonPanel.Name = "panel1";
		buttonPanel.Size = new Size(335, 48);
		buttonPanel.TabIndex = 0;
		okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		okButton.BackColor = Color.FromArgb(13, 119, 182);
		okButton.DialogResult = DialogResult.OK;
		okButton.FlatStyle = FlatStyle.Flat;
		okButton.ForeColor = Color.White;
		okButton.Location = new Point(252, 11);
		okButton.Margin = new Padding(2, 2, 2, 2);
		okButton.Name = "buttonOk";
		okButton.Size = new Size(74, 28);
		okButton.TabIndex = 1;
		okButton.Text = "OK";
		okButton.UseVisualStyleBackColor = false;
		okButton.Click += OnOkClick;
		instructionsLabel.AutoSize = true;
		instructionsLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		instructionsLabel.Location = new Point(18, 20);
		instructionsLabel.Margin = new Padding(2, 0, 2, 0);
		instructionsLabel.Name = "label1";
		instructionsLabel.Size = new Size(303, 17);
		instructionsLabel.TabIndex = 1;
		instructionsLabel.Text = "Prepare for calibration using reference resistor";
		valuePromptLabel.AutoSize = true;
		valuePromptLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		valuePromptLabel.Location = new Point(18, 51);
		valuePromptLabel.Margin = new Padding(2, 0, 2, 0);
		valuePromptLabel.Name = "label2";
		valuePromptLabel.Size = new Size(104, 17);
		valuePromptLabel.TabIndex = 2;
		valuePromptLabel.Text = "Resistor Value:";
		valueTextBox.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		valueTextBox.Location = new Point(116, 49);
		valueTextBox.Margin = new Padding(2, 2, 2, 2);
		valueTextBox.Name = "textBoxValue";
		valueTextBox.Size = new Size(78, 23);
		valueTextBox.TabIndex = 3;
		valueTextBox.Text = "1.000";
		valueTextBox.TextAlign = HorizontalAlignment.Right;
		ohmLabel.AutoSize = true;
		ohmLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		ohmLabel.Location = new Point(196, 51);
		ohmLabel.Margin = new Padding(2, 0, 2, 0);
		ohmLabel.Name = "label3";
		ohmLabel.Size = new Size(19, 17);
		ohmLabel.TabIndex = 4;
		ohmLabel.Text = "\u03a9";
		noteLabel.ForeColor = SystemColors.Highlight;
		noteLabel.Location = new Point(19, 89);
		noteLabel.Margin = new Padding(2, 0, 2, 0);
		noteLabel.Name = "label4";
		noteLabel.Size = new Size(280, 41);
		noteLabel.TabIndex = 5;
		noteLabel.Text = "Note: The reference resistor should be low inductance and capacitance. Use SMD resistors for best results, e.g. 0805 size.";
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.WhiteSmoke;
		base.ClientSize = new Size(335, 188);
		base.Controls.Add(noteLabel);
		base.Controls.Add(ohmLabel);
		base.Controls.Add(valueTextBox);
		base.Controls.Add(valuePromptLabel);
		base.Controls.Add(instructionsLabel);
		base.Controls.Add(buttonPanel);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Margin = new Padding(2, 2, 2, 2);
		base.Name = "FormCalibrationReference";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Open/Short/Reference Calibration";
		buttonPanel.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
