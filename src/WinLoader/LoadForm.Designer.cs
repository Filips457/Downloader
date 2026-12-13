namespace WinLoader;

partial class LoadForm
{
	/// <summary>
	///  Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>
	///  Clean up any resources being used.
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
	///  Required method for Designer support - do not modify
	///  the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		tableLayoutPanel = new TableLayoutPanel();
		lName = new Label();
		tblPnlInfo = new TableLayoutPanel();
		tbLink = new TextBox();
		btnInfo = new Button();
		btnDownload = new Button();
		tblPnlDownload = new TableLayoutPanel();
		gridView = new DataGridView();
		cId = new DataGridViewTextBoxColumn();
		cResolution = new DataGridViewTextBoxColumn();
		cExtension = new DataGridViewTextBoxColumn();
		cFrameRate = new DataGridViewTextBoxColumn();
		cFileSize = new DataGridViewTextBoxColumn();
		cLanguage = new DataGridViewTextBoxColumn();
		panelDownload = new Panel();
		btnSettings = new Button();
		tbTo = new TextBox();
		tbFrom = new TextBox();
		lTo = new Label();
		lFrom = new Label();
		cbSubtitles = new ComboBox();
		tbSubLang = new TextBox();
		lSubtitles = new Label();
		cbAudio = new CheckBox();
		lVideo = new Label();
		tbAudio = new TextBox();
		lAudio = new Label();
		tbVideo = new TextBox();
		cbVideo = new CheckBox();
		tableLayoutPanel.SuspendLayout();
		tblPnlInfo.SuspendLayout();
		tblPnlDownload.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
		panelDownload.SuspendLayout();
		SuspendLayout();
		// 
		// tableLayoutPanel
		// 
		tableLayoutPanel.BackColor = Color.Transparent;
		tableLayoutPanel.ColumnCount = 1;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
		tableLayoutPanel.Controls.Add(lName, 0, 0);
		tableLayoutPanel.Controls.Add(tblPnlInfo, 0, 1);
		tableLayoutPanel.Controls.Add(btnDownload, 0, 3);
		tableLayoutPanel.Controls.Add(tblPnlDownload, 0, 2);
		tableLayoutPanel.Dock = DockStyle.Fill;
		tableLayoutPanel.Location = new Point(0, 0);
		tableLayoutPanel.Name = "tableLayoutPanel";
		tableLayoutPanel.RowCount = 4;
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
		tableLayoutPanel.Size = new Size(782, 553);
		tableLayoutPanel.TabIndex = 0;
		// 
		// lName
		// 
		lName.Anchor = AnchorStyles.None;
		lName.AutoSize = true;
		lName.BackColor = Color.Transparent;
		lName.Font = new Font("Segoe UI", 16F);
		lName.Location = new Point(318, 6);
		lName.Margin = new Padding(0);
		lName.Name = "lName";
		lName.Size = new Size(146, 37);
		lName.TabIndex = 0;
		lName.Text = "WinLoader";
		lName.TextAlign = ContentAlignment.MiddleCenter;
		// 
		// tblPnlInfo
		// 
		tblPnlInfo.ColumnCount = 2;
		tblPnlInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
		tblPnlInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
		tblPnlInfo.Controls.Add(tbLink, 0, 0);
		tblPnlInfo.Controls.Add(btnInfo, 1, 0);
		tblPnlInfo.Dock = DockStyle.Fill;
		tblPnlInfo.Location = new Point(0, 50);
		tblPnlInfo.Margin = new Padding(0);
		tblPnlInfo.Name = "tblPnlInfo";
		tblPnlInfo.RowCount = 1;
		tblPnlInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
		tblPnlInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
		tblPnlInfo.Size = new Size(782, 50);
		tblPnlInfo.TabIndex = 5;
		// 
		// tbLink
		// 
		tbLink.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		tbLink.Font = new Font("Segoe UI", 10F);
		tbLink.Location = new Point(10, 10);
		tbLink.Margin = new Padding(10, 0, 0, 0);
		tbLink.Name = "tbLink";
		tbLink.Size = new Size(576, 30);
		tbLink.TabIndex = 4;
		// 
		// btnInfo
		// 
		btnInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		btnInfo.Location = new Point(591, 5);
		btnInfo.Margin = new Padding(5);
		btnInfo.Name = "btnInfo";
		btnInfo.Size = new Size(186, 40);
		btnInfo.TabIndex = 5;
		btnInfo.Text = "Инфо";
		btnInfo.UseVisualStyleBackColor = true;
		btnInfo.Click += btnInfo_Click;
		// 
		// btnDownload
		// 
		btnDownload.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		btnDownload.Font = new Font("Segoe UI", 12F);
		btnDownload.Location = new Point(5, 508);
		btnDownload.Margin = new Padding(5);
		btnDownload.Name = "btnDownload";
		btnDownload.Size = new Size(772, 40);
		btnDownload.TabIndex = 6;
		btnDownload.Text = "Скачать";
		btnDownload.UseVisualStyleBackColor = true;
		btnDownload.Click += btnDownload_Click;
		// 
		// tblPnlDownload
		// 
		tblPnlDownload.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tblPnlDownload.ColumnCount = 2;
		tblPnlDownload.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
		tblPnlDownload.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
		tblPnlDownload.Controls.Add(gridView, 0, 0);
		tblPnlDownload.Controls.Add(panelDownload, 1, 0);
		tblPnlDownload.Location = new Point(3, 103);
		tblPnlDownload.Name = "tblPnlDownload";
		tblPnlDownload.RowCount = 1;
		tblPnlDownload.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
		tblPnlDownload.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
		tblPnlDownload.Size = new Size(776, 397);
		tblPnlDownload.TabIndex = 8;
		// 
		// gridView
		// 
		gridView.AllowUserToAddRows = false;
		gridView.AllowUserToDeleteRows = false;
		gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		gridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		gridView.Columns.AddRange(new DataGridViewColumn[] { cId, cResolution, cExtension, cFrameRate, cFileSize, cLanguage });
		gridView.Location = new Point(5, 0);
		gridView.Margin = new Padding(5, 0, 0, 0);
		gridView.Name = "gridView";
		gridView.ReadOnly = true;
		gridView.RowHeadersVisible = false;
		gridView.RowHeadersWidth = 51;
		gridView.Size = new Size(383, 397);
		gridView.TabIndex = 0;
		// 
		// cId
		// 
		cId.HeaderText = "Id";
		cId.MinimumWidth = 6;
		cId.Name = "cId";
		cId.ReadOnly = true;
		cId.Width = 125;
		// 
		// cResolution
		// 
		cResolution.HeaderText = "Качество";
		cResolution.MinimumWidth = 6;
		cResolution.Name = "cResolution";
		cResolution.ReadOnly = true;
		cResolution.Width = 125;
		// 
		// cExtension
		// 
		cExtension.HeaderText = "Расширение";
		cExtension.MinimumWidth = 6;
		cExtension.Name = "cExtension";
		cExtension.ReadOnly = true;
		cExtension.Width = 125;
		// 
		// cFrameRate
		// 
		cFrameRate.HeaderText = "FPS";
		cFrameRate.MinimumWidth = 6;
		cFrameRate.Name = "cFrameRate";
		cFrameRate.ReadOnly = true;
		cFrameRate.Width = 125;
		// 
		// cFileSize
		// 
		cFileSize.HeaderText = "Размер";
		cFileSize.MinimumWidth = 6;
		cFileSize.Name = "cFileSize";
		cFileSize.ReadOnly = true;
		cFileSize.Width = 125;
		// 
		// cLanguage
		// 
		cLanguage.HeaderText = "Язык";
		cLanguage.MinimumWidth = 6;
		cLanguage.Name = "cLanguage";
		cLanguage.ReadOnly = true;
		cLanguage.Width = 125;
		// 
		// panelDownload
		// 
		panelDownload.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		panelDownload.Controls.Add(btnSettings);
		panelDownload.Controls.Add(tbTo);
		panelDownload.Controls.Add(tbFrom);
		panelDownload.Controls.Add(lTo);
		panelDownload.Controls.Add(lFrom);
		panelDownload.Controls.Add(cbSubtitles);
		panelDownload.Controls.Add(tbSubLang);
		panelDownload.Controls.Add(lSubtitles);
		panelDownload.Controls.Add(cbAudio);
		panelDownload.Controls.Add(lVideo);
		panelDownload.Controls.Add(tbAudio);
		panelDownload.Controls.Add(lAudio);
		panelDownload.Controls.Add(tbVideo);
		panelDownload.Controls.Add(cbVideo);
		panelDownload.Location = new Point(391, 3);
		panelDownload.Name = "panelDownload";
		panelDownload.Size = new Size(382, 391);
		panelDownload.TabIndex = 1;
		// 
		// btnSettings
		// 
		btnSettings.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		btnSettings.Location = new Point(10, 235);
		btnSettings.Name = "btnSettings";
		btnSettings.Size = new Size(165, 40);
		btnSettings.TabIndex = 13;
		btnSettings.Text = "Настройки";
		btnSettings.UseVisualStyleBackColor = true;
		btnSettings.Click += btnSettings_Click;
		// 
		// tbTo
		// 
		tbTo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tbTo.Font = new Font("Segoe UI", 10F);
		tbTo.Location = new Point(50, 190);
		tbTo.Name = "tbTo";
		tbTo.Size = new Size(125, 30);
		tbTo.TabIndex = 12;
		// 
		// tbFrom
		// 
		tbFrom.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tbFrom.Font = new Font("Segoe UI", 10F);
		tbFrom.Location = new Point(50, 145);
		tbFrom.Name = "tbFrom";
		tbFrom.Size = new Size(125, 30);
		tbFrom.TabIndex = 11;
		// 
		// lTo
		// 
		lTo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		lTo.AutoSize = true;
		lTo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		lTo.Location = new Point(10, 190);
		lTo.Margin = new Padding(0);
		lTo.Name = "lTo";
		lTo.Size = new Size(38, 28);
		lTo.TabIndex = 10;
		lTo.Text = "По";
		// 
		// lFrom
		// 
		lFrom.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		lFrom.AutoSize = true;
		lFrom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		lFrom.Location = new Point(10, 145);
		lFrom.Margin = new Padding(0);
		lFrom.Name = "lFrom";
		lFrom.Size = new Size(24, 28);
		lFrom.TabIndex = 9;
		lFrom.Text = "С";
		// 
		// cbSubtitles
		// 
		cbSubtitles.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		cbSubtitles.FormattingEnabled = true;
		cbSubtitles.Items.AddRange(new object[] { "Нет", "Файлом", "Зашит" });
		cbSubtitles.Location = new Point(260, 100);
		cbSubtitles.Name = "cbSubtitles";
		cbSubtitles.Size = new Size(115, 28);
		cbSubtitles.TabIndex = 8;
		// 
		// tbSubLang
		// 
		tbSubLang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tbSubLang.Font = new Font("Segoe UI", 10F);
		tbSubLang.Location = new Point(120, 100);
		tbSubLang.Name = "tbSubLang";
		tbSubLang.Size = new Size(125, 30);
		tbSubLang.TabIndex = 7;
		tbSubLang.Text = "all";
		// 
		// lSubtitles
		// 
		lSubtitles.AutoSize = true;
		lSubtitles.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		lSubtitles.Location = new Point(10, 100);
		lSubtitles.Margin = new Padding(0);
		lSubtitles.Name = "lSubtitles";
		lSubtitles.Size = new Size(100, 28);
		lSubtitles.TabIndex = 6;
		lSubtitles.Text = "Субтитры";
		// 
		// cbAudio
		// 
		cbAudio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		cbAudio.AutoSize = true;
		cbAudio.Checked = true;
		cbAudio.CheckState = CheckState.Checked;
		cbAudio.Location = new Point(262, 61);
		cbAudio.Name = "cbAudio";
		cbAudio.Size = new Size(18, 17);
		cbAudio.TabIndex = 5;
		cbAudio.UseVisualStyleBackColor = true;
		// 
		// lVideo
		// 
		lVideo.AutoSize = true;
		lVideo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		lVideo.Location = new Point(10, 10);
		lVideo.Margin = new Padding(0);
		lVideo.Name = "lVideo";
		lVideo.Size = new Size(68, 28);
		lVideo.TabIndex = 0;
		lVideo.Text = "Видео";
		// 
		// tbAudio
		// 
		tbAudio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tbAudio.Font = new Font("Segoe UI", 10F);
		tbAudio.Location = new Point(80, 55);
		tbAudio.Name = "tbAudio";
		tbAudio.Size = new Size(150, 30);
		tbAudio.TabIndex = 4;
		// 
		// lAudio
		// 
		lAudio.AutoSize = true;
		lAudio.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		lAudio.Location = new Point(10, 55);
		lAudio.Margin = new Padding(0);
		lAudio.Name = "lAudio";
		lAudio.Size = new Size(70, 28);
		lAudio.TabIndex = 3;
		lAudio.Text = "Аудио";
		// 
		// tbVideo
		// 
		tbVideo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tbVideo.Font = new Font("Segoe UI", 10F);
		tbVideo.Location = new Point(80, 10);
		tbVideo.Name = "tbVideo";
		tbVideo.Size = new Size(150, 30);
		tbVideo.TabIndex = 1;
		// 
		// cbVideo
		// 
		cbVideo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		cbVideo.AutoSize = true;
		cbVideo.Checked = true;
		cbVideo.CheckState = CheckState.Checked;
		cbVideo.Location = new Point(260, 15);
		cbVideo.Name = "cbVideo";
		cbVideo.Size = new Size(18, 17);
		cbVideo.TabIndex = 2;
		cbVideo.UseVisualStyleBackColor = true;
		// 
		// LoadForm
		// 
		AutoScaleMode = AutoScaleMode.None;
		ClientSize = new Size(782, 553);
		Controls.Add(tableLayoutPanel);
		Name = "LoadForm";
		Text = "LoaderForm";
		tableLayoutPanel.ResumeLayout(false);
		tableLayoutPanel.PerformLayout();
		tblPnlInfo.ResumeLayout(false);
		tblPnlInfo.PerformLayout();
		tblPnlDownload.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)gridView).EndInit();
		panelDownload.ResumeLayout(false);
		panelDownload.PerformLayout();
		ResumeLayout(false);
	}

	#endregion

	private TableLayoutPanel tableLayoutPanel;
	private Label lName;
	private TextBox tbLink;
	private TableLayoutPanel tblPnlInfo;
	private Button btnInfo;
	private Button btnDownload;
	private CheckBox cbAudio;
	private TextBox tbAudio;
	private Label lAudio;
	private CheckBox cbVideo;
	private TextBox tbVideo;
	private Label lVideo;
	private TableLayoutPanel tblPnlDownload;
	private DataGridView gridView;
	private Panel panelDownload;
	private Label lSubtitles;
	private TextBox tbSubLang;
	private ComboBox cbSubtitles;
	private Label lTo;
	private Label lFrom;
	private TextBox tbTo;
	private TextBox tbFrom;
	private Button btnSettings;
	private DataGridViewTextBoxColumn cId;
	private DataGridViewTextBoxColumn cResolution;
	private DataGridViewTextBoxColumn cExtension;
	private DataGridViewTextBoxColumn cFrameRate;
	private DataGridViewTextBoxColumn cFileSize;
	private DataGridViewTextBoxColumn cLanguage;
}
