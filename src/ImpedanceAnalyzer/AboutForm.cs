using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public class AboutForm : Form
{
	private IContainer components;

	private Label descriptionLabel;

	private Label versionLabel;

	private Label copyrightLabel;

	private Label titleLabel;

	private PictureBox logoPictureBox;

	private Button okButton;

	private LinkLabel releaseNotesLink;

	private SaveFileDialog saveFileDialog;

	private Label secondDescriptionLabel;

	private Label lastUpdateCheckLabel;

	private Label freeSoftwareLabel;

	public AboutForm()
	{
		InitializeComponent();
	}

	private void OnLoad(object sender, EventArgs e)
	{
		((Control)versionLabel).Text = (AboutResources.Version + " " + AppInfo.GetVersionText());
		((Control)lastUpdateCheckLabel).Text = string.Empty;
	}

	private void OnReleaseNotesLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(AppInfo.GetYouTubeUrl());
	}

	private void OnOkClick(object sender, EventArgs e)
	{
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(Type.GetTypeFromHandle(typeof(AboutForm).TypeHandle));
		descriptionLabel = new Label();
		versionLabel = new Label();
		copyrightLabel = new Label();
		titleLabel = new Label();
		logoPictureBox = new PictureBox();
		okButton = new Button();
		releaseNotesLink = new LinkLabel();
		saveFileDialog = new SaveFileDialog();
		secondDescriptionLabel = new Label();
		lastUpdateCheckLabel = new Label();
		freeSoftwareLabel = new Label();
		((ISupportInitialize)logoPictureBox).BeginInit();
		((Control)this).SuspendLayout();
		((Control)descriptionLabel).Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
		descriptionLabel.Location = new Point(9, 118);
		descriptionLabel.Name = "label4";
		descriptionLabel.Size = new Size(739, 135);
		descriptionLabel.TabIndex = 18;
		descriptionLabel.Text = componentResourceManager.GetString("label4.Text");
		descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
		versionLabel.Location = new Point(521, 80);
		versionLabel.Name = "labelVersion";
		versionLabel.Size = new Size(159, 17);
		versionLabel.TabIndex = 17;
		versionLabel.Text = "Version 1.2.6";
		versionLabel.TextAlign = ContentAlignment.TopRight;
		copyrightLabel.AutoSize = true;
		copyrightLabel.Font = new Font("Microsoft Sans Serif", 10.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		copyrightLabel.Location = new Point(137, 80);
		copyrightLabel.Name = "label2";
		copyrightLabel.Size = new Size(282, 24);
		copyrightLabel.TabIndex = 16;
		copyrightLabel.Text = "Copyright 2025 by TheStuffMade";
		titleLabel.AutoSize = true;
		titleLabel.Font = new Font("Microsoft Sans Serif", 36f, FontStyle.Bold, GraphicsUnit.Point, 0);
		titleLabel.Location = new Point(128, 1);
		titleLabel.Name = "label1";
		titleLabel.Size = new Size(591, 69);
		titleLabel.TabIndex = 15;
		titleLabel.Text = "Impedance Analyzer";
		logoPictureBox.Image = AppImages.Ohm;
		logoPictureBox.Location = new Point(12, 12);
		logoPictureBox.Name = "pictureBox1";
		logoPictureBox.Size = new Size(110, 96);
		logoPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
		logoPictureBox.TabIndex = 14;
		logoPictureBox.TabStop = false;
		okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		okButton.BackColor = Color.FromArgb(13, 119, 182);
		okButton.DialogResult = DialogResult.Cancel;
		okButton.FlatStyle = FlatStyle.Flat;
		okButton.ForeColor = Color.White;
		okButton.Location = new Point(644, 418);
		okButton.Name = "buttonOK";
		okButton.Size = new Size(102, 36);
		okButton.TabIndex = 13;
		okButton.Text = "OK";
		okButton.UseVisualStyleBackColor = false;
		okButton.Click += OnOkClick;
		releaseNotesLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		releaseNotesLink.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		releaseNotesLink.LinkColor = Color.FromArgb(13, 119, 182);
		releaseNotesLink.Location = new Point(7, 429);
		releaseNotesLink.Name = "linkLabelReleaseNote";
		releaseNotesLink.Size = new Size(194, 25);
		releaseNotesLink.TabIndex = 19;
		releaseNotesLink.TabStop = true;
		releaseNotesLink.Text = "View Release Notes";
		releaseNotesLink.LinkClicked += OnReleaseNotesLinkClicked;
		secondDescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		secondDescriptionLabel.Location = new Point(9, 256);
		secondDescriptionLabel.Name = "label3";
		secondDescriptionLabel.Size = new Size(739, 110);
		secondDescriptionLabel.TabIndex = 20;
		secondDescriptionLabel.Text = componentResourceManager.GetString("label3.Text");
		lastUpdateCheckLabel.Location = new Point(519, 101);
		lastUpdateCheckLabel.Name = "labelLastUpdateCheck";
		lastUpdateCheckLabel.Size = new Size(159, 17);
		lastUpdateCheckLabel.TabIndex = 21;
		lastUpdateCheckLabel.Text = "Debug";
		lastUpdateCheckLabel.TextAlign = ContentAlignment.TopRight;
		freeSoftwareLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		freeSoftwareLabel.Location = new Point(9, 375);
		freeSoftwareLabel.Name = "label5";
		freeSoftwareLabel.Size = new Size(739, 32);
		freeSoftwareLabel.TabIndex = 22;
		freeSoftwareLabel.Text = "This software is free.";
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.ClientSize = new Size(758, 466);
		base.Controls.Add(freeSoftwareLabel);
		base.Controls.Add(lastUpdateCheckLabel);
		base.Controls.Add(secondDescriptionLabel);
		base.Controls.Add(releaseNotesLink);
		base.Controls.Add(descriptionLabel);
		base.Controls.Add(versionLabel);
		base.Controls.Add(copyrightLabel);
		base.Controls.Add(titleLabel);
		base.Controls.Add(logoPictureBox);
		base.Controls.Add(okButton);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		base.Name = "FormAbout";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Impedance Analyzer";
		base.Load += OnLoad;
		((ISupportInitialize)logoPictureBox).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
