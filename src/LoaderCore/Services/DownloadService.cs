using LoaderCore.Models;
using YoutubeDLSharp;
using YoutubeDLSharp.Metadata;
using YoutubeDLSharp.Options;

namespace LoaderCore.Services;

public class DownloadService
{
	private readonly SettingsService settingsServ;

	private readonly YoutubeDL ytdl;

	public DownloadService(SettingsService settingsService)
	{
		settingsServ = settingsService;

		ytdl = new YoutubeDL();
		ytdl.YoutubeDLPath = settingsServ.UserSettings.YtDlpPath;
		ytdl.FFmpegPath = settingsServ.UserSettings.FFmpegPath;
	}

	public async Task<VideoData> GetInfo(string link)
	{
		ValidateLink(link);

		var videoDataFetch = await ytdl.RunVideoDataFetch(link);

		if (!videoDataFetch.Success)
			throw new Exception("no success while get info");

		return videoDataFetch.Data;
	}

	public async Task<string> Download(
		DownloadOptions downloadOptions,
		IProgress<DownloadProgress>? progressBar = null)
	{
		var options = new OptionSet()
		{
			Output = Path.Combine(settingsServ.UserSettings.SavePath, "%(title)s.%(ext)s"),
			JsRuntimes = $"{settingsServ.UserSettings.JsRuntimeName}:{settingsServ.UserSettings.JsRuntimePath}",
		};

		ValidateOptions(downloadOptions);

		SetDownloadOptions(options, downloadOptions);

		RunResult<string>? result = await ytdl.RunVideoDownload(
			downloadOptions.Link, overrideOptions: options, progress: progressBar);

		if (result == null)
			return "result is null";

		return (result.Success ? "loaded" : $"shet happend") + '\n' + string.Join('\n', result.ErrorOutput);
	}

	private void ValidateLink(string link)
	{
		if (string.IsNullOrWhiteSpace(link))
			throw new ArgumentNullException("link is empty");
	}

	private void ValidateOptions(DownloadOptions downloadOptions)
	{
		ValidateLink(downloadOptions.Link);

		if (downloadOptions.DownloadMode == DownloadMode.None &&
			downloadOptions.SubtitlesMode == SubtitlesMode.None)
			throw new ArgumentNullException("Nothing do download");

		if (downloadOptions.DownloadMode.HasFlag(DownloadMode.Audio) &&
			string.IsNullOrWhiteSpace(downloadOptions.AudioQuality))
			throw new ArgumentNullException("audio is empty");

		if (downloadOptions.DownloadMode.HasFlag(DownloadMode.Video) &&
			string.IsNullOrWhiteSpace(downloadOptions.VideoQuality))
			throw new ArgumentNullException("video is empty");

		if (downloadOptions.SubtitlesMode != SubtitlesMode.None &&
			string.IsNullOrWhiteSpace(downloadOptions.SubtitlesLang))
			throw new ArgumentNullException("no subtitle language");
	}

	private void SetDownloadOptions(OptionSet options, DownloadOptions downloadOptions)
	{
		if (downloadOptions.SubtitlesMode != SubtitlesMode.None)
			SetSubtitlesOptions(options, downloadOptions.SubtitlesLang,
				downloadOptions.SubtitlesMode == SubtitlesMode.Embedded);

		if (downloadOptions.LoadFromSec != 0 || downloadOptions.LoadToSec != 0)
		{
			var to = downloadOptions.LoadToSec == 0 ? "inf" : downloadOptions.LoadToSec.ToString();
			options.DownloadSections = $"*{downloadOptions.LoadFromSec}-{to}";
			options.ForceKeyframesAtCuts = true;
		}

		if (downloadOptions.DownloadMode == DownloadMode.None)
		{
			options.SkipDownload = true;

			return;
		}

		switch (downloadOptions.DownloadMode)
		{
			case DownloadMode.Audio:
				options.Format = downloadOptions.AudioQuality;
				options.ExtractAudio = true;
				options.AudioFormat = AudioConversionFormat.Mp3;
				break;

			case DownloadMode.Video:
				options.Format = downloadOptions.VideoQuality;
				break;

			case DownloadMode.Audio | DownloadMode.Video:
				options.Format = $"{downloadOptions.VideoQuality}+{downloadOptions.AudioQuality}";
				break;
		}
	}

	private void SetSubtitlesOptions(OptionSet options, string subLang, bool isSubEmbedded)
	{
		options.WriteSubs = true;
		options.SubLangs = subLang;

		if (isSubEmbedded)
		{
			options.EmbedSubs = true;
			options.NoKeepVideo = true;
		}
		else
		{
			options.SubFormat = "srt";
		}
	}
}
