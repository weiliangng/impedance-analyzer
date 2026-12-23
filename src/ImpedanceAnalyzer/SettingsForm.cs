using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class SettingsForm : Form
{
	private IContainer components;

	private RadioButton usePluginRadioButton;

	private RadioButton noPluginRadioButton;

	private Label passiveShuntLabel;

	private TextBox passiveShuntTextBox;

	private Label passiveShuntUnitLabel;

	private Label shunt1UnitLabel;

	private TextBox shunt1TextBox;

	private Label shunt1Label;

	private Label shunt2UnitLabel;

	private TextBox shunt2TextBox;

	private Label shunt2Label;

	private Label shunt3UnitLabel;

	private TextBox shunt3TextBox;

	private Label shunt3Label;

	private Label gainUnitLabel;

	private TextBox gainTextBox;

	private Label gainLabel;

	private Panel buttonPanel;

	private Button okButton;

	public SettingsForm()
	{
		InitializeComponent();
	}

	public void UpdateView()
	{
		gainTextBox.Text = AppSettings.Main.Gain.ToString("0.00");
		shunt1TextBox.Text = AppSettings.Main.Shunt0.ToString("0.00");
		shunt2TextBox.Text = AppSettings.Main.Shunt1.ToString("0.00");
		shunt3TextBox.Text = AppSettings.Main.Shunt2.ToString("0.00");
		usePluginRadioButton.Checked = AppSettings.Main.UseActivePlugIn;
		noPluginRadioButton.Checked = !AppSettings.Main.UseActivePlugIn;
		passiveShuntTextBox.Text = AppSettings.Main.PassiveShunt.ToString("0.00");
	}

	private void OnOkClick(object sender, EventArgs e)
	{
		try
		{
			AppSettings.Main.Gain = double.Parse(((Control)gainTextBox).Text);
			AppSettings.Main.Shunt0 = double.Parse(((Control)shunt1TextBox).Text);
			AppSettings.Main.Shunt1 = double.Parse(((Control)shunt2TextBox).Text);
			AppSettings.Main.Shunt2 = double.Parse(((Control)shunt3TextBox).Text);
			AppSettings.Main.UseActivePlugIn = usePluginRadioButton.Checked;
			AppSettings.Main.PassiveShunt = double.Parse(((Control)passiveShuntTextBox).Text);
			AppSettings.SaveToConfig();
			MeasurementEngine.SetCalibrationGain(0, AppSettings.Main.Shunt0);
			MeasurementEngine.SetCalibrationGain(1, AppSettings.Main.Shunt1);
			MeasurementEngine.SetCalibrationGain(2, AppSettings.Main.Shunt2);
		}
		catch
		{
			MessageBox.Show("Invalid values", "Impedance Analyzer");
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
		usePluginRadioButton = new RadioButton();
		noPluginRadioButton = new RadioButton();
		passiveShuntLabel = new Label();
		passiveShuntTextBox = new TextBox();
		passiveShuntUnitLabel = new Label();
		shunt1UnitLabel = new Label();
		shunt1TextBox = new TextBox();
		shunt1Label = new Label();
		shunt2UnitLabel = new Label();
		shunt2TextBox = new TextBox();
		shunt2Label = new Label();
		shunt3UnitLabel = new Label();
		shunt3TextBox = new TextBox();
		shunt3Label = new Label();
		gainUnitLabel = new Label();
		gainTextBox = new TextBox();
		gainLabel = new Label();
		buttonPanel = new Panel();
		okButton = new Button();
		((Control)buttonPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)usePluginRadioButton).AutoSize = true;
		usePluginRadioButton.Checked = true;
		usePluginRadioButton.Location = new Point(12, 12);
		usePluginRadioButton.Name = "radioButtonUsePlugin";
		usePluginRadioButton.Size = new Size(181, 21);
		usePluginRadioButton.TabIndex = 0;
		usePluginRadioButton.TabStop = true;
		usePluginRadioButton.Text = "Use Active Plugin Board";
		usePluginRadioButton.UseVisualStyleBackColor = true;
		noPluginRadioButton.AutoSize = true;
		noPluginRadioButton.Location = new Point(12, 130);
		noPluginRadioButton.Name = "radioButtonNoPlugin";
		noPluginRadioButton.Size = new Size(191, 21);
		noPluginRadioButton.TabIndex = 1;
		noPluginRadioButton.Text = "Use Passive Single Shunt";
		noPluginRadioButton.UseVisualStyleBackColor = true;
		passiveShuntLabel.AutoSize = true;
		passiveShuntLabel.Location = new Point(44, 172);
		passiveShuntLabel.Name = "label1";
		passiveShuntLabel.Size = new Size(49, 17);
		passiveShuntLabel.TabIndex = 2;
		passiveShuntLabel.Text = "Shunt:";
		passiveShuntTextBox.Location = new Point(99, 172);
		passiveShuntTextBox.Name = "textBoxShuntPassive";
		passiveShuntTextBox.Size = new Size(77, 22);
		passiveShuntTextBox.TabIndex = 3;
		passiveShuntTextBox.Text = "100.0";
		passiveShuntUnitLabel.AutoSize = true;
		passiveShuntUnitLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		passiveShuntUnitLabel.Location = new Point(182, 174);
		passiveShuntUnitLabel.Name = "label3";
		passiveShuntUnitLabel.Size = new Size(22, 20);
		passiveShuntUnitLabel.TabIndex = 5;
		passiveShuntUnitLabel.Text = "\u03a9";
		shunt1UnitLabel.AutoSize = true;
		shunt1UnitLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		shunt1UnitLabel.Location = new Point(193, 54);
		shunt1UnitLabel.Name = "label2";
		shunt1UnitLabel.Size = new Size(22, 20);
		shunt1UnitLabel.TabIndex = 8;
		shunt1UnitLabel.Text = "\u03a9";
		shunt1TextBox.Location = new Point(110, 52);
		shunt1TextBox.Name = "textBoxShunt1";
		shunt1TextBox.Size = new Size(77, 22);
		shunt1TextBox.TabIndex = 7;
		shunt1TextBox.Text = "34.0";
		shunt1Label.AutoSize = true;
		shunt1Label.Location = new Point(44, 52);
		shunt1Label.Name = "label4";
		shunt1Label.Size = new Size(61, 17);
		shunt1Label.TabIndex = 6;
		shunt1Label.Text = "Shunt 1:";
		shunt2UnitLabel.AutoSize = true;
		shunt2UnitLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		shunt2UnitLabel.Location = new Point(393, 54);
		shunt2UnitLabel.Name = "label5";
		shunt2UnitLabel.Size = new Size(22, 20);
		shunt2UnitLabel.TabIndex = 11;
		shunt2UnitLabel.Text = "\u03a9";
		shunt2TextBox.Location = new Point(310, 52);
		shunt2TextBox.Name = "textBoxShunt2";
		shunt2TextBox.Size = new Size(77, 22);
		shunt2TextBox.TabIndex = 10;
		shunt2TextBox.Text = "500.0";
		shunt2Label.AutoSize = true;
		shunt2Label.Location = new Point(244, 52);
		shunt2Label.Name = "label6";
		shunt2Label.Size = new Size(61, 17);
		shunt2Label.TabIndex = 9;
		shunt2Label.Text = "Shunt 2:";
		shunt3UnitLabel.AutoSize = true;
		shunt3UnitLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		shunt3UnitLabel.Location = new Point(591, 54);
		shunt3UnitLabel.Name = "label7";
		shunt3UnitLabel.Size = new Size(22, 20);
		shunt3UnitLabel.TabIndex = 14;
		shunt3UnitLabel.Text = "\u03a9";
		shunt3TextBox.Location = new Point(508, 52);
		shunt3TextBox.Name = "textBoxShunt3";
		shunt3TextBox.Size = new Size(77, 22);
		shunt3TextBox.TabIndex = 13;
		shunt3TextBox.Text = "5000.0";
		shunt3Label.AutoSize = true;
		shunt3Label.Location = new Point(442, 52);
		shunt3Label.Name = "label8";
		shunt3Label.Size = new Size(61, 17);
		shunt3Label.TabIndex = 12;
		shunt3Label.Text = "Shunt 3:";
		gainUnitLabel.AutoSize = true;
		gainUnitLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		gainUnitLabel.Location = new Point(193, 82);
		gainUnitLabel.Name = "label9";
		gainUnitLabel.Size = new Size(0, 20);
		gainUnitLabel.TabIndex = 17;
		gainTextBox.Location = new Point(110, 80);
		gainTextBox.Name = "textBoxGain";
		gainTextBox.Size = new Size(77, 22);
		gainTextBox.TabIndex = 16;
		gainTextBox.Text = "16.0";
		gainLabel.AutoSize = true;
		gainLabel.Location = new Point(44, 80);
		gainLabel.Name = "label10";
		gainLabel.Size = new Size(42, 17);
		gainLabel.TabIndex = 15;
		gainLabel.Text = "Gain:";
		buttonPanel.BackColor = Color.WhiteSmoke;
		buttonPanel.Controls.Add(okButton);
		buttonPanel.Dock = DockStyle.Bottom;
		buttonPanel.Location = new Point(0, 238);
		buttonPanel.Name = "panel1";
		buttonPanel.Size = new Size(668, 60);
		buttonPanel.TabIndex = 18;
		okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		okButton.BackColor = Color.FromArgb(13, 119, 182);
		okButton.DialogResult = DialogResult.OK;
		okButton.FlatStyle = FlatStyle.Flat;
		okButton.ForeColor = Color.White;
		okButton.Location = new Point(557, 14);
		okButton.Name = "buttonOk";
		okButton.Size = new Size(99, 34);
		okButton.TabIndex = 0;
		okButton.Text = "OK";
		okButton.UseVisualStyleBackColor = false;
		okButton.Click += OnOkClick;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.ClientSize = new Size(668, 298);
		base.Controls.Add(buttonPanel);
		base.Controls.Add(gainUnitLabel);
		base.Controls.Add(gainTextBox);
		base.Controls.Add(gainLabel);
		base.Controls.Add(shunt3UnitLabel);
		base.Controls.Add(shunt3TextBox);
		base.Controls.Add(shunt3Label);
		base.Controls.Add(shunt2UnitLabel);
		base.Controls.Add(shunt2TextBox);
		base.Controls.Add(shunt2Label);
		base.Controls.Add(shunt1UnitLabel);
		base.Controls.Add(shunt1TextBox);
		base.Controls.Add(shunt1Label);
		base.Controls.Add(passiveShuntUnitLabel);
		base.Controls.Add(passiveShuntTextBox);
		base.Controls.Add(passiveShuntLabel);
		base.Controls.Add(noPluginRadioButton);
		base.Controls.Add(usePluginRadioButton);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FormSettings";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Impedance Analyzer Settings";
		buttonPanel.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
