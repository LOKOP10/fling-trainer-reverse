using System.Runtime.Serialization;

namespace FLiNGTrainerGUI_WPF;

[DataContract]
public class CheatOptionSettings
{
	[DataMember]
	public int hotkey_modifier;

	[DataMember]
	public int hotkey_value;

	[DataMember]
	public string input_value = string.Empty;

	[DataMember]
	public bool auto_activate;

	[OnDeserializing]
	internal void OnDeserializingMethod(StreamingContext context)
	{
		hotkey_modifier = 0;
		hotkey_value = 0;
		input_value = string.Empty;
		auto_activate = false;
	}

	public static CheatOptionSettings Deserialize(string json)
	{
		CheatOptionSettings cheatOptionSettings = Utils.DeserializeJson<CheatOptionSettings>(json);
		if (cheatOptionSettings == null)
		{
			return new CheatOptionSettings();
		}
		return cheatOptionSettings;
	}
}
