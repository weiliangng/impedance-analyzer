using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public class ErrorDialogForm : Form
{
	private IContainer components;

	private PictureBox iconPictureBox;

	private Panel buttonPanel;

	private Button okButton;

	private LinkLabel helpLink;

	private Label messageLabel;

	private LinkLabel reportBugLink;

	public string Message
	{
		set
		{
			((Control)messageLabel).Text = value;
		}
	}

	public ErrorDialogForm()
	{
		InitializeComponent();
	}

	private void OnLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(AppInfo.GetYouTubeUrl());
	}

	private void OnSecondLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(AppInfo.GetYouTubeUrl());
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(Type.GetTypeFromHandle(typeof(ErrorDialogForm).TypeHandle));
		iconPictureBox = new PictureBox();
		buttonPanel = new Panel();
		reportBugLink = new LinkLabel();
		helpLink = new LinkLabel();
		okButton = new Button();
		messageLabel = new Label();
		((ISupportInitialize)iconPictureBox).BeginInit();
		((Control)buttonPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		iconPictureBox.Location = new Point(17, 25);
		iconPictureBox.Name = "pictureBox1";
		iconPictureBox.Size = new Size(65, 63);
		iconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
		iconPictureBox.TabIndex = 0;
		iconPictureBox.TabStop = false;
		buttonPanel.BackColor = Color.WhiteSmoke;
		buttonPanel.Controls.Add(reportBugLink);
		buttonPanel.Controls.Add(helpLink);
		buttonPanel.Controls.Add(okButton);
		buttonPanel.Dock = DockStyle.Bottom;
		buttonPanel.Location = new Point(0, 183);
		buttonPanel.Name = "panel1";
		buttonPanel.Size = new Size(549, 60);
		buttonPanel.TabIndex = 1;
		reportBugLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		reportBugLink.AutoSize = true;
		reportBugLink.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		reportBugLink.LinkColor = Color.FromArgb(13, 119, 182);
		reportBugLink.Location = new Point(152, 17);
		reportBugLink.Name = "linkLabelReportBug";
		reportBugLink.Size = new Size(109, 25);
		reportBugLink.TabIndex = 21;
		reportBugLink.TabStop = true;
		reportBugLink.Text = "Report Bug";
		reportBugLink.LinkClicked += OnSecondLinkClicked;
		helpLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		helpLink.AutoSize = true;
		helpLink.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		helpLink.LinkColor = Color.FromArgb(13, 119, 182);
		helpLink.Location = new Point(12, 17);
		helpLink.Name = "linkLabelHelp";
		helpLink.Size = new Size(100, 25);
		helpLink.TabIndex = 20;
		helpLink.TabStop = true;
		helpLink.Text = "View Help";
		helpLink.LinkClicked += OnLinkClicked;
		okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		okButton.BackColor = Color.FromArgb(13, 119, 182);
		okButton.DialogResult = DialogResult.OK;
		okButton.FlatStyle = FlatStyle.Flat;
		okButton.ForeColor = Color.White;
		okButton.Location = new Point(438, 14);
		okButton.Name = "buttonOk";
		okButton.Size = new Size(99, 34);
		okButton.TabIndex = 0;
		okButton.Text = "OK";
		okButton.UseVisualStyleBackColor = false;
		messageLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		messageLabel.Font = new Font("Microsoft Sans Serif", 10.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		messageLabel.Location = new Point(109, 25);
		messageLabel.Name = "labelText";
		messageLabel.Size = new Size(428, 146);
		messageLabel.TabIndex = 2;
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = Color.White;
		base.ClientSize = new Size(549, 243);
		base.Controls.Add(messageLabel);
		base.Controls.Add(buttonPanel);
		base.Controls.Add(iconPictureBox);
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		base.Name = "FormErrorDialog";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "Impedance Analyzer";
		((ISupportInitialize)iconPictureBox).EndInit();
		buttonPanel.ResumeLayout(performLayout: false);
		buttonPanel.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
