using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class TraceSettingsRow : UserControl
{
	private ChartSetting chartSetting;

	private bool isUpdatingScale;

	private IContainer components;

	private Label descriptionLabel;

	private Label valueLabel;

	private Label unitLabel;

	private PictureBox colorBox;

	private ComboBox minScaleComboBox;

	private ComboBox maxScaleComboBox;

	private CheckBox showCheckBox;

	private ComboBox logLinComboBox;

	private ComboBox leftRightComboBox;

	private NumericUpDown widthNumericUpDown;

	private Label minLabel;

	private Label maxLabel;

	private Label plotLabel;

	private Label indicatorLabel;

	private Label sizeLabel;

	private CheckBox negativeCheckBox;

	private Label negativeLabel;

	private ToolTip toolTip;

	public static int ExpandedWidth => (int)(512.0 * AppInfo.GetDpiScale());

	public static int CollapsedWidth => (int)(180.0 * AppInfo.GetDpiScale());

	public bool ShowTrace => showCheckBox.Checked;

	public string Identity { get; set; }

	public int GroupId { get; set; }

	public event EventHandler SettingsChanged;

	public TraceSettingsRow()
	{
		InitializeComponent();
		ComboBox.ObjectCollection minItems = minScaleComboBox.Items;
		object[] scaleOptions = CreateScaleOptions();
		minItems.AddRange(scaleOptions);
		minScaleComboBox.SelectedIndex = 0;
		ComboBox.ObjectCollection maxItems = maxScaleComboBox.Items;
		scaleOptions = CreateScaleOptions();
		maxItems.AddRange(scaleOptions);
		maxScaleComboBox.SelectedIndex = 0;
		logLinComboBox.Items.Add("Log");
		logLinComboBox.Items.Add("Lin");
		logLinComboBox.SelectedIndex = 0;
		leftRightComboBox.Items.Add("None");
		leftRightComboBox.Items.Add("Left");
		leftRightComboBox.Items.Add("Right");
		leftRightComboBox.SelectedIndex = 0;
		widthNumericUpDown.Value = 2m;
		valueLabel.Text = string.Empty;
		unitLabel.Text = string.Empty;
		showCheckBox.CheckedChanged += OnEnabledChanged;
		leftRightComboBox.SelectedValueChanged += OnAxisSideChanged;
		logLinComboBox.SelectedValueChanged += OnLinLogChanged;
		widthNumericUpDown.ValueChanged += OnLineWidthChanged;
		maxScaleComboBox.SelectedValueChanged += OnMinScaleChanged;
		minScaleComboBox.SelectedValueChanged += OnMaxScaleChanged;
		negativeCheckBox.CheckedChanged += OnPlotNegativeChanged;
	}

	private void OnPlotNegativeChanged(object sender, EventArgs e)
	{
		chartSetting.PlotNegative = negativeCheckBox.Checked;
		NotifySettingsChanged();
	}

	private void OnMaxScaleChanged(object sender, EventArgs e)
	{
		if (!isUpdatingScale)
		{
			if (maxScaleComboBox.SelectedIndex > 0 && ((UnitOption)maxScaleComboBox.SelectedItem).Value <= ((UnitOption)minScaleComboBox.SelectedItem).Value)
			{
				isUpdatingScale = true;
				chartSetting.MaxScaleIndex = 0;
				maxScaleComboBox.SelectedIndex = 0;
				isUpdatingScale = false;
			}
			chartSetting.MinScaleIndex = minScaleComboBox.SelectedIndex;
			NotifySettingsChanged();
		}
	}

	private void OnMinScaleChanged(object sender, EventArgs e)
	{
		if (!isUpdatingScale)
		{
			if (minScaleComboBox.SelectedIndex > 0 && ((UnitOption)maxScaleComboBox.SelectedItem).Value <= ((UnitOption)minScaleComboBox.SelectedItem).Value)
			{
				isUpdatingScale = true;
				chartSetting.MinScaleIndex = 0;
				minScaleComboBox.SelectedIndex = 0;
				isUpdatingScale = false;
			}
			chartSetting.MaxScaleIndex = maxScaleComboBox.SelectedIndex;
			NotifySettingsChanged();
		}
	}

	private void OnLineWidthChanged(object sender, EventArgs e)
	{
		chartSetting.Width = (int)widthNumericUpDown.Value;
		NotifySettingsChanged();
	}

	private void OnLinLogChanged(object sender, EventArgs e)
	{
		chartSetting.LinLogIndex = logLinComboBox.SelectedIndex;
		NotifySettingsChanged();
	}

	private void OnAxisSideChanged(object sender, EventArgs e)
	{
		chartSetting.LeftRightIndex = leftRightComboBox.SelectedIndex;
		NotifySettingsChanged();
	}

	public TraceData CreateTraceData()
	{
		return new TraceData(Identity)
		{
			MaxScale = ((UnitOption)maxScaleComboBox.SelectedItem).Value,
			MinScale = ((UnitOption)minScaleComboBox.SelectedItem).Value,
			AutoMaxScale = ((maxScaleComboBox.SelectedItem.ToString() == "Auto") ? true : false),
			AutoMinScale = ((minScaleComboBox.SelectedItem.ToString() == "Auto") ? true : false),
			Color = colorBox.BackColor,
			LineWidth = (float)widthNumericUpDown.Value,
			DrawOnLeftAxis = ((leftRightComboBox.SelectedItem.ToString() == "Left") ? true : false),
			IsLogarithmic = ((logLinComboBox.SelectedItem.ToString() == "Log") ? true : false),
			ShowGridLines = !(leftRightComboBox.SelectedItem.ToString() == "None"),
			PlotNegative = negativeCheckBox.Checked
		};
	}

	private void OnEnabledChanged(object sender, EventArgs e)
	{
		chartSetting.Enabled = showCheckBox.Checked;
		NotifySettingsChanged();
	}

	private void NotifySettingsChanged()
	{
		SettingsChanged?.Invoke(this, EventArgs.Empty);
	}

	public ChartSetting GetChartSetting()
	{
		return chartSetting;
	}

	public void UpdateView(ChartSetting setting)
	{
		chartSetting = setting;
		Identity = setting.Identity;
		GroupId = setting.GroupId;
		showCheckBox.Checked = setting.Enabled;
		colorBox.BackColor = setting.Color;
		leftRightComboBox.SelectedIndex = setting.LeftRightIndex;
		logLinComboBox.SelectedIndex = setting.LinLogIndex;
		maxScaleComboBox.SelectedIndex = setting.MaxScaleIndex;
		minScaleComboBox.SelectedIndex = setting.MinScaleIndex;
		widthNumericUpDown.Value = ((decimal)setting.Width);
		negativeCheckBox.Checked = setting.PlotNegative;
		descriptionLabel.Text = setting.ShortCode;
		if (string.IsNullOrEmpty(valueLabel.Text))
		{
			valueLabel.Text = "0.000";
			unitLabel.Text = string.Empty;
		}
		UpdateControlVisibility();
	}

	public void UpdateView(DataItem dataItem)
	{
		Identity = dataItem.Identity;
		GroupId = dataItem.GroupId;
		chartSetting = AppSettings.Charts.FindByIdentity(Identity);
		if (chartSetting == null)
		{
			chartSetting = new ChartSetting(Identity);
			chartSetting.GroupId = GroupId;
			chartSetting.ShortCode = dataItem.ShortCode;
			AppSettings.Charts.Add(chartSetting);
		}
		descriptionLabel.Text = dataItem.ShortCode;
		valueLabel.Text = UnitFormatter.FormatValue(out var unitText, dataItem.Value, 3, 8, addSpaceBeforeUnit: true, dataItem.Unit, useMetricPrefix: true);
		unitLabel.Text = unitText;
		UpdateControlVisibility();
	}

	private void UpdateControlVisibility()
	{
		if (Identity == "Frequency")
		{
			showCheckBox.Visible = false;
			colorBox.Visible = false;
			leftRightComboBox.Visible = false;
			logLinComboBox.Visible = false;
			maxScaleComboBox.Visible = false;
			minScaleComboBox.Visible = false;
			widthNumericUpDown.Visible = false;
			indicatorLabel.Visible = true;
			maxLabel.Visible = true;
			minLabel.Visible = true;
			plotLabel.Visible = true;
			sizeLabel.Visible = true;
			negativeLabel.Visible = true;
		}
	}

	private UnitOption[] CreateScaleOptions()
	{
		List<UnitOption> options = new List<UnitOption>();
		options.Add(new UnitOption("Auto", -1.0));
		for (double magnitude = 10000000.0; magnitude > 1E-12; magnitude /= 10.0)
		{
			options.Add(new UnitOption(UnitFormatter.FormatValue(magnitude * 5.0, 0, 0, addSpaceBeforeUnit: false, string.Empty, useMetricPrefix: true), magnitude * 5.0));
			options.Add(new UnitOption(UnitFormatter.FormatValue(magnitude * 2.0, 0, 0, addSpaceBeforeUnit: false, string.Empty, useMetricPrefix: true), magnitude * 2.0));
			options.Add(new UnitOption(UnitFormatter.FormatValue(magnitude, 0, 0, addSpaceBeforeUnit: false, string.Empty, useMetricPrefix: true), magnitude));
		}
		return options.ToArray();
	}

	private void OnColorClick(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		try
		{
			colorDialog.Color = colorBox.BackColor;
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				colorBox.BackColor = colorDialog.Color;
				chartSetting.Color = colorDialog.Color;
				NotifySettingsChanged();
			}
		}
		finally
		{
			if (colorDialog != null)
			{
				colorDialog.Dispose();
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		components = new Container();
		descriptionLabel = new Label();
		valueLabel = new Label();
		unitLabel = new Label();
		colorBox = new PictureBox();
		minScaleComboBox = new ComboBox();
		maxScaleComboBox = new ComboBox();
		showCheckBox = new CheckBox();
		logLinComboBox = new ComboBox();
		leftRightComboBox = new ComboBox();
		widthNumericUpDown = new NumericUpDown();
		minLabel = new Label();
		maxLabel = new Label();
		plotLabel = new Label();
		indicatorLabel = new Label();
		sizeLabel = new Label();
		negativeCheckBox = new CheckBox();
		negativeLabel = new Label();
		toolTip = new ToolTip(components);
		((ISupportInitialize)colorBox).BeginInit();
		((ISupportInitialize)widthNumericUpDown).BeginInit();
		this.SuspendLayout();
		descriptionLabel.Location = new Point(13, 3);
		descriptionLabel.Name = "labelDesc";
		descriptionLabel.Size = new Size(49, 23);
		descriptionLabel.TabIndex = 0;
		descriptionLabel.Text = "Value:";
		valueLabel.Font = new Font("Consolas", 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		valueLabel.Location = new Point(56, 4);
		valueLabel.Name = "labelValue";
		valueLabel.Size = new Size(79, 23);
		valueLabel.TabIndex = 1;
		valueLabel.Text = "-000.000";
		valueLabel.TextAlign = ContentAlignment.TopRight;
		unitLabel.Location = new Point(131, 4);
		unitLabel.Name = "labelUnit";
		unitLabel.Size = new Size(43, 23);
		unitLabel.TabIndex = 2;
		unitLabel.Text = "Unit";
		colorBox.BackColor = Color.Maroon;
		colorBox.Location = new Point(201, 5);
		colorBox.Name = "pictureBoxColor";
		colorBox.Size = new Size(16, 16);
		colorBox.TabIndex = 3;
		colorBox.TabStop = false;
		toolTip.SetToolTip(colorBox, "Trace Color");
		colorBox.Click += OnColorClick;
		minScaleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		minScaleComboBox.FlatStyle = FlatStyle.Flat;
		minScaleComboBox.FormattingEnabled = true;
		minScaleComboBox.Location = new Point(226, 1);
		minScaleComboBox.Name = "comboBoxMin";
		minScaleComboBox.Size = new Size(88, 24);
		minScaleComboBox.TabIndex = 4;
		toolTip.SetToolTip(minScaleComboBox, "Minimum Scale");
		maxScaleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		maxScaleComboBox.FlatStyle = FlatStyle.Flat;
		maxScaleComboBox.FormattingEnabled = true;
		maxScaleComboBox.Location = new Point(320, 1);
		maxScaleComboBox.Name = "comboBoxMax";
		maxScaleComboBox.Size = new Size(88, 24);
		maxScaleComboBox.TabIndex = 5;
		toolTip.SetToolTip(maxScaleComboBox, "Maximum Scale");
		showCheckBox.FlatStyle = FlatStyle.Flat;
		showCheckBox.Location = new Point(178, 2);
		showCheckBox.Name = "checkBoxShow";
		showCheckBox.Size = new Size(21, 24);
		showCheckBox.TabIndex = 6;
		toolTip.SetToolTip(showCheckBox, "Plot trace.");
		showCheckBox.UseVisualStyleBackColor = true;
		logLinComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		logLinComboBox.FlatStyle = FlatStyle.Flat;
		logLinComboBox.FormattingEnabled = true;
		logLinComboBox.Location = new Point(414, 1);
		logLinComboBox.Name = "comboBoxLogLin";
		logLinComboBox.Size = new Size(66, 24);
		logLinComboBox.TabIndex = 7;
		toolTip.SetToolTip(logLinComboBox, "Linear or Logarithmic scale");
		leftRightComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		leftRightComboBox.FlatStyle = FlatStyle.Flat;
		leftRightComboBox.FormattingEnabled = true;
		leftRightComboBox.Location = new Point(486, 1);
		leftRightComboBox.Name = "comboBoxLeftRight";
		leftRightComboBox.Size = new Size(66, 24);
		leftRightComboBox.TabIndex = 8;
		toolTip.SetToolTip(leftRightComboBox, "None: Value indicators on right side, no horizontal lines.\r\nLeft: Value indicator on left, plot horizontal lines.\r\nRight Value indicator on right, plot horizontal lines.");
		widthNumericUpDown.BorderStyle = BorderStyle.FixedSingle;
		widthNumericUpDown.Location = new Point(558, 2);
		widthNumericUpDown.Maximum = new decimal(new int[4] { 9, 0, 0, 0 });
		widthNumericUpDown.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		widthNumericUpDown.Name = "numericUpDownWidth";
		widthNumericUpDown.Size = new Size(35, 22);
		widthNumericUpDown.TabIndex = 9;
		toolTip.SetToolTip(widthNumericUpDown, "Trace width.");
		widthNumericUpDown.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		minLabel.AutoSize = true;
		minLabel.Location = new Point(234, 4);
		minLabel.Name = "labelMin";
		minLabel.Size = new Size(34, 17);
		minLabel.TabIndex = 10;
		minLabel.Text = "Min:";
		toolTip.SetToolTip(minLabel, "Minimum Scale.");
		minLabel.Visible = false;
		maxLabel.AutoSize = true;
		maxLabel.Location = new Point(328, 4);
		maxLabel.Name = "labelMax";
		maxLabel.Size = new Size(37, 17);
		maxLabel.TabIndex = 11;
		maxLabel.Text = "Max:";
		toolTip.SetToolTip(maxLabel, "Maximum Scale.");
		maxLabel.Visible = false;
		plotLabel.AutoSize = true;
		plotLabel.Location = new Point(416, 4);
		plotLabel.Name = "labelPlot";
		plotLabel.Size = new Size(36, 17);
		plotLabel.TabIndex = 12;
		plotLabel.Text = "Plot:";
		toolTip.SetToolTip(plotLabel, "Linear or Logarithmic scale.");
		plotLabel.Visible = false;
		indicatorLabel.AutoSize = true;
		indicatorLabel.Location = new Point(486, 3);
		indicatorLabel.Name = "labelIndicator";
		indicatorLabel.Size = new Size(66, 17);
		indicatorLabel.TabIndex = 13;
		indicatorLabel.Text = "Indicator:";
		toolTip.SetToolTip(indicatorLabel, "None: Value indicators on right side, no horizontal lines.\r\nLeft: Value indicator on left, plot horizontal lines.\r\nRight Value indicator on right, plot horizontal lines.");
		indicatorLabel.Visible = false;
		sizeLabel.AutoSize = true;
		sizeLabel.Location = new Point(558, 4);
		sizeLabel.Name = "labelSize";
		sizeLabel.Size = new Size(39, 17);
		sizeLabel.TabIndex = 14;
		sizeLabel.Text = "Size:";
		toolTip.SetToolTip(sizeLabel, "Trace width.");
		sizeLabel.Visible = false;
		negativeCheckBox.FlatStyle = FlatStyle.Flat;
		negativeCheckBox.Location = new Point(608, 0);
		negativeCheckBox.Name = "checkBoxNeg";
		negativeCheckBox.Size = new Size(21, 24);
		negativeCheckBox.TabIndex = 15;
		toolTip.SetToolTip(negativeCheckBox, "Plot Negative Values. (only valid for linear scale, log scale will never plot negative values)");
		negativeCheckBox.UseVisualStyleBackColor = true;
		negativeLabel.AutoSize = true;
		negativeLabel.Location = new Point(602, 4);
		negativeLabel.Name = "labelNeg";
		negativeLabel.Size = new Size(38, 17);
		negativeLabel.TabIndex = 16;
		negativeLabel.Text = "Neg:";
		toolTip.SetToolTip(negativeLabel, "Plot Negative Values. (only valid for linear scale, log scale will never plot negative values)");
		negativeLabel.Visible = false;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(negativeLabel);
		base.Controls.Add(negativeCheckBox);
		base.Controls.Add(sizeLabel);
		base.Controls.Add(indicatorLabel);
		base.Controls.Add(plotLabel);
		base.Controls.Add(maxLabel);
		base.Controls.Add(minLabel);
		base.Controls.Add(widthNumericUpDown);
		base.Controls.Add(leftRightComboBox);
		base.Controls.Add(logLinComboBox);
		base.Controls.Add(showCheckBox);
		base.Controls.Add(maxScaleComboBox);
		base.Controls.Add(minScaleComboBox);
		base.Controls.Add(colorBox);
		base.Controls.Add(unitLabel);
		base.Controls.Add(valueLabel);
		base.Controls.Add(descriptionLabel);
		base.Name = "DataItem";
		base.Size = new Size(638, 25);
		((ISupportInitialize)colorBox).EndInit();
		((ISupportInitialize)widthNumericUpDown).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
