using LoaderCore.Models;
using LoaderCore.Services;
using YoutubeDLSharp;

namespace WinLoader;

public partial class LoadForm : Form
{
	private readonly SettingsService settingsServ;
	private readonly DownloadService downloadServ;

	public LoadForm()
	{
		InitializeComponent();

		settingsServ = new SettingsService();
		downloadServ = new DownloadService(settingsServ);

		cbSubtitles.SelectedIndex = 0;
	}

	private async void btnInfo_Click(object sender, EventArgs e)
	{
		var info = await downloadServ.GetInfo(tbLink.Text);

		gridView.Rows.Clear();

		foreach (var row in info.Formats)
		{
			gridView.Rows.Add(row.FormatId);
		}
	}

	private async void btnDownload_Click(object sender, EventArgs e)
	{
		btnDownload.Enabled = false;

		var progressBar = new Progress<DownloadProgress>(p =>
		{
			lName.Text = $"WinLoader {p.Progress * 100}%";
		});

		try
		{
			DownloadOptions options = new DownloadOptions()
			{
				Link = tbLink.Text,
				AudioQuality = tbAudio.Text,
				VideoQuality = tbVideo.Text,
				DownloadMode = (cbAudio.Checked ? DownloadMode.Audio : DownloadMode.None) |
						   (cbVideo.Checked ? DownloadMode.Video : DownloadMode.None),
				SubtitlesMode = (SubtitlesMode)cbSubtitles.SelectedIndex,
				SubtitlesLang = tbSubLang.Text,
				LoadFromSec = string.IsNullOrWhiteSpace(tbFrom.Text) ? 0 : int.Parse(tbFrom.Text),
				LoadToSec = string.IsNullOrWhiteSpace(tbTo.Text) ? 0 : int.Parse(tbTo.Text),
			};

			var res = await downloadServ.Download(options, progressBar);

			MessageBox.Show(res);
		}
		finally
		{
			btnDownload.Enabled = true;
		}
	}
}
