using LoaderCore.Services;

namespace WinLoader;

public partial class SettingsForm : Form
{
	private readonly SettingsService settingsServ;

	public SettingsForm(Form owner, SettingsService settingsService)
	{
		InitializeComponent();

		Owner = owner;
		settingsServ = settingsService;

		InitializeTextBoxes();
		InitializeToolTip();
	}

	private void InitializeTextBoxes()
	{
		tbSavePath.Text = settingsServ.UserSettings.SavePath;
		tbFFmpegPath.Text = settingsServ.UserSettings.FFmpegPath;
		tbYtDlpPath.Text = settingsServ.UserSettings.YtDlpPath;
		tbJsRuntimePath.Text = settingsServ.UserSettings.JsRuntimePath;
		tbJsRuntimeName.Text = settingsServ.UserSettings.JsRuntimeName;
	}

	private void InitializeToolTip()
	{
		var toolTip = new ToolTip();

		toolTip.SetToolTip(tbSavePath, "В какую папку сохранять\nНапример D:\\Saved");
		toolTip.SetToolTip(tbFFmpegPath, "Путь до исполняемого файла ffmpeg Например D:\\ffmpeg\\bin\\ffmpeg.exe");
		toolTip.SetToolTip(tbYtDlpPath, "Путь до исполняемого файла yt-dlp\nНапример D:\\Tools\\yt-dlp.exe");
		toolTip.SetToolTip(tbJsRuntimePath, "Путь до рантайма JS\\nНапример D:\\Tools\\js_runtime.exe");
		toolTip.SetToolTip(tbJsRuntimeName, "Допустимые имена:\nquickjs\nnode\ndeno\nbun");
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		settingsServ.UserSettings.SavePath = tbSavePath.Text;
		settingsServ.UserSettings.FFmpegPath = tbFFmpegPath.Text;
		settingsServ.UserSettings.YtDlpPath = tbYtDlpPath.Text;
		settingsServ.UserSettings.JsRuntimePath = tbJsRuntimePath.Text;
		settingsServ.UserSettings.JsRuntimeName = tbJsRuntimeName.Text;

		settingsServ.SaveData();
	}
}
