namespace LoaderCore.Models;

[Flags]
public enum DownloadMode
{
	None = 0,
	Audio = 1 << 0,
	Video = 1 << 1,
}
