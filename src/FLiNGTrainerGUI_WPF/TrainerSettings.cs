using System.Collections.Generic;
using System.Runtime.Serialization;

namespace FLiNGTrainerGUI_WPF;

[DataContract]
public class TrainerSettings
{
	[DataMember]
	public string id = string.Empty;

	[DataMember]
	public bool customizable_hotkeys = true;

	[DataMember]
	public bool save_trainer_values = true;

	[DataMember]
	public bool auto_activate_options = true;

	[DataMember]
	public Dictionary<string, CheatOptionSettings> options = new Dictionary<string, CheatOptionSettings>();

	[OnDeserializing]
	internal void OnDeserializingMethod(StreamingContext context)
	{
		id = string.Empty;
		customizable_hotkeys = true;
		save_trainer_values = true;
		auto_activate_options = true;
		options = new Dictionary<string, CheatOptionSettings>();
	}

	public static TrainerSettings Deserialize(string json)
	{
		TrainerSettings trainerSettings = Utils.DeserializeJson<TrainerSettings>(json);
		if (trainerSettings == null)
		{
			return new TrainerSettings();
		}
		return trainerSettings;
	}

	public void Save()
	{
		Utils.SaveJsonCompressed(GlobalVars.profiles_path + "\\" + id, this);
	}
}
