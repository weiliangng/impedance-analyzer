using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ParameterReadout : UserControl
{
	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Label zNApSNfRBzJELMOFIDRrffKnyCcD;

	private Label FOdcmyhapMIGhIDQCoxfvGOSefEZA;

	private Label ZzUCNUjLfqLAMIdXYuqSuedrAsgH;

	public ParameterReadout()
	{
		InitializeComponent();
	}

	public void UpdateView(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		((Control)zNApSNfRBzJELMOFIDRrffKnyCcD).Text = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode;
		((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH).Text = UnitFormatter.FormatValue(out var string_, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA, 3, 8, bool_0: true, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.fDrnHoXTAVTDkuBPUnDDbXoVDnOS, bool_1: true);
		((Control)FOdcmyhapMIGhIDQCoxfvGOSefEZA).Text = string_;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu).Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		zNApSNfRBzJELMOFIDRrffKnyCcD = new Label();
		FOdcmyhapMIGhIDQCoxfvGOSefEZA = new Label();
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH = new Label();
		((Control)this).SuspendLayout();
		((Control)zNApSNfRBzJELMOFIDRrffKnyCcD).Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, ((byte)0));
		zNApSNfRBzJELMOFIDRrffKnyCcD.Location = new Point(2, 3);
		zNApSNfRBzJELMOFIDRrffKnyCcD.Margin = new Padding(2, 0, 2, 0);
		zNApSNfRBzJELMOFIDRrffKnyCcD.Name = "labelDesc";
		zNApSNfRBzJELMOFIDRrffKnyCcD.Size = new Size(43, 14);
		zNApSNfRBzJELMOFIDRrffKnyCcD.TabIndex = 0;
		zNApSNfRBzJELMOFIDRrffKnyCcD.Text = "Value:";
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Location = new Point(135, 1);
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Margin = new Padding(2, 0, 2, 0);
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Name = "labelUnit";
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Size = new Size(56, 19);
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.TabIndex = 4;
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Text = "Unit";
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.TextAlign = ContentAlignment.MiddleLeft;
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Font = new Font("Consolas", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Location = new Point(56, 3);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Margin = new Padding(2, 0, 2, 0);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Name = "labelValue";
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Size = new Size(68, 19);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.TabIndex = 3;
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Text = "-000.000";
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.TextAlign = ContentAlignment.MiddleRight;
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(FOdcmyhapMIGhIDQCoxfvGOSefEZA);
		base.Controls.Add(ZzUCNUjLfqLAMIdXYuqSuedrAsgH);
		base.Controls.Add(zNApSNfRBzJELMOFIDRrffKnyCcD);
		base.Margin = new Padding(2);
		base.Name = "DataGridItem";
		base.Size = new Size(209, 23);
		ResumeLayout(performLayout: false);
	}
}
