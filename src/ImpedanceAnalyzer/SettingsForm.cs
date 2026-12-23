using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class SettingsForm : Form
{
	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private RadioButton gYeBdIKQXAygMlhQsbXUqgZfuhlsA;

	private RadioButton zKEDxRenaqKagEkElLNVeNjyIxLM;

	private Label hynTgjagoXrizrkJvqgPyaNCwOAu;

	private TextBox NskCqYuWVreUUKvdIijozlMQNhMO;

	private Label EefEenfBPMZFlqMraozVuLzYxPpF;

	private Label XcwoPKQtnwObCBuHqCWgfYmCAEUM;

	private TextBox DGhrKmJmnzrHiCwvMwumgXWFYCnE;

	private Label WlTPYcdegrDaBbNDiHTLyUVWfVnrA;

	private Label wZFEtrkRijMsJFQlqHyabZcKqOyIA;

	private TextBox huvtCRQCpthcEZeZoEDhKfzdwEFhA;

	private Label IfwRXVmktiFvlHBhuxpHvZRjjJQQ;

	private Label NzKeKnvlbiMdynvpmQKqdRDQlLzo;

	private TextBox fnRbSQwVmNJAQkbBhJjrKCetLsDU;

	private Label WTJLuxmszdzOVwnDpLteiPXIVwAC;

	private Label oAwNNJtdjcClRqVtuNyEbbIgtjCO;

	private TextBox uBUFjZbMxtotwFqqFsXLaJeHMGKnc;

	private Label xnrIFWRwPTEhjOSpKbSUDfAsXic;

	private Panel JNZfOUbtvVuRQKuKZOMBXpsOspFs;

	private Button XbwbtNIVAjlQYAQtfFtsNdzIXLrm;

	public SettingsForm()
	{
		InitializeComponent();
	}

	public void UpdateView()
	{
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc.Text = AppSettings.Main.Gain.ToString("0.00");
		DGhrKmJmnzrHiCwvMwumgXWFYCnE.Text = AppSettings.Main.Shunt0.ToString("0.00");
		huvtCRQCpthcEZeZoEDhKfzdwEFhA.Text = AppSettings.Main.Shunt1.ToString("0.00");
		fnRbSQwVmNJAQkbBhJjrKCetLsDU.Text = AppSettings.Main.Shunt2.ToString("0.00");
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Checked = AppSettings.Main.UseActivePlugIn;
		zKEDxRenaqKagEkElLNVeNjyIxLM.Checked = !AppSettings.Main.UseActivePlugIn;
		NskCqYuWVreUUKvdIijozlMQNhMO.Text = AppSettings.Main.PassiveShunt.ToString("0.00");
	}

	private void OnOkClick(object sender, EventArgs e)
	{
		try
		{
			AppSettings.Main.Gain = double.Parse(((Control)uBUFjZbMxtotwFqqFsXLaJeHMGKnc).Text);
			AppSettings.Main.Shunt0 = double.Parse(((Control)DGhrKmJmnzrHiCwvMwumgXWFYCnE).Text);
			AppSettings.Main.Shunt1 = double.Parse(((Control)huvtCRQCpthcEZeZoEDhKfzdwEFhA).Text);
			AppSettings.Main.Shunt2 = double.Parse(((Control)fnRbSQwVmNJAQkbBhJjrKCetLsDU).Text);
			AppSettings.Main.UseActivePlugIn = gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Checked;
			AppSettings.Main.PassiveShunt = double.Parse(((Control)NskCqYuWVreUUKvdIijozlMQNhMO).Text);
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
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu).Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA = new RadioButton();
		zKEDxRenaqKagEkElLNVeNjyIxLM = new RadioButton();
		hynTgjagoXrizrkJvqgPyaNCwOAu = new Label();
		NskCqYuWVreUUKvdIijozlMQNhMO = new TextBox();
		EefEenfBPMZFlqMraozVuLzYxPpF = new Label();
		XcwoPKQtnwObCBuHqCWgfYmCAEUM = new Label();
		DGhrKmJmnzrHiCwvMwumgXWFYCnE = new TextBox();
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA = new Label();
		wZFEtrkRijMsJFQlqHyabZcKqOyIA = new Label();
		huvtCRQCpthcEZeZoEDhKfzdwEFhA = new TextBox();
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ = new Label();
		NzKeKnvlbiMdynvpmQKqdRDQlLzo = new Label();
		fnRbSQwVmNJAQkbBhJjrKCetLsDU = new TextBox();
		WTJLuxmszdzOVwnDpLteiPXIVwAC = new Label();
		oAwNNJtdjcClRqVtuNyEbbIgtjCO = new Label();
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc = new TextBox();
		xnrIFWRwPTEhjOSpKbSUDfAsXic = new Label();
		JNZfOUbtvVuRQKuKZOMBXpsOspFs = new Panel();
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm = new Button();
		((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)gYeBdIKQXAygMlhQsbXUqgZfuhlsA).AutoSize = true;
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Checked = true;
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Location = new Point(12, 12);
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Name = "radioButtonUsePlugin";
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Size = new Size(181, 21);
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.TabIndex = 0;
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.TabStop = true;
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.Text = "Use Active Plugin Board";
		gYeBdIKQXAygMlhQsbXUqgZfuhlsA.UseVisualStyleBackColor = true;
		zKEDxRenaqKagEkElLNVeNjyIxLM.AutoSize = true;
		zKEDxRenaqKagEkElLNVeNjyIxLM.Location = new Point(12, 130);
		zKEDxRenaqKagEkElLNVeNjyIxLM.Name = "radioButtonNoPlugin";
		zKEDxRenaqKagEkElLNVeNjyIxLM.Size = new Size(191, 21);
		zKEDxRenaqKagEkElLNVeNjyIxLM.TabIndex = 1;
		zKEDxRenaqKagEkElLNVeNjyIxLM.Text = "Use Passive Single Shunt";
		zKEDxRenaqKagEkElLNVeNjyIxLM.UseVisualStyleBackColor = true;
		hynTgjagoXrizrkJvqgPyaNCwOAu.AutoSize = true;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Location = new Point(44, 172);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Name = "label1";
		hynTgjagoXrizrkJvqgPyaNCwOAu.Size = new Size(49, 17);
		hynTgjagoXrizrkJvqgPyaNCwOAu.TabIndex = 2;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Text = "Shunt:";
		NskCqYuWVreUUKvdIijozlMQNhMO.Location = new Point(99, 172);
		NskCqYuWVreUUKvdIijozlMQNhMO.Name = "textBoxShuntPassive";
		NskCqYuWVreUUKvdIijozlMQNhMO.Size = new Size(77, 22);
		NskCqYuWVreUUKvdIijozlMQNhMO.TabIndex = 3;
		NskCqYuWVreUUKvdIijozlMQNhMO.Text = "100.0";
		EefEenfBPMZFlqMraozVuLzYxPpF.AutoSize = true;
		EefEenfBPMZFlqMraozVuLzYxPpF.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		EefEenfBPMZFlqMraozVuLzYxPpF.Location = new Point(182, 174);
		EefEenfBPMZFlqMraozVuLzYxPpF.Name = "label3";
		EefEenfBPMZFlqMraozVuLzYxPpF.Size = new Size(22, 20);
		EefEenfBPMZFlqMraozVuLzYxPpF.TabIndex = 5;
		EefEenfBPMZFlqMraozVuLzYxPpF.Text = "\u03a9";
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.AutoSize = true;
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Location = new Point(193, 54);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Name = "label2";
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Size = new Size(22, 20);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.TabIndex = 8;
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Text = "\u03a9";
		DGhrKmJmnzrHiCwvMwumgXWFYCnE.Location = new Point(110, 52);
		DGhrKmJmnzrHiCwvMwumgXWFYCnE.Name = "textBoxShunt1";
		DGhrKmJmnzrHiCwvMwumgXWFYCnE.Size = new Size(77, 22);
		DGhrKmJmnzrHiCwvMwumgXWFYCnE.TabIndex = 7;
		DGhrKmJmnzrHiCwvMwumgXWFYCnE.Text = "34.0";
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.AutoSize = true;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Location = new Point(44, 52);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Name = "label4";
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Size = new Size(61, 17);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.TabIndex = 6;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Text = "Shunt 1:";
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.AutoSize = true;
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Location = new Point(393, 54);
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Name = "label5";
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Size = new Size(22, 20);
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.TabIndex = 11;
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Text = "\u03a9";
		huvtCRQCpthcEZeZoEDhKfzdwEFhA.Location = new Point(310, 52);
		huvtCRQCpthcEZeZoEDhKfzdwEFhA.Name = "textBoxShunt2";
		huvtCRQCpthcEZeZoEDhKfzdwEFhA.Size = new Size(77, 22);
		huvtCRQCpthcEZeZoEDhKfzdwEFhA.TabIndex = 10;
		huvtCRQCpthcEZeZoEDhKfzdwEFhA.Text = "500.0";
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.AutoSize = true;
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Location = new Point(244, 52);
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Name = "label6";
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Size = new Size(61, 17);
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.TabIndex = 9;
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Text = "Shunt 2:";
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.AutoSize = true;
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Location = new Point(591, 54);
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Name = "label7";
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Size = new Size(22, 20);
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.TabIndex = 14;
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Text = "\u03a9";
		fnRbSQwVmNJAQkbBhJjrKCetLsDU.Location = new Point(508, 52);
		fnRbSQwVmNJAQkbBhJjrKCetLsDU.Name = "textBoxShunt3";
		fnRbSQwVmNJAQkbBhJjrKCetLsDU.Size = new Size(77, 22);
		fnRbSQwVmNJAQkbBhJjrKCetLsDU.TabIndex = 13;
		fnRbSQwVmNJAQkbBhJjrKCetLsDU.Text = "5000.0";
		WTJLuxmszdzOVwnDpLteiPXIVwAC.AutoSize = true;
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Location = new Point(442, 52);
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Name = "label8";
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Size = new Size(61, 17);
		WTJLuxmszdzOVwnDpLteiPXIVwAC.TabIndex = 12;
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Text = "Shunt 3:";
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.AutoSize = true;
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Location = new Point(193, 82);
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Name = "label9";
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Size = new Size(0, 20);
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.TabIndex = 17;
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc.Location = new Point(110, 80);
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc.Name = "textBoxGain";
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc.Size = new Size(77, 22);
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc.TabIndex = 16;
		uBUFjZbMxtotwFqqFsXLaJeHMGKnc.Text = "16.0";
		xnrIFWRwPTEhjOSpKbSUDfAsXic.AutoSize = true;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Location = new Point(44, 80);
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Name = "label10";
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Size = new Size(42, 17);
		xnrIFWRwPTEhjOSpKbSUDfAsXic.TabIndex = 15;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Text = "Gain:";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.BackColor = Color.WhiteSmoke;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Controls.Add(XbwbtNIVAjlQYAQtfFtsNdzIXLrm);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Dock = DockStyle.Bottom;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Location = new Point(0, 238);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Name = "panel1";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Size = new Size(668, 60);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.TabIndex = 18;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.BackColor = Color.FromArgb(13, 119, 182);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.DialogResult = DialogResult.OK;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.FlatStyle = FlatStyle.Flat;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.ForeColor = Color.White;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Location = new Point(557, 14);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Name = "buttonOk";
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Size = new Size(99, 34);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.TabIndex = 0;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Text = "OK";
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.UseVisualStyleBackColor = false;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Click += OnOkClick;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.ClientSize = new Size(668, 298);
		base.Controls.Add(JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		base.Controls.Add(oAwNNJtdjcClRqVtuNyEbbIgtjCO);
		base.Controls.Add(uBUFjZbMxtotwFqqFsXLaJeHMGKnc);
		base.Controls.Add(xnrIFWRwPTEhjOSpKbSUDfAsXic);
		base.Controls.Add(NzKeKnvlbiMdynvpmQKqdRDQlLzo);
		base.Controls.Add(fnRbSQwVmNJAQkbBhJjrKCetLsDU);
		base.Controls.Add(WTJLuxmszdzOVwnDpLteiPXIVwAC);
		base.Controls.Add(wZFEtrkRijMsJFQlqHyabZcKqOyIA);
		base.Controls.Add(huvtCRQCpthcEZeZoEDhKfzdwEFhA);
		base.Controls.Add(IfwRXVmktiFvlHBhuxpHvZRjjJQQ);
		base.Controls.Add(XcwoPKQtnwObCBuHqCWgfYmCAEUM);
		base.Controls.Add(DGhrKmJmnzrHiCwvMwumgXWFYCnE);
		base.Controls.Add(WlTPYcdegrDaBbNDiHTLyUVWfVnrA);
		base.Controls.Add(EefEenfBPMZFlqMraozVuLzYxPpF);
		base.Controls.Add(NskCqYuWVreUUKvdIijozlMQNhMO);
		base.Controls.Add(hynTgjagoXrizrkJvqgPyaNCwOAu);
		base.Controls.Add(zKEDxRenaqKagEkElLNVeNjyIxLM);
		base.Controls.Add(gYeBdIKQXAygMlhQsbXUqgZfuhlsA);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FormSettings";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Impedance Analyzer Settings";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
