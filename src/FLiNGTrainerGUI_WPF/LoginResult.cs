using System.Runtime.Serialization;

namespace FLiNGTrainerGUI_WPF;

[DataContract]
public class LoginResult
{
	[DataMember]
	public string status = string.Empty;

	[DataMember]
	public string user_id = string.Empty;

	[OnDeserializing]
	internal void OnDeserializingMethod(StreamingContext context)
	{
		status = string.Empty;
		user_id = string.Empty;
	}

	public static LoginResult Deserialize(string json)
	{
		LoginResult loginResult = Utils.DeserializeJson<LoginResult>(json);
		if (loginResult == null)
		{
			return new LoginResult();
		}
		return loginResult;
	}
}
