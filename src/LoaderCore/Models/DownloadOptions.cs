namespace LoaderCore.Models;

public class DownloadOptions
{
	public string Link { get; set; } = string.Empty;

	public string AudioQuality { get; set; } = string.Empty;

	public string VideoQuality { get; set; } = string.Empty;

	public DownloadMode DownloadMode { get; set; }

	public SubtitlesMode SubtitlesMode { get; set; }

	public string SubtitlesLang { get; set; } = string.Empty;

	public int LoadFromSec { get; set; }

	public int LoadToSec { get; set; }
}
