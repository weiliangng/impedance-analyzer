using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class TraceSettingsRow : UserControl
{
	private ChartSetting chartSetting;

	private bool isUpdatingScale;

	[CompilerGenerated]
	private EventHandler settingsChangedHandlers;

	[CompilerGenerated]
	private string identity;

	[CompilerGenerated]
	private int groupId;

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

	public string Identity
	{
		[CompilerGenerated]
		get
		{
			return identity;
		}
		[CompilerGenerated]
		set
		{
			identity = value;
		}
	}

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return groupId;
		}
		[CompilerGenerated]
		set
		{
			groupId = value;
		}
	}

	public event EventHandler SettingsChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.settingsChangedHandlers;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.settingsChangedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.settingsChangedHandlers;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.settingsChangedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public TraceSettingsRow()
	{
		InitializeComponent();
		ComboBox.ObjectCollection objectCollection_ = minScaleComboBox.Items;
		object[] object_ = CreateScaleOptions();
		objectCollection_.AddRange(object_);
		((ListControl)minScaleComboBox).SelectedIndex = 0;
		ComboBox.ObjectCollection objectCollection_2 = maxScaleComboBox.Items;
		object_ = CreateScaleOptions();
		objectCollection_2.AddRange(object_);
		((ListControl)maxScaleComboBox).SelectedIndex = 0;
		logLinComboBox.Items.Add(((object)"Log"));
		logLinComboBox.Items.Add(((object)"Lin"));
		((ListControl)logLinComboBox).SelectedIndex = 0;
		leftRightComboBox.Items.Add(((object)"None"));
		leftRightComboBox.Items.Add(((object)"Left"));
		leftRightComboBox.Items.Add(((object)"Right"));
		((ListControl)leftRightComboBox).SelectedIndex = 0;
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
			if (((ListControl)maxScaleComboBox).SelectedIndex > 0 && ((UnitOption)maxScaleComboBox.SelectedItem).Value <= ((UnitOption)minScaleComboBox.SelectedItem).Value)
			{
				isUpdatingScale = true;
				chartSetting.MaxScaleIndex = 0;
				((ListControl)maxScaleComboBox).SelectedIndex = 0;
				isUpdatingScale = false;
			}
			chartSetting.MinScaleIndex = ((ListControl)minScaleComboBox).SelectedIndex;
			NotifySettingsChanged();
		}
	}

	private void OnMinScaleChanged(object sender, EventArgs e)
	{
		if (!isUpdatingScale)
		{
			if (((ListControl)minScaleComboBox).SelectedIndex > 0 && ((UnitOption)maxScaleComboBox.SelectedItem).Value <= ((UnitOption)minScaleComboBox.SelectedItem).Value)
			{
				isUpdatingScale = true;
				chartSetting.MinScaleIndex = 0;
				((ListControl)minScaleComboBox).SelectedIndex = 0;
				isUpdatingScale = false;
			}
			chartSetting.MaxScaleIndex = ((ListControl)maxScaleComboBox).SelectedIndex;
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
		chartSetting.LinLogIndex = ((ListControl)logLinComboBox).SelectedIndex;
		NotifySettingsChanged();
	}

	private void OnAxisSideChanged(object sender, EventArgs e)
	{
		chartSetting.LeftRightIndex = ((ListControl)leftRightComboBox).SelectedIndex;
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
			Color = ((Control)colorBox).BackColor,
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
		if (this.settingsChangedHandlers != null)
		{
			this.settingsChangedHandlers(this, EventArgs.Empty);
		}
	}

	public ChartSetting GetChartSetting()
	{
		return chartSetting;
	}

	public void UpdateView(ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0)
	{
		chartSetting = qfXMrWoookIQhOQpopYlASCBtTYQ_0;
		Identity = qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity;
		GroupId = qfXMrWoookIQhOQpopYlASCBtTYQ_0.GroupId;
		showCheckBox.Checked = qfXMrWoookIQhOQpopYlASCBtTYQ_0.Enabled;
		((Control)colorBox).BackColor = qfXMrWoookIQhOQpopYlASCBtTYQ_0.Color;
		((ListControl)leftRightComboBox).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.LeftRightIndex;
		((ListControl)logLinComboBox).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.LinLogIndex;
		((ListControl)maxScaleComboBox).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.MaxScaleIndex;
		((ListControl)minScaleComboBox).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.MinScaleIndex;
		widthNumericUpDown.Value = ((decimal)qfXMrWoookIQhOQpopYlASCBtTYQ_0.Width);
		negativeCheckBox.Checked = qfXMrWoookIQhOQpopYlASCBtTYQ_0.PlotNegative;
		((Control)descriptionLabel).Text = qfXMrWoookIQhOQpopYlASCBtTYQ_0.ShortCode;
		if (string.IsNullOrEmpty(((Control)valueLabel).Text))
		{
			((Control)valueLabel).Text = "0.000";
			((Control)unitLabel).Text = string.Empty;
		}
		UpdateControlVisibility();
	}

	public void UpdateView(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		Identity = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity;
		GroupId = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GroupId;
		chartSetting = AppSettings.Charts.FindByIdentity(Identity);
		if (chartSetting == null)
		{
			chartSetting = new ChartSetting(Identity);
			chartSetting.GroupId = GroupId;
			chartSetting.ShortCode = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode;
			AppSettings.Charts.Add(chartSetting);
		}
		((Control)descriptionLabel).Text = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode;
		((Control)valueLabel).Text = UnitFormatter.FormatValue(out var string_, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Value, 3, 8, bool_0: true, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Unit, bool_1: true);
		((Control)unitLabel).Text = string_;
		UpdateControlVisibility();
	}

	private void UpdateControlVisibility()
	{
		if ((Identity == "Frequency"))
		{
			((Control)showCheckBox).Visible = false;
			((Control)colorBox).Visible = false;
			((Control)leftRightComboBox).Visible = false;
			((Control)logLinComboBox).Visible = false;
			((Control)maxScaleComboBox).Visible = false;
			((Control)minScaleComboBox).Visible = false;
			((Control)widthNumericUpDown).Visible = false;
			((Control)indicatorLabel).Visible = true;
			((Control)maxLabel).Visible = true;
			((Control)minLabel).Visible = true;
			((Control)plotLabel).Visible = true;
			((Control)sizeLabel).Visible = true;
			((Control)negativeLabel).Visible = true;
		}
	}

	private UnitOption[] CreateScaleOptions()
	{
		List<UnitOption> list = new List<UnitOption>();
		list.Add(new UnitOption("Auto", -1.0));
		for (double num = 10000000.0; num > 1E-12; num /= 10.0)
		{
			list.Add(new UnitOption(UnitFormatter.FormatValue(num * 5.0, 0, 0, bool_0: false, string.Empty, bool_1: true), num * 5.0));
			list.Add(new UnitOption(UnitFormatter.FormatValue(num * 2.0, 0, 0, bool_0: false, string.Empty, bool_1: true), num * 2.0));
			list.Add(new UnitOption(UnitFormatter.FormatValue(num, 0, 0, bool_0: false, string.Empty, bool_1: true), num));
		}
		return list.ToArray();
	}

	private void OnColorClick(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		try
		{
			colorDialog.Color = ((Control)colorBox).BackColor;
			if (((CommonDialog)colorDialog).ShowDialog() == DialogResult.OK)
			{
				((Control)colorBox).BackColor = colorDialog.Color;
				chartSetting.Color = colorDialog.Color;
				NotifySettingsChanged();
			}
		}
		finally
		{
			if (colorDialog != null)
			{
				((IDisposable)colorDialog).Dispose();
			}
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
		((Control)this).SuspendLayout();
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
