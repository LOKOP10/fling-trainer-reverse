namespace FLiNGTrainerGUI_WPF;

public class HotkeyEditor
{
	public static string ID = string.Empty;

	public static int Modifier = 0;

	public static int Hotkey = 0;

	public static void Reset(string id)
	{
		ID = id;
		Modifier = 0;
		Hotkey = 0;
	}

	public static string GetHotkeyString()
	{
		return GetHotkeyString(Hotkey, Modifier);
	}

	public static string GetHotkeyString(int hotkey, int modifier)
	{
		string hotkeyString = GetHotkeyString(hotkey);
		string hotkeyString2 = GetHotkeyString(modifier);
		if (hotkeyString2.Length <= 0)
		{
			return hotkeyString;
		}
		return hotkeyString2 + "+" + hotkeyString;
	}

	public static string GetHotkeyString(int vkey)
	{
		if (!VirtualKeyName.KeyNameMap.ContainsKey(vkey))
		{
			return string.Empty;
		}
		return VirtualKeyName.KeyNameMap[vkey];
	}
}
