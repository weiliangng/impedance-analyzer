using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public class ErrorDialogForm : Form
{
	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private PictureBox eZmccyCSZUaxeidNKuMWWnMlsOKaA;

	private Panel JNZfOUbtvVuRQKuKZOMBXpsOspFs;

	private Button XbwbtNIVAjlQYAQtfFtsNdzIXLrm;

	private LinkLabel BXvXeyulTpwfQEoKoZkzOBPQjTGf;

	private Label WtSZlXgmEcmeEBYIZrLjETrFhZcS;

	private LinkLabel WClCYWQRSrYtwruZPiMyYNfafSkB;

	public string GsRDOGtnbwEhApTjhcBsChRRNIWm
	{
		set
		{
			SetText((Control)WtSZlXgmEcmeEBYIZrLjETrFhZcS, value);
		}
	}

	public ErrorDialogForm()
	{
		InitializeComponent();
	}

	private void OnLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Start2(AppInfo.GetYouTubeUrl());
	}

	private void OnSecondLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Start2(AppInfo.GetYouTubeUrl());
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
		ComponentResourceManager componentResourceManager = CreateComponentResourceManager(GetTypeFromHandle2(typeof(ErrorDialogForm).TypeHandle));
		eZmccyCSZUaxeidNKuMWWnMlsOKaA = CreatePictureBox();
		JNZfOUbtvVuRQKuKZOMBXpsOspFs = CreatePanel();
		WClCYWQRSrYtwruZPiMyYNfafSkB = CreateLinkLabel();
		BXvXeyulTpwfQEoKoZkzOBPQjTGf = CreateLinkLabel();
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm = CreateButton();
		WtSZlXgmEcmeEBYIZrLjETrFhZcS = CreateLabel();
		BeginInit2((ISupportInitialize)eZmccyCSZUaxeidNKuMWWnMlsOKaA);
		SuspendLayout2((Control)JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		SuspendLayout3((Control)this);
		eZmccyCSZUaxeidNKuMWWnMlsOKaA.Location = new Point(17, 25);
		eZmccyCSZUaxeidNKuMWWnMlsOKaA.Name = "pictureBox1";
		eZmccyCSZUaxeidNKuMWWnMlsOKaA.Size = new Size(65, 63);
		eZmccyCSZUaxeidNKuMWWnMlsOKaA.SizeMode = PictureBoxSizeMode.Zoom;
		eZmccyCSZUaxeidNKuMWWnMlsOKaA.TabIndex = 0;
		eZmccyCSZUaxeidNKuMWWnMlsOKaA.TabStop = false;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.BackColor = Color.WhiteSmoke;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Controls.Add(WClCYWQRSrYtwruZPiMyYNfafSkB);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Controls.Add(BXvXeyulTpwfQEoKoZkzOBPQjTGf);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Controls.Add(XbwbtNIVAjlQYAQtfFtsNdzIXLrm);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Dock = DockStyle.Bottom;
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Location = new Point(0, 183);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Name = "panel1";
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.Size = new Size(549, 60);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.TabIndex = 1;
		WClCYWQRSrYtwruZPiMyYNfafSkB.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		WClCYWQRSrYtwruZPiMyYNfafSkB.AutoSize = true;
		WClCYWQRSrYtwruZPiMyYNfafSkB.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		WClCYWQRSrYtwruZPiMyYNfafSkB.LinkColor = Color.FromArgb(13, 119, 182);
		WClCYWQRSrYtwruZPiMyYNfafSkB.Location = new Point(152, 17);
		WClCYWQRSrYtwruZPiMyYNfafSkB.Name = "linkLabelReportBug";
		WClCYWQRSrYtwruZPiMyYNfafSkB.Size = new Size(109, 25);
		WClCYWQRSrYtwruZPiMyYNfafSkB.TabIndex = 21;
		WClCYWQRSrYtwruZPiMyYNfafSkB.TabStop = true;
		WClCYWQRSrYtwruZPiMyYNfafSkB.Text = "Report Bug";
		WClCYWQRSrYtwruZPiMyYNfafSkB.LinkClicked += OnSecondLinkClicked;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.AutoSize = true;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.LinkColor = Color.FromArgb(13, 119, 182);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Location = new Point(12, 17);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Name = "linkLabelHelp";
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Size = new Size(100, 25);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.TabIndex = 20;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.TabStop = true;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Text = "View Help";
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.LinkClicked += OnLinkClicked;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.BackColor = Color.FromArgb(13, 119, 182);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.DialogResult = DialogResult.OK;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.FlatStyle = FlatStyle.Flat;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.ForeColor = Color.White;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Location = new Point(438, 14);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Name = "buttonOk";
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Size = new Size(99, 34);
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.TabIndex = 0;
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.Text = "OK";
		XbwbtNIVAjlQYAQtfFtsNdzIXLrm.UseVisualStyleBackColor = false;
		WtSZlXgmEcmeEBYIZrLjETrFhZcS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		WtSZlXgmEcmeEBYIZrLjETrFhZcS.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		WtSZlXgmEcmeEBYIZrLjETrFhZcS.Location = new Point(109, 25);
		WtSZlXgmEcmeEBYIZrLjETrFhZcS.Name = "labelText";
		WtSZlXgmEcmeEBYIZrLjETrFhZcS.Size = new Size(428, 146);
		WtSZlXgmEcmeEBYIZrLjETrFhZcS.TabIndex = 2;
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = Color.White;
		base.ClientSize = new Size(549, 243);
		base.Controls.Add(WtSZlXgmEcmeEBYIZrLjETrFhZcS);
		base.Controls.Add(JNZfOUbtvVuRQKuKZOMBXpsOspFs);
		base.Controls.Add(eZmccyCSZUaxeidNKuMWWnMlsOKaA);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		base.Name = "FormErrorDialog";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Impedance Analyzer";
		((ISupportInitialize)eZmccyCSZUaxeidNKuMWWnMlsOKaA).EndInit();
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.ResumeLayout(performLayout: false);
		JNZfOUbtvVuRQKuKZOMBXpsOspFs.PerformLayout();
		ResumeLayout(performLayout: false);
	}

	internal static void SetText(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static Process Start2(string string_0)
	{
		return Process.Start(string_0);
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static Type GetTypeFromHandle2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	internal static ComponentResourceManager CreateComponentResourceManager(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	internal static PictureBox CreatePictureBox()
	{
		return new PictureBox();
	}

	internal static Panel CreatePanel()
	{
		return new Panel();
	}

	internal static LinkLabel CreateLinkLabel()
	{
		return new LinkLabel();
	}

	internal static Button CreateButton()
	{
		return new Button();
	}

	internal static Label CreateLabel()
	{
		return new Label();
	}

	internal static void BeginInit2(ISupportInitialize isupportInitialize_0)
	{
		isupportInitialize_0.BeginInit();
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SuspendLayout3(Control control_0)
	{
		control_0.SuspendLayout();
	}
}
