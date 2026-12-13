namespace WinLoader;

partial class SettingsForm
{
	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>
	/// Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null))
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		tblPnl = new TableLayoutPanel();
		tbJsRuntimeName = new TextBox();
		lJsName = new Label();
		tbJsRuntimePath = new TextBox();
		lJsRuntime = new Label();
		tbYtDlpPath = new TextBox();
		lYtDlp = new Label();
		tbFFmpegPath = new TextBox();
		lFFmpeg = new Label();
		lSettings = new Label();
		lSavePath = new Label();
		tbSavePath = new TextBox();
		btnSave = new Button();
		tblPnl.SuspendLayout();
		SuspendLayout();
		// 
		// tblPnl
		// 
		tblPnl.ColumnCount = 2;
		tblPnl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
		tblPnl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
		tblPnl.Controls.Add(tbJsRuntimeName, 1, 5);
		tblPnl.Controls.Add(lJsName, 0, 5);
		tblPnl.Controls.Add(tbJsRuntimePath, 1, 4);
		tblPnl.Controls.Add(lJsRuntime, 0, 4);
		tblPnl.Controls.Add(tbYtDlpPath, 1, 3);
		tblPnl.Controls.Add(lYtDlp, 0, 3);
		tblPnl.Controls.Add(tbFFmpegPath, 1, 2);
		tblPnl.Controls.Add(lFFmpeg, 0, 2);
		tblPnl.Controls.Add(lSettings, 0, 0);
		tblPnl.Controls.Add(lSavePath, 0, 1);
		tblPnl.Controls.Add(tbSavePath, 1, 1);
		tblPnl.Controls.Add(btnSave, 0, 6);
		tblPnl.Dock = DockStyle.Fill;
		tblPnl.Location = new Point(0, 0);
		tblPnl.Name = "tblPnl";
		tblPnl.RowCount = 7;
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
		tblPnl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
		tblPnl.Size = new Size(732, 353);
		tblPnl.TabIndex = 0;
		// 
		// tbJsRuntimeName
		// 
		tbJsRuntimeName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		tbJsRuntimeName.Location = new Point(200, 261);
		tbJsRuntimeName.Margin = new Padding(0, 0, 10, 0);
		tbJsRuntimeName.Name = "tbJsRuntimeName";
		tbJsRuntimeName.Size = new Size(522, 27);
		tbJsRuntimeName.TabIndex = 10;
		// 
		// lJsName
		// 
		lJsName.AutoSize = true;
		lJsName.Dock = DockStyle.Left;
		lJsName.Font = new Font("Segoe UI", 10F);
		lJsName.Location = new Point(10, 250);
		lJsName.Margin = new Padding(10, 0, 0, 0);
		lJsName.Name = "lJsName";
		lJsName.Size = new Size(125, 50);
		lJsName.TabIndex = 9;
		lJsName.Text = "Имя рантайма";
		lJsName.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// tbJsRuntimePath
		// 
		tbJsRuntimePath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		tbJsRuntimePath.Location = new Point(200, 211);
		tbJsRuntimePath.Margin = new Padding(0, 0, 10, 0);
		tbJsRuntimePath.Name = "tbJsRuntimePath";
		tbJsRuntimePath.Size = new Size(522, 27);
		tbJsRuntimePath.TabIndex = 8;
		// 
		// lJsRuntime
		// 
		lJsRuntime.AutoSize = true;
		lJsRuntime.Dock = DockStyle.Left;
		lJsRuntime.Font = new Font("Segoe UI", 10F);
		lJsRuntime.Location = new Point(10, 200);
		lJsRuntime.Margin = new Padding(10, 0, 0, 0);
		lJsRuntime.Name = "lJsRuntime";
		lJsRuntime.Size = new Size(97, 50);
		lJsRuntime.TabIndex = 7;
		lJsRuntime.Text = "JS рантайм";
		lJsRuntime.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// tbYtDlpPath
		// 
		tbYtDlpPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		tbYtDlpPath.Location = new Point(200, 161);
		tbYtDlpPath.Margin = new Padding(0, 0, 10, 0);
		tbYtDlpPath.Name = "tbYtDlpPath";
		tbYtDlpPath.Size = new Size(522, 27);
		tbYtDlpPath.TabIndex = 6;
		// 
		// lYtDlp
		// 
		lYtDlp.AutoSize = true;
		lYtDlp.Dock = DockStyle.Left;
		lYtDlp.Font = new Font("Segoe UI", 10F);
		lYtDlp.Location = new Point(10, 150);
		lYtDlp.Margin = new Padding(10, 0, 0, 0);
		lYtDlp.Name = "lYtDlp";
		lYtDlp.Size = new Size(120, 50);
		lYtDlp.TabIndex = 5;
		lYtDlp.Text = "Путь до yt-dlp";
		lYtDlp.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// tbFFmpegPath
		// 
		tbFFmpegPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		tbFFmpegPath.Location = new Point(200, 111);
		tbFFmpegPath.Margin = new Padding(0, 0, 10, 0);
		tbFFmpegPath.Name = "tbFFmpegPath";
		tbFFmpegPath.Size = new Size(522, 27);
		tbFFmpegPath.TabIndex = 4;
		// 
		// lFFmpeg
		// 
		lFFmpeg.AutoSize = true;
		lFFmpeg.Dock = DockStyle.Left;
		lFFmpeg.Font = new Font("Segoe UI", 10F);
		lFFmpeg.Location = new Point(10, 100);
		lFFmpeg.Margin = new Padding(10, 0, 0, 0);
		lFFmpeg.Name = "lFFmpeg";
		lFFmpeg.Size = new Size(135, 50);
		lFFmpeg.TabIndex = 3;
		lFFmpeg.Text = "Путь до FFmpeg";
		lFFmpeg.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// lSettings
		// 
		lSettings.AutoSize = true;
		tblPnl.SetColumnSpan(lSettings, 2);
		lSettings.Dock = DockStyle.Fill;
		lSettings.Font = new Font("Segoe UI", 14F);
		lSettings.Location = new Point(3, 0);
		lSettings.Name = "lSettings";
		lSettings.Size = new Size(726, 50);
		lSettings.TabIndex = 0;
		lSettings.Text = "Настройки";
		lSettings.TextAlign = ContentAlignment.MiddleCenter;
		// 
		// lSavePath
		// 
		lSavePath.AutoSize = true;
		lSavePath.Dock = DockStyle.Left;
		lSavePath.Font = new Font("Segoe UI", 10F);
		lSavePath.Location = new Point(10, 50);
		lSavePath.Margin = new Padding(10, 0, 0, 0);
		lSavePath.Name = "lSavePath";
		lSavePath.Size = new Size(131, 50);
		lSavePath.TabIndex = 1;
		lSavePath.Text = "Куда сохранять";
		lSavePath.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// tbSavePath
		// 
		tbSavePath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		tbSavePath.Location = new Point(200, 61);
		tbSavePath.Margin = new Padding(0, 0, 10, 0);
		tbSavePath.Name = "tbSavePath";
		tbSavePath.Size = new Size(522, 27);
		tbSavePath.TabIndex = 2;
		// 
		// btnSave
		// 
		tblPnl.SetColumnSpan(btnSave, 2);
		btnSave.Dock = DockStyle.Fill;
		btnSave.Font = new Font("Segoe UI", 12F);
		btnSave.Location = new Point(5, 305);
		btnSave.Margin = new Padding(5);
		btnSave.Name = "btnSave";
		btnSave.Size = new Size(722, 43);
		btnSave.TabIndex = 11;
		btnSave.Text = "Сохранить";
		btnSave.UseVisualStyleBackColor = true;
		btnSave.Click += btnSave_Click;
		// 
		// SettingsForm
		// 
		AutoScaleDimensions = new SizeF(8F, 20F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(732, 353);
		Controls.Add(tblPnl);
		Name = "SettingsForm";
		Text = "SettingsForm";
		tblPnl.ResumeLayout(false);
		tblPnl.PerformLayout();
		ResumeLayout(false);
	}

	#endregion

	private TableLayoutPanel tblPnl;
	private Label lSettings;
	private Label lSavePath;
	private TextBox tbSavePath;
	private Label lYtDlp;
	private TextBox tbFFmpegPath;
	private Label lFFmpeg;
	private TextBox tbYtDlpPath;
	private TextBox tbJsRuntimeName;
	private Label lJsName;
	private TextBox tbJsRuntimePath;
	private Label lJsRuntime;
	private Button btnSave;
}