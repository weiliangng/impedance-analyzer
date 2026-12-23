using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class ReferenceResistorForm : Form
{
	[CompilerGenerated]
	private double CAdhrGuXyLSmPCzDCttJxiFyuCjc;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Panel JNZfOUbtvVuRQKuKZOMBXpsOspFs;

	private Button XbwbtNIVAjlQYAQtfFtsNdzIXLrm;

	private Label hynTgjagoXrizrkJvqgPyaNCwOAu;

	private Label XcwoPKQtnwObCBuHqCWgfYmCAEUM;

	private TextBox DKgspzDjKZwBVJhoQekJilQknOHPA;

	private Label EefEenfBPMZFlqMraozVuLzYxPpF;

	private Label WlTPYcdegrDaBbNDiHTLyUVWfVnrA;

	public double GQoBAKAlGtmXHlVWDfuCMdfPDJgyA
	{
		[CompilerGenerated]
		get
		{
			return CAdhrGuXyLSmPCzDCttJxiFyuCjc;
		}
		[CompilerGenerated]
		private set
		{
			CAdhrGuXyLSmPCzDCttJxiFyuCjc = value;
		}
	}

	public ReferenceResistorForm()
	{
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
	}

	public void OkgXUhaRAjZwAsGLhWxICuwPySlC(double double_0)
	{
		DKgspzDjKZwBVJhoQekJilQknOHPA.Text = double_0.ToString("0.0");
	}

	private void xbPGdwRfBtKacAqWRPEAkzdogBAC(object sender, EventArgs e)
	{
		if (double.TryParse(smethod_0((Control)DKgspzDjKZwBVJhoQekJilQknOHPA), out var result))
		{
			GQoBAKAlGtmXHlVWDfuCMdfPDJgyA = result;
			smethod_1((Form)this, DialogResult.OK);
		}
	}

	protected virtual void wPoDbXJRtMJHefcjsXSgCPgXfSxwA(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			smethod_2((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		Dispose(disposing);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		JNZfOUbtvVuRQKuKZOMBXpsOspFs = smethod_3();
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm = smethod_4();
		hynTgjagoXrizrkJvqgPyaNCwOAu = smethod_5();
		XcwoPKQtnwObCBuHqCWgfYmCAEUM = smethod_5();
		DKgspzDjKZwBVJhoQekJilQknOHPA = smethod_6();
		EefEenfBPMZFlqMraozVuLzYxPpF = smethod_5();
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA = smethod_5();
		smethod_7((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		smethod_8((Control)this);
		smethod_9((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs, Color.FromArgb(224, 224, 224));
		smethod_11(smethod_10((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs), (Control)XbwbtNIVAjlQYAQtfFtsNdzIXLrm);
		smethod_12((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs, DockStyle.Bottom);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Location = new Point(0, 140);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Margin = new Padding(2, 2, 2, 2);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Name = "panel1";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Size = new Size(335, 48);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.TabIndex = 0;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.BackColor = Color.FromArgb(13, 119, 182);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.DialogResult = DialogResult.OK;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.FlatStyle = FlatStyle.Flat;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.ForeColor = Color.White;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Location = new Point(252, 11);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Margin = new Padding(2, 2, 2, 2);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Name = "buttonOk";
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Size = new Size(74, 28);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.TabIndex = 1;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Text = "OK";
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.UseVisualStyleBackColor = false;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Click += xbPGdwRfBtKacAqWRPEAkzdogBAC;
		hynTgjagoXrizrkJvqgPyaNCwOAu.AutoSize = true;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Location = new Point(18, 20);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Margin = new Padding(2, 0, 2, 0);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Name = "label1";
		hynTgjagoXrizrkJvqgPyaNCwOAu.Size = new Size(303, 17);
		hynTgjagoXrizrkJvqgPyaNCwOAu.TabIndex = 1;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Text = "Prepare for calibration using reference resistor";
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.AutoSize = true;
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Location = new Point(18, 51);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Margin = new Padding(2, 0, 2, 0);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Name = "label2";
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Size = new Size(104, 17);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.TabIndex = 2;
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Text = "Resistor Value:";
		DKgspzDjKZwBVJhoQekJilQknOHPA.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		DKgspzDjKZwBVJhoQekJilQknOHPA.Location = new Point(116, 49);
		DKgspzDjKZwBVJhoQekJilQknOHPA.Margin = new Padding(2, 2, 2, 2);
		DKgspzDjKZwBVJhoQekJilQknOHPA.Name = "textBoxValue";
		DKgspzDjKZwBVJhoQekJilQknOHPA.Size = new Size(78, 23);
		DKgspzDjKZwBVJhoQekJilQknOHPA.TabIndex = 3;
		DKgspzDjKZwBVJhoQekJilQknOHPA.Text = "1.000";
		DKgspzDjKZwBVJhoQekJilQknOHPA.TextAlign = HorizontalAlignment.Right;
		EefEenfBPMZFlqMraozVuLzYxPpF.AutoSize = true;
		EefEenfBPMZFlqMraozVuLzYxPpF.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		EefEenfBPMZFlqMraozVuLzYxPpF.Location = new Point(196, 51);
		EefEenfBPMZFlqMraozVuLzYxPpF.Margin = new Padding(2, 0, 2, 0);
		EefEenfBPMZFlqMraozVuLzYxPpF.Name = "label3";
		EefEenfBPMZFlqMraozVuLzYxPpF.Size = new Size(19, 17);
		EefEenfBPMZFlqMraozVuLzYxPpF.TabIndex = 4;
		EefEenfBPMZFlqMraozVuLzYxPpF.Text = "\u03a9";
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.ForeColor = SystemColors.Highlight;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Location = new Point(19, 89);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Margin = new Padding(2, 0, 2, 0);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Name = "label4";
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Size = new Size(280, 41);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.TabIndex = 5;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Text = "Note: The reference resistor should be low inductance and capacitance. Use SMD resistors for best results, e.g. 0805 size.";
		base.AutoScaleDimensions = new SizeF(6f, 13f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.WhiteSmoke;
		base.ClientSize = new Size(335, 188);
		base.Controls.Add(WlTPYcdegrDaBbNDiHTLyUVWfVnrA);
		base.Controls.Add(EefEenfBPMZFlqMraozVuLzYxPpF);
		base.Controls.Add(DKgspzDjKZwBVJhoQekJilQknOHPA);
		base.Controls.Add(XcwoPKQtnwObCBuHqCWgfYmCAEUM);
		base.Controls.Add(hynTgjagoXrizrkJvqgPyaNCwOAu);
		base.Controls.Add(JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Margin = new Padding(2, 2, 2, 2);
		base.Name = "FormCalibrationReference";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Open/Short/Reference Calibration";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	internal static string smethod_0(Control control_0)
	{
		return control_0.Text;
	}

	internal static void smethod_1(Form form_0, DialogResult dialogResult_0)
	{
		form_0.DialogResult = dialogResult_0;
	}

	internal static void smethod_2(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static Panel smethod_3()
	{
		return new Panel();
	}

	internal static Button smethod_4()
	{
		return new Button();
	}

	internal static Label smethod_5()
	{
		return new Label();
	}

	internal static TextBox smethod_6()
	{
		return new TextBox();
	}

	internal static void smethod_7(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_8(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_9(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static Control.ControlCollection smethod_10(Control control_0)
	{
		return control_0.Controls;
	}

	internal static void smethod_11(Control.ControlCollection controlCollection_0, Control control_0)
	{
		controlCollection_0.Add(control_0);
	}

	internal static void smethod_12(Control control_0, DockStyle dockStyle_0)
	{
		control_0.Dock = dockStyle_0;
	}
}
