using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ParameterReadout : UserControl
{
	private IContainer components;

	private Label descriptionLabel;

	private Label unitLabel;

	private Label valueLabel;

	public ParameterReadout()
	{
		InitializeComponent();
	}

	public void UpdateView(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		((Control)descriptionLabel).Text = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode;
		((Control)valueLabel).Text = UnitFormatter.FormatValue(out var string_, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Value, 3, 8, bool_0: true, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Unit, bool_1: true);
		((Control)unitLabel).Text = string_;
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
		descriptionLabel = new Label();
		unitLabel = new Label();
		valueLabel = new Label();
		((Control)this).SuspendLayout();
		((Control)descriptionLabel).Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, ((byte)0));
		descriptionLabel.Location = new Point(2, 3);
		descriptionLabel.Margin = new Padding(2, 0, 2, 0);
		descriptionLabel.Name = "labelDesc";
		descriptionLabel.Size = new Size(43, 14);
		descriptionLabel.TabIndex = 0;
		descriptionLabel.Text = "Value:";
		unitLabel.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		unitLabel.Location = new Point(135, 1);
		unitLabel.Margin = new Padding(2, 0, 2, 0);
		unitLabel.Name = "labelUnit";
		unitLabel.Size = new Size(56, 19);
		unitLabel.TabIndex = 4;
		unitLabel.Text = "Unit";
		unitLabel.TextAlign = ContentAlignment.MiddleLeft;
		valueLabel.Font = new Font("Consolas", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		valueLabel.Location = new Point(56, 3);
		valueLabel.Margin = new Padding(2, 0, 2, 0);
		valueLabel.Name = "labelValue";
		valueLabel.Size = new Size(68, 19);
		valueLabel.TabIndex = 3;
		valueLabel.Text = "-000.000";
		valueLabel.TextAlign = ContentAlignment.MiddleRight;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(unitLabel);
		base.Controls.Add(valueLabel);
		base.Controls.Add(descriptionLabel);
		base.Margin = new Padding(2);
		base.Name = "DataGridItem";
		base.Size = new Size(209, 23);
		ResumeLayout(performLayout: false);
	}
}
