using System.Runtime.Serialization;

namespace FLiNGTrainerGUI_WPF;

[DataContract]
public class AppSettings
{
	[DataMember]
	public bool customizable_hotkeys = true;

	[DataMember]
	public bool save_trainer_values = true;

	[DataMember]
	public bool auto_activate_options = true;

	[DataMember]
	public string user_id = string.Empty;

	[DataMember]
	public string saved_user_name = string.Empty;

	[DataMember]
	public string saved_password = string.Empty;

	[OnDeserializing]
	internal void OnDeserializingMethod(StreamingContext context)
	{
		customizable_hotkeys = true;
		save_trainer_values = true;
		auto_activate_options = true;
		user_id = string.Empty;
		saved_user_name = string.Empty;
		saved_password = string.Empty;
	}

	public static AppSettings Deserialize(string json)
	{
		AppSettings appSettings = Utils.DeserializeJson<AppSettings>(json);
		if (appSettings == null)
		{
			return new AppSettings();
		}
		return appSettings;
	}
}
