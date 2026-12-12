using LoaderCore.Models;
using LoaderCore.Services;

SettingsService settingsServ = new SettingsService();

DownloadService downloadServ = new DownloadService(settingsServ);

Console.Write("Введите ссылку: ");
string link = Console.ReadLine() ?? string.Empty;

var res = await downloadServ.GetInfo(link);

Console.WriteLine(res.Title);
Console.WriteLine(res.Duration);

foreach (var format in res.Formats)
{
	Console.WriteLine(string.Join('\t', format.FormatId, format.Resolution, format.Extension, format.VideoCodec, format.AudioCodec, format.FrameRate,
		format.FileSize, format.Protocol, format.FormatNote, format.Language, format.AudioBitrate, format.VideoBitrate));
}

DownloadOptions options = new DownloadOptions();
options.Link = link;

Console.Write("Введите качество аудио: ");
options.AudioQuality = Console.ReadLine() ?? string.Empty;

Console.Write("Введите качество видео: ");
options.VideoQuality = Console.ReadLine() ?? string.Empty;

Console.WriteLine("Как скачивать (аудио/видео/да)?");
options.DownloadMode = (DownloadMode)int.Parse(Console.ReadLine() ?? string.Empty);

Console.Write("Введите язык субтитров: ");
options.SubtitlesLang = Console.ReadLine() ?? string.Empty;

Console.Write("Введите, режим для субтитров: ");
options.SubtitlesMode = (SubtitlesMode)int.Parse(Console.ReadLine() ?? string.Empty);

await downloadServ.Download(options);
