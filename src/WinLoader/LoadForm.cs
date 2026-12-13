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
		InitializeToolTip();

		settingsServ = new SettingsService();
		downloadServ = new DownloadService(settingsServ);

		cbSubtitles.SelectedIndex = 0;

		InitializeToolTip();
	}

	private void InitializeToolTip()
	{
		var toolTip = new ToolTip();

		toolTip.SetToolTip(tbLink, "Введите ссылку для скачивания");
		toolTip.SetToolTip(btnInfo, "Получить информацию о видео в таблице");
		toolTip.SetToolTip(tbVideo, "Введите качество видео");
		toolTip.SetToolTip(tbAudio, "Введите качество аудио");
		toolTip.SetToolTip(cbVideo, "Скачивать ли видео");
		toolTip.SetToolTip(cbAudio, "Скачивать ли аудио");
		toolTip.SetToolTip(tbSubLang, "Введите язык субтитров\n\"all\" для всех языков");
		toolTip.SetToolTip(cbSubtitles, string.Join('\n', "Нет - не скачивает сутбитры",
			"Файлом - скачивает субтитры отдельным файлом",
			"Зашит - скачивает субтитры в скачиваемый файл"));
		toolTip.SetToolTip(tbFrom, "С какой секунды скачивать");
		toolTip.SetToolTip(tbTo, "До какой секунды скачивать");
		toolTip.SetToolTip(btnSettings, "Открывает окно настроек переменных");
		toolTip.SetToolTip(lName, "я так назвал и оно возможно работает");
	}

	private async void btnInfo_Click(object sender, EventArgs e)
	{
		btnInfo.Enabled = false;

		try
		{
			var info = await downloadServ.GetInfo(tbLink.Text);

			gridView.Rows.Clear();

			foreach (var row in info.Formats)
			{
				gridView.Rows.Add(row.FormatId, row.Resolution, row.Extension,
					row.FrameRate ?? 0, row.FileSize ?? 0, row.Language);
			}

			var duration = info.Duration != null ? TimeSpan.FromSeconds((int)info.Duration).ToString(@"hh\:mm\:ss") : string.Empty;

			MessageBox.Show(string.Join('\n',
				$"Название: {info.Title}",
				$"Длительность: {duration}"));
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		finally
		{
			btnInfo.Enabled = true;
		}
	}

	private async void btnDownload_Click(object sender, EventArgs e)
	{
		btnDownload.Enabled = false;

		var progressBar = new Progress<DownloadProgress>(p =>
		{
			btnDownload.Text = $"Скачать {p.Progress * 100:F2}%";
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

			MessageBox.Show(res, "Скачано", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		finally
		{
			btnDownload.Enabled = true;
			btnDownload.Text = "Скачать";
		}
	}

	private void btnSettings_Click(object sender, EventArgs e)
	{
		new SettingsForm(this, settingsServ).Show();
	}
}
