using System.Runtime.InteropServices;
using System.Text;

namespace FLiNGTrainerGUI_WPF;

internal class Interop
{
	internal const int LOCALE_SYSTEM_DEFAULT = 2048;

	internal const int LCMAP_SIMPLIFIED_CHINESE = 33554432;

	internal const int LCMAP_TRADITIONAL_CHINESE = 67108864;

	[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int LCMapString(int Locale, int dwMapFlags, string lpSrcStr, int cchSrc, [Out] string lpDestStr, int cchDest);

	[DllImport("kernel32", CharSet = CharSet.Auto)]
	public static extern int WritePrivateProfileString(string section, string key, string val, string filePath);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);

	public static string ReadInIString(string lpAppName, string lpKeyName, string lpFileName, string lpDefault = "")
	{
		StringBuilder stringBuilder = new StringBuilder(32767);
		GetPrivateProfileString(lpAppName, lpKeyName, lpDefault, stringBuilder, 32767u, lpFileName);
		return stringBuilder.ToString();
	}

	public static string ToSimplified(string source)
	{
		string text = new string(' ', source.Length);
		LCMapString(2048, 33554432, source, source.Length, text, source.Length);
		return text;
	}

	public static string ToTraditional(string source)
	{
		string text = new string(' ', source.Length);
		LCMapString(2048, 67108864, source, source.Length, text, source.Length);
		return text;
	}

	[DllImport("User32.dll")]
	public static extern short GetAsyncKeyState(int vkey);
}
