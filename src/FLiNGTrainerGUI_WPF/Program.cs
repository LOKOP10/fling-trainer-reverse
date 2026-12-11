using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Navigation;

namespace FLiNGTrainerGUI_WPF;

internal class Program
{
	[STAThread]
	[DebuggerNonUserCode]
	public static void Main()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		typeof(Application).GetField("_resourceAssembly", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, executingAssembly);
		typeof(BaseUriHelper).GetProperty("ResourceAssembly", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, executingAssembly, null);
		App.Main();
	}
}
