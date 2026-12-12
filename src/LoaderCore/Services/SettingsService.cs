using System.Text.Json;
using LoaderCore.Models;

namespace LoaderCore.Services;

public class SettingsService
{
	private const string directory = "/data";
	private const string fileName = "settings.json";

	private readonly string filePath = Path.Combine(directory, fileName);

	public UserSettings UserSettings { get; private set; }

	public SettingsService()
	{
		UserSettings = new UserSettings();
		LoadSettings();
	}

	public void LoadSettings()
	{
		if (!Directory.Exists(directory))
			Directory.CreateDirectory(directory);

		if (!File.Exists(filePath))
		{
			//create the settings file
			SaveData();
		}

		UserSettings = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(filePath)) ?? UserSettings;
	}

	public void SaveData()
	{
		string jsonText = JsonSerializer.Serialize(UserSettings);
		File.WriteAllText(filePath, jsonText);
	}
}
