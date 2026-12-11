using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FLiNGTrainerGUI_WPF.Controls;

namespace FLiNGTrainerGUI_WPF;

public partial class MainWindow : Window, IComponentConnector, IStyleConnector
{
	public enum PipeCommand
	{
		SetLanguage,
		SetGuiTexts,
		SetGameState,
		SetGameCover,
		SetOptionList,
		SetFunctionPointers,
		SetCheatOptionState,
		SetTrainerUpdate,
		GetInputValue,
		SetTrainerWindowSizeLimit,
		CustomCommand
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void TrainerCommandDelegate([MarshalAs(UnmanagedType.LPStr)] string id, [MarshalAs(UnmanagedType.LPStr)] string args);

	private class TooltipInfo
	{
		public bool IsImportant;

		public bool ShowUpdate;
	}

	private DispatcherTimer m_timer_waiting_for_game = new DispatcherTimer();

	private DispatcherTimer m_timer_window_startup = new DispatcherTimer();

	private DispatcherTimer m_timer_edit_hotkeys = new DispatcherTimer();

	private NamedPipeServerStream m_named_pipe;

	protected object m_lock_communication = 0;

	public static AppSettings app_settings = new AppSettings();

	public static TrainerSettings trainer_settings = new TrainerSettings();

	public static MainWindow Instance = null;

	private int ProcessID;

	private string TrainerID = string.Empty;

	private string TrainerBuildDate = string.Empty;

	private string TargetProcessName = string.Empty;

	private string SettingFilePath = string.Empty;

	private string WemodTrainerUrl = string.Empty;

	private string UrlAdCH = string.Empty;

	private string UrlAdsBy3DM = string.Empty;

	private bool IsGameRunning;

	private bool IsUpdateAvailable;

	private bool HaveSettings;

	private bool SkipSizeChangedEvent = true;

	private bool SettingsApplied;

	private bool SkipAutoActivateOnSetGameState;

	private bool HideV2Panel;

	private int HitTestVersion = 2;

	private Dictionary<UILanguage, string> UpdateUrl = new Dictionary<UILanguage, string>();

	private Dictionary<string, string> LocalSettings = new Dictionary<string, string>();

	private TrainerCommandDelegate ExecuteTrainerCommand;

	protected bool IsPipeInitialized => m_named_pipe != null;

	private void InitializeTimers()
	{
		m_timer_window_startup.Interval = TimeSpan.FromMilliseconds(10.0);
		m_timer_window_startup.IsEnabled = true;
		m_timer_window_startup.Tick += m_timer_window_startup_Tick;
		m_timer_waiting_for_game.Interval = TimeSpan.FromMilliseconds(250.0);
		m_timer_waiting_for_game.IsEnabled = true;
		m_timer_waiting_for_game.Tick += m_timer_waiting_for_game_Tick;
		m_timer_edit_hotkeys.Interval = TimeSpan.FromMilliseconds(25.0);
		m_timer_edit_hotkeys.IsEnabled = false;
		m_timer_edit_hotkeys.Tick += m_timer_edit_hotkeys_Tick;
	}

	private void UpdateUI()
	{
		CheckSettings();
		if (HaveSettings && !HideV2Panel)
		{
			m_bottom_panel_chinese.Visibility = Visibility.Collapsed;
			m_bottom_panel_english.Visibility = Visibility.Collapsed;
			m_bottom_panel_v2.Visibility = Visibility.Visible;
		}
		else
		{
			m_bottom_panel_v2.Visibility = Visibility.Collapsed;
			m_bottom_panel_chinese.Visibility = (m_radiobutton_eng.IsChecked.Value ? Visibility.Collapsed : Visibility.Visible);
			m_bottom_panel_english.Visibility = ((!m_radiobutton_eng.IsChecked.Value) ? Visibility.Collapsed : Visibility.Visible);
			Image image = m_ads_by_3dm.Template.FindName("m_image_ads_by_3dm", m_ads_by_3dm) as Image;
			if (m_radiobutton_eng.IsChecked == false && image != null && image.Source == null)
			{
				new Thread(() =>
				{
					ShowAdsBy3DM();
				}).Start();
			}
		}
		ChangeLanguage((!m_radiobutton_chs.IsChecked.Value) ? (m_radiobutton_cht.IsChecked.Value ? UILanguage.CHT : UILanguage.ENG) : UILanguage.CHS);
		if (SettingFilePath.Length > 0)
		{
			string val;
			if (UIText.SelectedLanguage != UILanguage.CHS)
			{
				val = ((UIText.SelectedLanguage == UILanguage.CHT) ? "Chinese Traditional" : "English");
			}
			else
			{
				val = "Chinese Simplified";
			}
			Interop.WritePrivateProfileString("Trainer", "Language", val, SettingFilePath);
			SendTrainerCommand("{CMD}_SetLanguage", "");
		}
	}

	private void LanguageButton_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: var isChecked } radioButton && isChecked == true)
		{
			radioButton.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 128, 0));
			m_forum_support_panel.Visibility = (m_radiobutton_eng.IsChecked.Value ? Visibility.Collapsed : Visibility.Visible);
			UpdateUI();
		}
	}

	private void LanguageButton_UnChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: var isChecked } radioButton && isChecked == false)
		{
			radioButton.Foreground = new SolidColorBrush(Color.FromRgb(244, 244, 244));
		}
	}

	private void m_minize_box_Click(object sender, RoutedEventArgs e)
	{
		WindowState = WindowState.Minimized;
	}

	private void m_close_box_Click(object sender, RoutedEventArgs e)
	{
		if (m_named_pipe != null)
		{
			ForceDisconnect();
		}
		Close();
	}

	private void m_label_check_for_update_MouseLeftButtonClicked(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (!UpdateUrl.ContainsKey(UIText.SelectedLanguage))
			{
				return;
			}
			string text = UpdateUrl[UIText.SelectedLanguage].Trim().Trim('/');
			if (!text.Contains("http"))
			{
				return;
			}
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = UpdateUrl[UILanguage.ENG];
			int num = text4.LastIndexOf("/");
			if (num != -1)
			{
				text3 = text4.Substring(num + 1).Trim();
			}
			if (text3.Length == 0)
			{
				return;
			}
			if (text.Contains("game.com/thread-"))
			{
				Match match = new Regex("thread\\-(\\d+)\\-1\\-1.html").Match(text);
				if (match.Success)
				{
					text2 = match.Groups[1].Value;
				}
			}
			text = "https://flingtrainer.com/wp-json/trainer-api/update-page?name=" + text3 + "&lang=" + ((UIText.SelectedLanguage == UILanguage.ENG) ? "en" : "zh");
			if (text2.Length > 1)
			{
				text = text + "&tid=" + text2;
			}
			Process.Start(text);
		}
		catch
		{
		}
	}

	private void m_label_check_for_update_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.MiddleButton == MouseButtonState.Pressed && e.ClickCount == 2)
		{
			SetTrainerUpdateStatus(update_avalable: false);
			m_label_check_for_update.Foreground = new SolidColorBrush(Colors.Silver);
		}
	}

	private void m_label_flingtrainer_app_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.MiddleButton == MouseButtonState.Pressed && e.ClickCount == 2)
		{
			SetTrainerUpdateStatus(update_avalable: false);
			m_label_flingtrainer_app.Visibility = Visibility.Collapsed;
		}
	}

	private void m_label_flingtrainer_app_MouseLeftButtonClicked(object sender, MouseButtonEventArgs e)
	{
		Process.Start(UIText.Label_FLiNGTrainerApp_Url[UIText.SelectedLanguage]);
	}

	private void m_label_contribute_MouseLeftButtonClicked(object sender, MouseButtonEventArgs e)
	{
		Process.Start(UIText.Label_SupportAuthor_Url[UIText.SelectedLanguage]);
	}

	private void m_label_request_trainers_MouseLeftButtonClicked(object sender, MouseButtonEventArgs e)
	{
		Process.Start(UIText.Label_TrainerRequest_Url[UIText.SelectedLanguage]);
	}

	private void m_label_request_updates_MouseLeftButtonClicked(object sender, MouseButtonEventArgs e)
	{
		Process.Start(UIText.Label_UpdateRequest_Url[UIText.SelectedLanguage]);
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer { ComputedHorizontalScrollBarVisibility: Visibility.Visible } scrollViewer)
		{
			if (e.Delta > 0)
			{
				scrollViewer.LineLeft();
			}
			else
			{
				scrollViewer.LineRight();
			}
			e.Handled = true;
		}
	}

	private void m_ads_by_3dm_Click(object sender, RoutedEventArgs e)
	{
		if (UrlAdsBy3DM.Contains("http"))
		{
			Process.Start(UrlAdsBy3DM);
		}
	}

	private void TrainerGUI_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void m_picturebox_wemod_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed && m_picturebox_wemod.Cursor != Cursors.Hand)
		{
			e.Handled = true;
			DragMove();
		}
	}

	private void m_picturebox_wemod_Click(object sender, RoutedEventArgs e)
	{
		if (m_picturebox_wemod.Cursor == Cursors.Hand && WemodTrainerUrl.Contains("http"))
		{
			Process.Start(WemodTrainerUrl);
		}
	}

	private bool WemodPictureBoxHitTest(Image control, Point position)
	{
		bool result = true;
		if (HitTestVersion == 2)
		{
			result = position.X > 391.0 / 485.0 * control.ActualWidth && position.X < 474.0 / 485.0 * control.ActualWidth && position.Y > 168.0 / 255.0 * control.ActualHeight && position.Y < 228.0 / 255.0 * control.ActualHeight;
		}
		return result;
	}

	private void m_picturebox_wemod_image_MouseMove(object sender, MouseEventArgs e)
	{
		if (sender is Image { Height: not 0.0 } image)
		{
			m_picturebox_wemod.Cursor = (WemodPictureBoxHitTest(image, e.GetPosition(image)) ? Cursors.Hand : null);
		}
	}

	private void m_timer_waiting_for_game_Tick(object sender, EventArgs e)
	{
		m_label_target_processname.Text = ((m_label_target_processname.Text == string.Empty) ? TargetProcessName : string.Empty);
	}

	private void m_timer_window_startup_Tick(object sender, EventArgs e)
	{
		Opacity += 0.05;
		if (Opacity >= 1.0)
		{
			m_timer_window_startup.IsEnabled = false;
			Opacity = 1.0;
			Topmost = true;
			Topmost = false;
		}
	}

	private void ShowAdsBy3DM()
	{
		lock (m_label_ads_by_3dm)
		{
			string source = string.Empty;
			try
			{
				for (int i = 0; i < 30; i++)
				{
					lock (UrlAdCH)
					{
						if (UrlAdCH.Length >= 4)
						{
							if (UrlAdCH == "flxgq")
							{
								UrlAdCH = "https://www.3dmgame.com/flxgq.html";
							}
							break;
						}
					}
					Thread.Sleep(100);
				}
				using (WebClient webClient = new WebClient())
				{
					webClient.Headers[HttpRequestHeader.UserAgent] = "FLiNGTrainer";
					source = ((UrlAdCH.Length <= 4) ? webClient.DownloadString("https://www.3dmgame.com/flxgq.html") : webClient.DownloadString(UrlAdCH));
				}
				UrlAdsBy3DM = StringInBetween(source, "<a href=\"", "\"");
				string text = StringInBetween(source, "<img src=\"", "\"");
				if (UrlAdsBy3DM != string.Empty && text != string.Empty)
				{
					byte[] array = null;
					using (WebClient webClient2 = new WebClient())
					{
						webClient2.Headers[HttpRequestHeader.UserAgent] = "FLiNGTrainer";
						array = webClient2.DownloadData(text);
					}
					if (array == null)
					{
						return;
					}
					MemoryStream ms = new MemoryStream(array);
					try
					{
						Dispatcher.Invoke(() =>
						{
							m_ads_by_3dm.Visibility = Visibility.Visible;
							if (m_ads_by_3dm.Template.FindName("m_image_ads_by_3dm", m_ads_by_3dm) is Image image)
							{
								BitmapImage bitmapImage = new BitmapImage();
								bitmapImage.BeginInit();
								bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
								bitmapImage.StreamSource = ms;
								bitmapImage.EndInit();
								image.Source = bitmapImage;
							}
						});
						return;
					}
					finally
					{
						if (ms != null)
						{
							((IDisposable)ms).Dispose();
						}
					}
				}
				throw new Exception();
			}
			catch
			{
				Dispatcher.Invoke(() =>
				{
					m_ads_by_3dm.Visibility = Visibility.Collapsed;
				});
			}
		}
	}

	private void TrainerGUI_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (SkipSizeChangedEvent)
		{
			e.Handled = true;
			return;
		}
		UpdateLayout();
		double num = 0.0;
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is FrameworkElement frameworkElement)
			{
				num += frameworkElement.ActualHeight;
			}
		}
		double num2 = m_cheat_options_area.ActualHeight + (m_panel_hotkeys_options.ActualHeight - m_panel_hotkeys_options.MinHeight);
		if (num < num2)
		{
			double num3 = num2 - num;
			if (num3 > 0.0)
			{
				m_panel_hotkeys_options.Height = new GridLength(m_panel_hotkeys_options.MinHeight + num3 / 2.0);
			}
		}
	}

	private void m_setting_hotkey_SettingChanged(object sender, EventArgs e)
	{
		if (HaveSettings)
		{
			trainer_settings.customizable_hotkeys = m_setting_hotkey.IsOn;
			trainer_settings.Save();
		}
	}

	private void m_setting_save_values_SettingChanged(object sender, EventArgs e)
	{
		if (HaveSettings)
		{
			trainer_settings.save_trainer_values = m_setting_save_values.IsOn;
			trainer_settings.Save();
		}
	}

	private void m_setting_auto_enable_SettingChanged(object sender, EventArgs e)
	{
		if (HaveSettings)
		{
			trainer_settings.auto_activate_options = m_setting_auto_enable.IsOn;
			trainer_settings.Save();
		}
	}

	private void m_setting_save_options_SettingChecked(object sender, EventArgs e)
	{
		if (!HaveSettings)
		{
			return;
		}
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase cheatOptionBase)
			{
				if (!trainer_settings.options.ContainsKey(cheatOptionBase.ID))
				{
					trainer_settings.options.Add(cheatOptionBase.ID, new CheatOptionSettings());
				}
				trainer_settings.options[cheatOptionBase.ID].auto_activate = !(cheatOptionBase is CheatOptionSetValue) && cheatOptionBase.OptionEnabled;
			}
		}
		trainer_settings.Save();
		trainer_message_overlay_message.Text = UIText.CheatOptionsSaved[UIText.SelectedLanguage];
		trainer_message_overlay.Visibility = Visibility.Visible;
		new Thread(() =>
		{
			Thread.Sleep(1500);
			Dispatcher.Invoke(() =>
			{
				trainer_message_overlay.Visibility = Visibility.Collapsed;
			});
		}).Start();
	}

	private void SaveTrainerSettings()
	{
		if (!HaveSettings)
		{
			return;
		}
		try
		{
			foreach (CheatOptionBase allOption in GetAllOptions())
			{
				if (!trainer_settings.options.ContainsKey(allOption.ID))
				{
					trainer_settings.options.Add(allOption.ID, new CheatOptionSettings());
				}
				if (trainer_settings.save_trainer_values)
				{
					trainer_settings.options[allOption.ID].input_value = allOption.GetInputValue();
				}
				if (!trainer_settings.customizable_hotkeys)
				{
					trainer_settings.options[allOption.ID].hotkey_modifier = 0;
					trainer_settings.options[allOption.ID].hotkey_value = 0;
				}
			}
			trainer_settings.Save();
		}
		catch
		{
		}
	}

	private void TrainerCall_SaveTrainerSettings()
	{
		SaveTrainerSettings();
		WriteValue(1);
	}

	private string GetCheckedNoteFilePath()
	{
		return GlobalVars.game_settings_path + "\\notes_checked.txt";
	}

	private void SaveCheckedNotes()
	{
		if (GlobalVars.game_settings_path.Length <= 3)
		{
			return;
		}
		try
		{
			string[] contents = CheatOptionToolTip.CheckedHashes.Where((string s) => !string.IsNullOrWhiteSpace(s)).Distinct().ToArray();
			File.WriteAllLines(GetCheckedNoteFilePath(), contents);
		}
		catch
		{
		}
	}

	private void TrainerGUI_Closing(object sender, CancelEventArgs e)
	{
		if (HaveSettings)
		{
			SaveTrainerSettings();
		}
		if (CheatOptionToolTip.CheckedHashes.Count > 0)
		{
			SaveCheckedNotes();
		}
	}

	private void TrainerGUI_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (Keyboard.FocusedElement is TextBox element)
		{
			DependencyObject focusScope = FocusManager.GetFocusScope(element);
			if (focusScope != null)
			{
				FocusManager.SetFocusedElement(focusScope, this);
			}
		}
	}

	private void SetAllNotesChecked()
	{
		CheatOptionToolTip.GlobalUseUnreadTooltipColor = false;
		foreach (object child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase cheatOptionBase)
			{
				cheatOptionBase.SetTooltipMarkerColor(CheatOptionToolTip.DefaultTooltipMarkerColor);
			}
			else if (child is CheatOptionLabel cheatOptionLabel)
			{
				cheatOptionLabel.SetTooltipMarkerColor(CheatOptionToolTip.DefaultTooltipMarkerColor);
			}
		}
	}

	private void TrainerGUI_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key != Key.D || !Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.LeftShift))
		{
			return;
		}
		try
		{
			if (File.Exists(GlobalVars.settings_path + "\\trainer-settings\\debug"))
			{
				HideV2Panel = !HideV2Panel;
				m_label_flingtrainer_app.Visibility = Visibility.Collapsed;
				SetAllNotesChecked();
				UpdateUI();
			}
		}
		catch
		{
		}
	}

	private void m_label_trainer_version_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if ((Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.Control || e.LeftButton != MouseButtonState.Pressed || IsUpdateAvailable)
		{
			return;
		}
		try
		{
			if (File.Exists(GlobalVars.settings_path + "\\trainer-settings\\debug"))
			{
				m_label_trainer_version.Text = UIText.Label_TrainerVersion[UIText.SelectedLanguage] + (m_label_trainer_version.Text.Contains(TrainerBuildDate) ? UIText.Label_LatestVersion[UIText.SelectedLanguage] : TrainerBuildDate);
			}
		}
		catch
		{
		}
	}

	public void BeginEditHotkey(string id)
	{
		HotkeyEditor.Reset(id);
		edit_hotkey_overlay.Visibility = Visibility.Visible;
		edit_hotkey_overlay_input_label.Text = "...";
		m_timer_edit_hotkeys.IsEnabled = true;
	}

	private void m_timer_edit_hotkeys_Tick(object sender, EventArgs e)
	{
		if (edit_hotkey_overlay.Visibility != Visibility.Visible)
		{
			return;
		}
		if ((Interop.GetAsyncKeyState(27) & 0x8000) != 0)
		{
			m_timer_edit_hotkeys.IsEnabled = false;
			edit_hotkey_overlay.Visibility = Visibility.Collapsed;
			return;
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		if ((Interop.GetAsyncKeyState(17) & 0x8000) != 0)
		{
			num = 17;
		}
		if ((Interop.GetAsyncKeyState(18) & 0x8000) != 0)
		{
			num = 18;
		}
		if ((Interop.GetAsyncKeyState(16) & 0x8000) != 0)
		{
			num = 16;
		}
		foreach (KeyValuePair<int, string> item in VirtualKeyName.KeyNameMap)
		{
			if (item.Key != 17 && item.Key != 18 && item.Key != 16 && (Interop.GetAsyncKeyState(item.Key) & 0x8000) != 0)
			{
				num2 = item.Key;
			}
		}
		if (HotkeyEditor.Modifier != num)
		{
			flag = true;
			HotkeyEditor.Modifier = num;
		}
		if (HotkeyEditor.Hotkey != num2)
		{
			flag = true;
			HotkeyEditor.Hotkey = num2;
		}
		if (!flag)
		{
			return;
		}
		string hotkeyString = HotkeyEditor.GetHotkeyString();
		edit_hotkey_overlay_input_label.Text = ((hotkeyString.Length > 0) ? hotkeyString : "...");
		if (HotkeyEditor.Hotkey == 0)
		{
			return;
		}
		foreach (CheatOptionBase allOption in GetAllOptions())
		{
			if (allOption.ID == HotkeyEditor.ID)
			{
				ChangeOptionHotkey(allOption, HotkeyEditor.Hotkey, HotkeyEditor.Modifier);
				break;
			}
		}
		edit_hotkey_overlay.Visibility = Visibility.Collapsed;
		m_timer_edit_hotkeys.IsEnabled = false;
	}

	private void trainer_message_overlay_MouseDown(object sender, MouseButtonEventArgs e)
	{
		trainer_message_overlay.Visibility = Visibility.Collapsed;
	}

	private void btn_anticheat_bypass_Click(object sender, RoutedEventArgs e)
	{
		SendTrainerCommand("{CMD}_InstallAnticheatBypass", "");
	}

	private void btn_launch_gamepass_Click(object sender, RoutedEventArgs e)
	{
		if (!LocalSettings.ContainsKey("GamePassExePath"))
		{
			return;
		}
		string text = LocalSettings["GamePassExePath"];
		if (File.Exists(text))
		{
			Process.Start(text);
			trainer_message_overlay_message.Text = UIText.PleaseWaitForGamePassVersion[UIText.SelectedLanguage];
			trainer_message_overlay.Visibility = Visibility.Visible;
			btn_launch_gamepass.Visibility = Visibility.Collapsed;
			new Thread(() =>
			{
				Thread.Sleep(5000);
				Dispatcher.Invoke(() =>
				{
					trainer_message_overlay.Visibility = Visibility.Collapsed;
				});
			}).Start();
		}
		else
		{
			trainer_message_overlay_message.Text = UIText.GamePassVersionFileNotExists[UIText.SelectedLanguage];
			trainer_message_overlay.Visibility = Visibility.Visible;
		}
	}

	protected void InitializeNamePipe(string name)
	{
		m_named_pipe = new NamedPipeServerStream(name, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.WriteThrough);
		m_named_pipe.WaitForConnection();
	}

	protected bool IsPipeConnected()
	{
		if (m_named_pipe == null)
		{
			return false;
		}
		return m_named_pipe.IsConnected;
	}

	protected void Disconnect()
	{
		if (m_named_pipe != null)
		{
			m_named_pipe.Dispose();
		}
	}

	protected sbyte ReadSByte()
	{
		return (sbyte)m_named_pipe.ReadByte();
	}

	protected byte ReadByte()
	{
		return (byte)m_named_pipe.ReadByte();
	}

	protected short ReadInt16()
	{
		byte[] array = new byte[2];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToInt16(array, 0);
	}

	protected ushort ReadUInt16()
	{
		byte[] array = new byte[2];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToUInt16(array, 0);
	}

	protected int ReadInt32()
	{
		byte[] array = new byte[4];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToInt32(array, 0);
	}

	protected uint ReadUInt32()
	{
		byte[] array = new byte[4];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToUInt32(array, 0);
	}

	protected long ReadInt64()
	{
		byte[] array = new byte[8];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToInt64(array, 0);
	}

	protected ulong ReadUInt64()
	{
		byte[] array = new byte[8];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToUInt64(array, 0);
	}

	protected float ReadFloat()
	{
		byte[] array = new byte[4];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToSingle(array, 0);
	}

	protected double ReadDouble()
	{
		byte[] array = new byte[8];
		m_named_pipe.Read(array, 0, array.Length);
		return BitConverter.ToDouble(array, 0);
	}

	protected IntPtr ReadIntPtr()
	{
		byte[] array = new byte[IntPtr.Size];
		m_named_pipe.Read(array, 0, array.Length);
		if (IntPtr.Size != 4)
		{
			return (IntPtr)BitConverter.ToInt64(array, 0);
		}
		return (IntPtr)BitConverter.ToInt32(array, 0);
	}

	protected UIntPtr ReadUIntPtr()
	{
		byte[] array = new byte[UIntPtr.Size];
		m_named_pipe.Read(array, 0, array.Length);
		if (UIntPtr.Size != 4)
		{
			return (UIntPtr)(ulong)BitConverter.ToInt64(array, 0);
		}
		return (UIntPtr)(ulong)BitConverter.ToInt32(array, 0);
	}

	protected void WriteValue(byte value)
	{
		m_named_pipe.WriteByte(value);
	}

	protected void WriteValue(sbyte value)
	{
		m_named_pipe.WriteByte((byte)value);
	}

	protected void WriteValue(short value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(int value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(long value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(ushort value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(uint value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(ulong value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(IntPtr value)
	{
		byte[] array = ((IntPtr.Size == 4) ? BitConverter.GetBytes(value.ToInt32()) : BitConverter.GetBytes(value.ToInt64()));
		m_named_pipe.Write(array, 0, array.Length);
	}

	protected void WriteValue(UIntPtr value)
	{
		byte[] array = ((UIntPtr.Size == 4) ? BitConverter.GetBytes(value.ToUInt32()) : BitConverter.GetBytes(value.ToUInt64()));
		m_named_pipe.Write(array, 0, array.Length);
	}

	protected void WriteValue(float value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(double value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected void WriteValue(Enum value)
	{
		byte[] bytes = BitConverter.GetBytes(Convert.ToInt32(value));
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	public void WriteString(string source)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(source + "\0");
		WriteValue(bytes.Length);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	public void WriteUnicodeString(string source)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(source + "\0");
		WriteValue(bytes.Length);
		m_named_pipe.Write(bytes, 0, bytes.Length);
	}

	protected string ReadString()
	{
		byte[] array = new byte[ReadInt32()];
		m_named_pipe.Read(array, 0, array.Length);
		return Encoding.Default.GetString(array.ToArray());
	}

	protected string ReadUnicodeString()
	{
		byte[] array = new byte[ReadInt32()];
		m_named_pipe.Read(array, 0, array.Length);
		return Encoding.Unicode.GetString(array.ToArray());
	}

	public MainWindow()
	{
		Instance = this;
		InitializeComponent();
		InitializeTimers();
		UIText.Initialize();
	}

	private void TrainerGUI_Loaded(object sender, RoutedEventArgs e)
	{
		Opacity = 0.0;
		ToolTipService.ShowDurationProperty.OverrideMetadata(typeof(DependencyObject), new FrameworkPropertyMetadata(int.MaxValue));
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
		GlobalVars.settings_path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\FLiNGTrainer";
		GlobalVars.app_settings_path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\FLiNGTrainer_App";
		GlobalVars.app_setting_file_path = GlobalVars.app_settings_path + "\\settings.json";
		m_trainer_initialize_overlay.Visibility = Visibility.Collapsed;
		trainer_message_overlay.Visibility = Visibility.Collapsed;
		edit_hotkey_overlay.Visibility = Visibility.Collapsed;
		new Thread(StartCommunication).Start();
		CheckTrainerConnection();
		try
		{
			if (Mutex.TryOpenExisting("FLiNGTrainerAppInstance", out var _))
			{
				m_label_flingtrainer_app.Visibility = Visibility.Collapsed;
			}
		}
		catch
		{
		}
	}

	public void StartCommunication()
	{
		InitializeNamePipe("FLiNGTrainerNamedPipe_" + Process.GetCurrentProcess().Id);
		while (true)
		{
			try
			{
				PipeCommand pipeCommand = (PipeCommand)ReadInt32();
				lock (m_lock_communication)
				{
					switch (pipeCommand)
					{
					case PipeCommand.SetLanguage:
						UIText.SelectedLanguage = (UILanguage)ReadInt32();
						SettingFilePath = ReadUnicodeString();
						Dispatcher.Invoke(() =>
						{
							if (UIText.SelectedLanguage == UILanguage.CHS)
							{
								m_radiobutton_chs.IsChecked = true;
							}
							if (UIText.SelectedLanguage == UILanguage.CHT)
							{
								m_radiobutton_cht.IsChecked = true;
							}
							if (UIText.SelectedLanguage == UILanguage.ENG)
							{
								m_radiobutton_eng.IsChecked = true;
							}
						});
						break;
					case PipeCommand.SetGuiTexts:
						Dispatcher.Invoke(TrainerCall_SetGuiTexts);
						break;
					case PipeCommand.SetGameState:
						Dispatcher.Invoke(TrainerCall_SetGameState);
						break;
					case PipeCommand.SetGameCover:
						Dispatcher.Invoke(TrainerCall_SetGameCover);
						break;
					case PipeCommand.SetOptionList:
						Dispatcher.Invoke(TrainerCall_SetOptionList);
						break;
					case PipeCommand.SetFunctionPointers:
						TrainerCall_SetFunctionPointers();
						break;
					case PipeCommand.SetCheatOptionState:
						Dispatcher.Invoke(TrainerCall_SetCheatOptionState);
						break;
					case PipeCommand.SetTrainerUpdate:
						Dispatcher.Invoke(TrainerCall_SetTrainerUpdateStatus);
						break;
					case PipeCommand.GetInputValue:
						Dispatcher.Invoke(TrainerCall_GetInputValue);
						break;
					case PipeCommand.SetTrainerWindowSizeLimit:
						Dispatcher.Invoke(TrainerCall_SetWindowSizeLimit);
						break;
					case PipeCommand.CustomCommand:
						TrainerCall_CustomCommand();
						break;
					}
				}
			}
			catch
			{
				break;
			}
		}
	}

	private void TrainerCall_CustomCommand()
	{
		switch (ReadString())
		{
		case "TRAINER_ID":
			WriteValue(1);
			TrainerID = ReadString();
			if (TrainerID.Length < 5)
			{
				TrainerID = "none";
			}
			trainer_settings.id = TrainerID;
			GlobalVars.game_settings_path = GlobalVars.settings_path + "\\trainer-logs\\" + TrainerID;
			Utils.TryCreateDirectoryIfNotExists(GlobalVars.game_settings_path);
			break;
		case "CHADURL":
			WriteValue(1);
			lock (UrlAdCH)
			{
				UrlAdCH = ReadUnicodeString();
				break;
			}
		case "RESETCHADURL":
			WriteValue(1);
			UrlAdCH = string.Empty;
			new Thread(ShowAdsBy3DM).Start();
			break;
		case "WMURL":
			WriteValue(1);
			Dispatcher.Invoke(TrainerCall_SetWemodTrainer);
			break;
		case "SETTINGS":
			WriteValue(1);
			Dispatcher.Invoke(TrainerCall_GetSettings);
			break;
		case "SET_GAMEPASS_EXE_PATH":
			WriteValue(1);
			Dispatcher.Invoke(TrainerCall_SetGamePassPath);
			break;
		case "ENABLE_ANTICHEAT_BYPASS":
			WriteValue(1);
			Dispatcher.Invoke(TrainerCall_EnableAnticheatBypass);
			break;
		case "TRAINER_INITIALIZE":
			WriteValue(1);
			SkipAutoActivateOnSetGameState = true;
			Dispatcher.Invoke(() =>
			{
				bool flag = ReadInt32() == 1;
				m_cheat_options_area.Visibility = ((!flag) ? Visibility.Hidden : Visibility.Visible);
				m_trainer_initialize_overlay.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
				if (flag)
				{
					TriggerAutoActivateOptions();
				}
			});
			break;
		case "SAVE_SETTINGS":
			WriteValue(1);
			Dispatcher.Invoke(TrainerCall_SaveTrainerSettings);
			break;
		case "CUSTOM_INIT_MESSAGE":
			WriteValue(1);
			Dispatcher.Invoke(TrainerCall_SetCustomInitMessage);
			break;
		case "CHECK_UPDATE":
		{
			WriteValue(1);
			string trainer_version = ReadUnicodeString();
			string update_url = ReadString();
			new Thread(() =>
			{
				CheckForTrainerUpdate(trainer_version, update_url);
			}).Start();
			break;
		}
		case "SET_COMBOBOX_ITEMS":
		{
			WriteValue(1);
			string id = ReadString();
			string[] item_list = ReadUnicodeString().Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			Dispatcher.Invoke(() =>
			{
				SetComboBoxItems(id, item_list);
			});
			break;
		}
		default:
			WriteValue(0);
			break;
		}
	}

	private CheatOptionBase GetOptionFromID(string id)
	{
		return GetAllOptions().FirstOrDefault((CheatOptionBase option_base) => option_base.ID == id);
	}

	private void SetComboBoxItems(string id, string[] item_list)
	{
		if (item_list.Length != 0 && GetOptionFromID(id) is CheatOptionSetComboBox cheatOptionSetComboBox)
		{
			cheatOptionSetComboBox.ClearComboBoxItems();
			cheatOptionSetComboBox.AddComboBoxItems(item_list);
			if (cheatOptionSetComboBox.IsGroupOwner && cheatOptionSetComboBox.GroupName != string.Empty)
			{
				cheatOptionSetComboBox.SyncGroupItems();
			}
		}
	}

	private void TrainerCall_SetCustomInitMessage()
	{
		string message_chs = ReadUnicodeString();
		string message_cht = ReadUnicodeString();
		string message_eng = ReadUnicodeString();
		m_trainer_initialize_overlay.SetCustomMessage(message_chs, message_cht, message_eng);
	}

	private void TrainerCall_SetGamePassPath()
	{
		string value = ReadUnicodeString();
		LocalSettings["GamePassExePath"] = value;
		btn_launch_gamepass.Content = UIText.LaunchGamePassVersion[UIText.SelectedLanguage];
		btn_launch_gamepass.Visibility = Visibility.Visible;
	}

	private void TrainerCall_EnableAnticheatBypass()
	{
		btn_anticheat_bypass.Content = UIText.InstallAntiCheatBypass[UIText.SelectedLanguage];
		btn_anticheat_bypass.Visibility = ((ReadInt32() != 1) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void ResetWindowSize()
	{
		SkipSizeChangedEvent = true;
		UpdateLayout();
		double actualHeight = m_panel_top.ActualHeight;
		double value = m_panel_bottom.Height.Value;
		double minHeight = m_panel_hotkeys_options.MinHeight;
		double num = Math.Max(m_picturebox_gamecover.RenderSize.Height, m_picturebox_gamecover.MinHeight);
		m_panel_hotkeys_options.Height = new GridLength(minHeight);
		double num2 = BorderThickness.Top + BorderThickness.Bottom;
		double num3 = ((m_forum_support_panel.ActualHeight > m_forum_support_panel.MinHeight) ? m_forum_support_panel.ActualHeight : m_forum_support_panel.MinHeight);
		double num4 = actualHeight + num + m_panel_left_info_area.ActualHeight + num3 + num2;
		if (ActualWidth < 800.0)
		{
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			List<KeyValuePair<CustomSpacer, double>> list = new List<KeyValuePair<CustomSpacer, double>>();
			foreach (UIElement child in m_cheat_options_area.Children)
			{
				if (child is FrameworkElement frameworkElement)
				{
					if (frameworkElement is CustomSpacer { SplitColumn: not false } customSpacer)
					{
						list.Add(new KeyValuePair<CustomSpacer, double>(customSpacer, num7));
						num7 = 0.0;
					}
					num7 += frameworkElement.ActualHeight;
				}
			}
			num6 = num7;
			list.Add(new KeyValuePair<CustomSpacer, double>(null, num7));
			if (list.Count > 1)
			{
				foreach (KeyValuePair<CustomSpacer, double> item in list)
				{
					if (item.Value > num6)
					{
						num6 = item.Value;
					}
				}
				if (num6 > 0.0)
				{
					foreach (KeyValuePair<CustomSpacer, double> item2 in list)
					{
						if (num6 > item2.Value && item2.Key != null)
						{
							item2.Key.Height = num6 - item2.Value;
						}
					}
				}
			}
			num5 = Math.Max(num6, m_cheat_options_area.ActualHeight);
			double num8 = actualHeight + minHeight + num5 + value + num2;
			if (list.Count > 1)
			{
				Width = MinWidth - 18.0 + (double)((list.Count - 1) * 520) + BorderThickness.Left + BorderThickness.Right;
			}
			Height = ((num4 > num8) ? num4 : (num8 + 2.0));
			UpdateLayout();
			if (m_cheat_options_area.ActualHeight > m_cheat_options_area.DesiredSize.Height && list.Count < 2)
			{
				double num9 = m_cheat_options_area.ActualHeight - m_cheat_options_area.DesiredSize.Height - num2;
				if (num9 > 0.0)
				{
					m_panel_hotkeys_options.Height = new GridLength(BorderThickness.Top + minHeight + num9 / 2.0);
				}
			}
		}
		Left = (SystemParameters.WorkArea.Width - Width) / 2.0;
		Top = (SystemParameters.WorkArea.Height - Height) / 2.0;
		SkipSizeChangedEvent = false;
	}

	private void TrainerCall_GetSettings()
	{
		string[] array = ReadString().Replace("\r", "").Replace("\n", "").Trim()
			.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length == 2)
			{
				LocalSettings[array2[0]] = array2[1];
			}
		}
	}

	private void TrainerCall_SetWemodTrainer()
	{
		WemodTrainerUrl = ReadString();
		m_picturebox_wemod.Visibility = ((WemodTrainerUrl.Length <= 5) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void TrainerCall_SetWindowSizeLimit()
	{
		SkipSizeChangedEvent = true;
		int num = ReadInt32();
		if (num == -1)
		{
			num = (int)MaxWidth;
		}
		int num2 = ReadInt32();
		if (num2 == -1)
		{
			num2 = (int)MaxHeight;
		}
		Width = (double)num + BorderThickness.Left + BorderThickness.Right;
		Height = (double)num2 + BorderThickness.Top + BorderThickness.Bottom;
		SkipSizeChangedEvent = false;
	}

	private void TrainerCall_SetCheatOptionState()
	{
		string text = ReadString();
		bool optionState = ReadInt32() == 1;
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase cheatOptionBase && cheatOptionBase.ID == text)
			{
				cheatOptionBase.SetOptionState(optionState);
			}
		}
		Focus();
	}

	private void TrainerCall_GetInputValue()
	{
		string text = ReadString();
		string source = "0";
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase cheatOptionBase && cheatOptionBase.ID == text)
			{
				source = cheatOptionBase.GetInputValue();
				break;
			}
		}
		WriteString(source);
	}

	private void TrainerCall_SetFunctionPointers()
	{
		ExecuteTrainerCommand = (TrainerCommandDelegate)Marshal.GetDelegateForFunctionPointer(ReadIntPtr(), typeof(TrainerCommandDelegate));
	}

	private void TrainerCall_SetGuiTexts()
	{
		UIText.GameTitle[UILanguage.CHS] = ReadUnicodeString();
		UIText.GameTitle[UILanguage.CHT] = Interop.ToTraditional(UIText.GameTitle[UILanguage.CHS]);
		UIText.GameTitle[UILanguage.ENG] = ReadUnicodeString();
		UIText.VersionTitle[UILanguage.CHS] = ReadUnicodeString();
		UIText.VersionTitle[UILanguage.CHT] = Interop.ToTraditional(UIText.VersionTitle[UILanguage.CHS]);
		UIText.VersionTitle[UILanguage.ENG] = ReadUnicodeString();
		TargetProcessName = ReadUnicodeString();
		TrainerBuildDate = ReadUnicodeString();
		UpdateUrl[UILanguage.CHS] = ReadString();
		UpdateUrl[UILanguage.CHT] = UpdateUrl[UILanguage.CHS];
		UpdateUrl[UILanguage.ENG] = ReadString();
		RefreshGUIText();
	}

	private void TrainerCall_SetGameCover()
	{
		int num = ReadInt32();
		IntPtr source = ReadIntPtr();
		byte[] array = new byte[num];
		Marshal.Copy(source, array, 0, num);
		try
		{
			using MemoryStream streamSource = new MemoryStream(array);
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.StreamSource = streamSource;
			bitmapImage.EndInit();
			m_picturebox_gamecover.Source = bitmapImage;
		}
		catch
		{
		}
	}

	private void TrainerCall_SetGameState()
	{
		ProcessID = ReadInt32();
		IsGameRunning = ProcessID != 0;
		m_label_processid.Text = UIText.Label_GameProcessID[UIText.SelectedLanguage] + (IsGameRunning ? ProcessID.ToString() : string.Empty);
		m_label_target_processname.Text = TargetProcessName;
		m_timer_waiting_for_game.IsEnabled = !IsGameRunning;
		if (IsGameRunning)
		{
			if (btn_launch_gamepass.Visibility != Visibility.Collapsed)
			{
				btn_launch_gamepass.Visibility = Visibility.Collapsed;
			}
			if (SkipAutoActivateOnSetGameState)
			{
				return;
			}
			new Thread(() =>
			{
				Thread.Sleep(1000);
				if (!SkipAutoActivateOnSetGameState)
				{
					Dispatcher.Invoke(TriggerAutoActivateOptions);
				}
			}).Start();
			return;
		}
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase cheatOptionBase)
			{
				cheatOptionBase.SetOptionState(enabled: false);
			}
		}
	}

	private List<CheatOptionBase> GetAllOptions()
	{
		List<CheatOptionBase> list = new List<CheatOptionBase>();
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void TrainerCall_SetOptionList()
	{
		string option_list = ReadUnicodeString().Trim();
		string english_option_list = ReadUnicodeString().Trim().Replace(" – ", " - ");
		SetupCheatOptions(option_list, english_option_list);
		ResetWindowSize();
		ApplySavedSettings();
	}

	private void TrainerCall_SetTrainerUpdateStatus()
	{
		SetTrainerUpdateStatus(ReadInt32() == 1);
	}

	private void SetTrainerUpdateStatus(bool update_avalable)
	{
		IsUpdateAvailable = update_avalable;
		if (!IsUpdateAvailable && !UIText.Label_CheckForUpdate[UILanguage.CHS].Contains("(√)"))
		{
			UIText.Label_CheckForUpdate[UILanguage.CHS] += " (√)";
			UIText.Label_CheckForUpdate[UILanguage.CHT] += " (√)";
			UIText.Label_CheckForUpdate[UILanguage.ENG] += " (√)";
		}
		UIText.Label_LatestVersion[UILanguage.CHS] = "最新版本";
		UIText.Label_LatestVersion[UILanguage.CHT] = "最新版本";
		UIText.Label_LatestVersion[UILanguage.ENG] = "Latest Version";
		UIText.Label_OutdatedVersion[UILanguage.CHS] = "当前版本已过时";
		UIText.Label_OutdatedVersion[UILanguage.CHT] = "當前版本已過時";
		UIText.Label_OutdatedVersion[UILanguage.ENG] = "Outdated Version";
		RefreshGUIText();
	}

	private string SetupOptionId(string input)
	{
		string text = string.Empty;
		string text2 = input.Substring(0, input.LastIndexOf(" - ") + 3);
		int num = text2.IndexOf(".");
		if (num >= 0)
		{
			int num2 = text2.IndexOf("数字键");
			if (num2 < 0 || num < num2)
			{
				if (input.IndexOf("_") == 0)
				{
					input = input.Remove(0, 1);
				}
				return input;
			}
		}
		if (text2.StartsWith("Ctrl"))
		{
			text += "C";
		}
		else if (text2.StartsWith("Alt"))
		{
			text += "A";
		}
		else if (text2.StartsWith("Shift"))
		{
			text += "S";
		}
		if (text2.Contains("数字键"))
		{
			text += StringInBetween(text2, "数字键 ", " - ");
		}
		else if ((text2.StartsWith("F") || text2.Contains("+F")) && !text2.Contains("F - "))
		{
			text = text + "F" + StringInBetween(text2, "F", " - ");
		}
		else if (text2.Contains("PageUp"))
		{
			text += "PageUp";
		}
		else if (text2.Contains("PageDown"))
		{
			text += "PageDown";
		}
		else if (text2.Contains("Home"))
		{
			text += "Home";
		}
		else if (text2.Contains("End"))
		{
			text += "End";
		}
		else if (text2.Contains("Delete"))
		{
			text += "Delete";
		}
		else if (text2.Contains("Insert"))
		{
			text += "Insert";
		}
		else if (text2.StartsWith("N"))
		{
			text = text2.Substring(0, text2.IndexOf(" - "));
		}
		return text + "." + input;
	}

	private void SetupCheatOptions(string option_list, string english_option_list)
	{
		SetupCheckedNotes();
		option_list = option_list.Replace("\r\n", "\n");
		english_option_list = english_option_list.Replace("\r\n", "\n");
		string[] array = option_list.Split('\n');
		string[] array2 = english_option_list.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim().Length > 0)
			{
				if (array[i].StartsWith("<label>"))
				{
					CreateCheatOptionLabel(array[i].Trim(), array2[i].Trim());
					continue;
				}
				if (array[i].StartsWith("<split"))
				{
					CustomSpacer customSpacer = new CustomSpacer(split_column: true);
					customSpacer.Height = 0.0;
					m_cheat_options_area.Children.Add(customSpacer);
					continue;
				}
				try
				{
					array[i] = SetupOptionId(array[i].Trim());
					CreateOptionControl(array[i], array2[i].Trim());
				}
				catch (Exception ex)
				{
					string text = ((array.Length > i) ? array[i] : string.Empty);
					string text2 = ((array2.Length > i) ? array2[i] : string.Empty);
					MessageBox.Show(UIText.OptionListError[UIText.SelectedLanguage] + "\n\n" + text + "\n\n" + text2 + "\n\n" + ex.Message + ((ex.InnerException != null) ? ("\n\n" + ex.InnerException.Message) : string.Empty));
				}
			}
			else
			{
				m_cheat_options_area.Children.Add(new CustomSpacer());
			}
		}
		RefreshCheatOptionText();
	}

	private void CreateOptionControl(string option, string option_english)
	{
		option = option.Replace(" - - ", " Minus - ");
		option_english = option_english.Replace(" - - ", " Minus - ");
		string[] array = option.Split(new string[1] { " - " }, StringSplitOptions.None);
		string[] array2 = option_english.Split(new string[1] { " - " }, StringSplitOptions.None);
		if (array2.Length != 2)
		{
			array2 = new string[2]
			{
				string.Empty,
				option_english
			};
		}
		array[0] = array[0].Replace("..", "Dot.");
		int num = array[0].IndexOf(".");
		string id = array[0].Substring(0, num).Replace("Dot", ".");
		string text = array[0].Substring(num + 1).Replace("Minus", "-");
		if (text.StartsWith("N"))
		{
			text = "          ";
		}
		string text2 = array2[0].Replace("Minus", "-");
		if (text2.StartsWith("N") && !text2.Contains("Num") && !text2.Contains("NUM"))
		{
			text2 = "          ";
		}
		string text3 = array[1];
		string text4 = array2[1];
		string tooltip_chinese = string.Empty;
		string tooltip_english = string.Empty;
		int num2 = text3.LastIndexOf("**");
		if (num2 > 0)
		{
			tooltip_chinese = text3.Substring(num2 + 2).Trim();
			text3 = text3.Remove(num2).Trim();
		}
		num2 = text4.LastIndexOf("**");
		if (num2 > 0)
		{
			tooltip_english = text4.Substring(num2 + 2).Trim();
			text4 = text4.Remove(num2).Trim();
		}
		if (text3.StartsWith("<input "))
		{
			CreateCheatOptionWithInput(id, text, text2, text3, text4, tooltip_chinese, tooltip_english);
		}
		else if (text3.StartsWith("<input_set ") || text3.StartsWith("<input_set>"))
		{
			CreateCheatOptionSetValue(id, text, text2, text3, text4, tooltip_chinese, tooltip_english);
		}
		else if (text3.StartsWith("<slider ") || text3.StartsWith("<input_adjust "))
		{
			CreateCheatOptionWithInputAdjustment(id, text, text2, text3, text4, tooltip_chinese, tooltip_english);
		}
		else if (text3.StartsWith("<combobox "))
		{
			CreateCheatOptionSetComboBox(id, text, text2, text3, text4, tooltip_chinese, tooltip_english);
		}
		else
		{
			CreateCheatOption(id, text, text2, text3, text4, tooltip_chinese, tooltip_english);
		}
	}

	private void CreateCheatOptionWithInputAdjustment(string id, string hotkey, string hotkey_english, string description, string description_english, string tooltip_chinese, string tooltip_english)
	{
		CheatOptionWithInputAdjustment cheatOptionWithInputAdjustment = new CheatOptionWithInputAdjustment();
		if (double.TryParse(StringInBetween(description, "min=\"", "\""), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			cheatOptionWithInputAdjustment.MinimumValue = result;
		}
		result = 9999.9;
		if (double.TryParse(StringInBetween(description, "max=\"", "\""), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
		{
			cheatOptionWithInputAdjustment.MaximumValue = result;
		}
		if ((int)cheatOptionWithInputAdjustment.MaximumValue == 16)
		{
			cheatOptionWithInputAdjustment.MaximumValue = 9999.9;
		}
		double stepping = 0.1;
		string text = StringInBetween(description, "step=\"", "\"");
		if (text.Length > 0 && double.TryParse(text, out var result2))
		{
			stepping = result2;
		}
		cheatOptionWithInputAdjustment.Stepping = stepping;
		result = 0.0;
		if (double.TryParse(StringInBetween(description, "default=\"", "\""), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
		{
			cheatOptionWithInputAdjustment.Value = result;
		}
		if (description.Contains("numbersonly=\"false\""))
		{
			cheatOptionWithInputAdjustment.NumbersOnly = false;
		}
		else if (description.Contains("integersonly=\"true\""))
		{
			cheatOptionWithInputAdjustment.IntegersOnly = true;
		}
		description = description.Substring(description.IndexOf(">") + 1);
		InitCheatOption(cheatOptionWithInputAdjustment, id, hotkey, hotkey_english, description, description_english, tooltip_chinese, tooltip_english);
	}

	private void CreateCheatOptionWithInput(string id, string hotkey, string hotkey_english, string description, string description_english, string tooltip_chinese, string tooltip_english)
	{
		CheatOptionWithInput cheatOptionWithInput = new CheatOptionWithInput
		{
			Value = StringInBetween(description, "default=\"", "\"")
		};
		if (description.Contains("numbersonly=\"false\""))
		{
			cheatOptionWithInput.NumbersOnly = false;
		}
		else if (description.Contains("integersonly=\"false\"") || cheatOptionWithInput.Value.Contains("."))
		{
			cheatOptionWithInput.IntegersOnly = false;
		}
		description = description.Substring(description.IndexOf(">") + 1);
		InitCheatOption(cheatOptionWithInput, id, hotkey, hotkey_english, description, description_english, tooltip_chinese, tooltip_english);
	}

	private void CreateCheatOptionSetValue(string id, string hotkey, string hotkey_english, string description, string description_english, string tooltip_chinese, string tooltip_english)
	{
		CheatOptionSetValue cheatOptionSetValue = new CheatOptionSetValue
		{
			Value = StringInBetween(description, "default=\"", "\"")
		};
		if (description.Contains("<input_set>") || description.Contains("no_textbox"))
		{
			cheatOptionSetValue.ShowTextBox(show: false);
		}
		if (description.Contains("numbersonly=\"false\""))
		{
			cheatOptionSetValue.NumbersOnly = false;
		}
		else if (description.Contains("integersonly=\"false\"") || cheatOptionSetValue.Value.Contains("."))
		{
			cheatOptionSetValue.IntegersOnly = false;
		}
		description = description.Substring(description.IndexOf(">") + 1);
		InitCheatOption(cheatOptionSetValue, id, hotkey, hotkey_english, description, description_english, tooltip_chinese, tooltip_english);
	}

	private void CreateCheatOptionSetComboBox(string id, string hotkey, string hotkey_english, string description, string description_english, string tooltip_chinese, string tooltip_english)
	{
		CheatOptionSetComboBox cheatOptionSetComboBox = new CheatOptionSetComboBox
		{
			Value = StringInBetween(description, "default=\"", "\"")
		};
		string text = StringInBetween(description, "group=\"", "\"");
		if (text != string.Empty)
		{
			cheatOptionSetComboBox.GroupName = text;
			if (description.Contains("group_owner") || !IsComboBoxGroupExists(text))
			{
				SetComboBoxGroupOwner(text, cheatOptionSetComboBox);
			}
		}
		description = description.Substring(description.IndexOf(">") + 1);
		if (id == "save_location" && !tooltip_chinese.Contains("!!") && !tooltip_english.Contains("!!"))
		{
			tooltip_chinese += "\n\n注：如果要删除已保存的位置，在数值/名字后面加!!，然后再激活一次此功即可。";
			tooltip_english += "\n\nNote: To delete a saved location, add !! to the end of the name/value, then activate this option again.";
		}
		InitCheatOption(cheatOptionSetComboBox, id, hotkey, hotkey_english, description, description_english, tooltip_chinese, tooltip_english);
	}

	private void CreateCheatOption(string id, string hotkey, string hotkey_english, string description, string description_english, string tooltip_chinese, string tooltip_english)
	{
		CheatOption cheat_option = new CheatOption();
		InitCheatOption(cheat_option, id, hotkey, hotkey_english, description, description_english, tooltip_chinese, tooltip_english);
	}

	private TooltipInfo SetupTooltipInfo(ref string tooltip_chinese, ref string tooltip_english)
	{
		TooltipInfo tooltipInfo = new TooltipInfo();
		if (tooltip_chinese.Contains("{important}") || tooltip_english.Contains("{important}"))
		{
			tooltipInfo.IsImportant = true;
			tooltip_chinese = tooltip_chinese.Replace("{important}", "");
			tooltip_english = tooltip_english.Replace("{important}", "");
		}
		if (tooltip_chinese.Contains("{updated}") || tooltip_english.Contains("{updated}"))
		{
			tooltipInfo.ShowUpdate = true;
			tooltip_chinese = tooltip_chinese.Replace("{updated}", "");
			tooltip_english = tooltip_english.Replace("{updated}", "");
		}
		if (tooltip_chinese.Contains("{update}") || tooltip_english.Contains("{update}"))
		{
			tooltipInfo.ShowUpdate = true;
			tooltip_chinese = tooltip_chinese.Replace("{update}", "");
			tooltip_english = tooltip_english.Replace("{update}", "");
		}
		return tooltipInfo;
	}

	private void InitCheatOption(CheatOptionBase cheat_option, string id, string hotkey, string hotkey_english, string description, string description_english, string tooltip_chinese, string tooltip_english)
	{
		TooltipInfo tooltipInfo = SetupTooltipInfo(ref tooltip_chinese, ref tooltip_english);
		cheat_option.ID = id;
		cheat_option.SetTooltipID(id);
		cheat_option.InitHotkeyText(UILanguage.CHS, hotkey);
		cheat_option.InitHotkeyText(UILanguage.CHT, Interop.ToTraditional(hotkey));
		cheat_option.InitHotkeyText(UILanguage.ENG, hotkey_english);
		cheat_option.InitOptionText(UILanguage.CHS, description);
		cheat_option.InitOptionText(UILanguage.CHT, Interop.ToTraditional(description));
		cheat_option.InitOptionText(UILanguage.ENG, description_english);
		cheat_option.InitToolTipText(UILanguage.CHS, tooltip_chinese);
		cheat_option.InitToolTipText(UILanguage.CHT, Interop.ToTraditional(tooltip_chinese));
		cheat_option.InitToolTipText(UILanguage.ENG, tooltip_english);
		cheat_option.Hotkey = cheat_option.GetHotkeyText();
		cheat_option.OptionName = cheat_option.GetOptionText();
		if (tooltipInfo.IsImportant)
		{
			cheat_option.SetTooltipBackgroundColor(CheatOptionToolTip.ImportantTooltipBackgroundColor);
		}
		else if (tooltipInfo.ShowUpdate)
		{
			cheat_option.SetTooltipMarkerColor(CheatOptionToolTip.UnreadTooltipMarkerColor);
		}
		cheat_option.Toggled = CheatOptionClicked;
		cheat_option.TabIndex = m_cheat_options_area.Children.Count;
		m_cheat_options_area.Children.Add(cheat_option);
	}

	private void CreateCheatOptionLabel(string label_chinese, string label_english)
	{
		CheatOptionLabel cheatOptionLabel = new CheatOptionLabel();
		string tooltip_chinese = string.Empty;
		string tooltip_english = string.Empty;
		label_chinese = label_chinese.Replace("<label>", "");
		label_english = label_english.Replace("<label>", "");
		int num = label_chinese.LastIndexOf("**");
		if (num > 0)
		{
			tooltip_chinese = label_chinese.Substring(num + 2).Trim();
			label_chinese = label_chinese.Remove(num).TrimEnd();
		}
		num = label_english.LastIndexOf("**");
		if (num > 0)
		{
			tooltip_english = label_english.Substring(num + 2).Trim();
			label_english = label_english.Remove(num).TrimEnd();
		}
		TooltipInfo tooltipInfo = SetupTooltipInfo(ref tooltip_chinese, ref tooltip_english);
		cheatOptionLabel.SetLabelText(UILanguage.CHS, label_chinese);
		cheatOptionLabel.SetLabelText(UILanguage.CHT, Interop.ToTraditional(label_chinese));
		cheatOptionLabel.SetLabelText(UILanguage.ENG, label_english);
		cheatOptionLabel.InitToolTipText(UILanguage.CHS, tooltip_chinese);
		cheatOptionLabel.InitToolTipText(UILanguage.CHT, Interop.ToTraditional(tooltip_chinese));
		cheatOptionLabel.InitToolTipText(UILanguage.ENG, tooltip_english);
		if (tooltipInfo.IsImportant)
		{
			cheatOptionLabel.SetTooltipBackgroundColor(CheatOptionToolTip.ImportantTooltipBackgroundColor);
		}
		else if (tooltipInfo.ShowUpdate)
		{
			cheatOptionLabel.SetTooltipMarkerColor(CheatOptionToolTip.UnreadTooltipMarkerColor);
		}
		m_cheat_options_area.Children.Add(cheatOptionLabel);
	}

	private void RefreshGUIText(UILanguage selected_language = UILanguage.Current)
	{
		if (selected_language == UILanguage.Current)
		{
			selected_language = UIText.SelectedLanguage;
		}
		m_label_title.Text = UIText.GameTitle[selected_language];
		m_label_title.ToolTip = m_label_title.Text;
		m_label_title.FontSize = 19.0;
		UpdateLayout();
		m_label_title.FontSize = ((m_label_title.ActualWidth > m_label_title.Width) ? 17 : 19);
		m_label_version_title.Text = UIText.VersionTitle[selected_language];
		m_label_target_processname.Text = TargetProcessName;
		m_label_processid.Text = UIText.Label_GameProcessID[UIText.SelectedLanguage] + (IsGameRunning ? ProcessID.ToString() : string.Empty);
		m_label_trainer_version.Text = UIText.Label_TrainerVersion[selected_language] + (IsUpdateAvailable ? TrainerBuildDate : UIText.Label_LatestVersion[selected_language]);
		m_label_check_for_update.Text = (IsUpdateAvailable ? UIText.Label_UpdateAvailable[selected_language] : UIText.Label_CheckForUpdate[selected_language]);
		if (IsUpdateAvailable)
		{
			m_label_check_for_update.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 190, 25));
		}
		Title = m_label_title.Text + " " + m_label_version_title.Text;
		m_label_trainer_settings.Text = UIText.Label_TrainerSettings[selected_language];
		m_setting_hotkey.ButtonText = UIText.Label_CustomizableHotkeys[selected_language];
		m_setting_hotkey_note.Text = UIText.Label_CustomizableHotkeys_Note[selected_language];
		m_setting_save_values.ButtonText = UIText.Label_SaveTrainerValues[selected_language];
		m_setting_save_values_note.Text = UIText.Label_SaveTrainerValues_Note[selected_language];
		m_setting_auto_enable.ButtonText = UIText.Label_AutoActivateOptions[selected_language];
		m_setting_auto_enable_note.Text = UIText.Label_AutoActivateOptions_Note[selected_language];
		m_setting_save_options.ButtonText = UIText.Label_SaveActiveOptions[selected_language];
		m_setting_save_options_note.Text = UIText.Label_SaveActiveOptions_Note[selected_language];
		m_setting_save_options.UpdateLanguage();
		edit_hotkey_overlay_message_title.Text = UIText.Label_EditHokeyOverlayTitle[selected_language];
		edit_hotkey_overlay_message_1.Text = UIText.Label_EditHokeyOverlayMessage_1[selected_language];
		edit_hotkey_overlay_message_2.Text = UIText.Label_EditHokeyOverlayMessage_2[selected_language];
		btn_launch_gamepass.Content = UIText.LaunchGamePassVersion[selected_language];
		btn_anticheat_bypass.Content = UIText.InstallAntiCheatBypass[selected_language];
	}

	private void RefreshCheatOptionText(UILanguage selected_language = UILanguage.Current)
	{
		if (selected_language == UILanguage.Current)
		{
			selected_language = UIText.SelectedLanguage;
		}
		foreach (UIElement child in m_cheat_options_area.Children)
		{
			if (child is CheatOptionBase cheatOptionBase)
			{
				cheatOptionBase.Hotkey = cheatOptionBase.GetHotkeyText(selected_language);
				cheatOptionBase.OptionName = cheatOptionBase.GetOptionText(selected_language);
				cheatOptionBase.SetToolTipText(cheatOptionBase.GetToolTipText());
				cheatOptionBase.SetToolTipFont((selected_language == UILanguage.ENG) ? StaticFonts.Arial : StaticFonts.Microsoft_YaHei);
				cheatOptionBase.FontSize = ((selected_language == UILanguage.ENG) ? 14 : 15);
				cheatOptionBase.UpdateLanguage();
			}
			else if (child is CheatOptionLabel cheatOptionLabel)
			{
				cheatOptionLabel.LabelText = cheatOptionLabel.GetLabelText(selected_language);
				cheatOptionLabel.FontSize = 15.0;
				cheatOptionLabel.SetToolTipText(cheatOptionLabel.GetToolTipText());
				cheatOptionLabel.SetToolTipFont((selected_language == UILanguage.ENG) ? StaticFonts.Arial : StaticFonts.Microsoft_YaHei);
			}
		}
	}

	private void ChangeLanguage(UILanguage selected_language)
	{
		UIText.SelectedLanguage = selected_language;
		m_label_hotkeys.Text = UIText.Label_Hotkeys[selected_language];
		m_label_options.Text = UIText.Label_Options[selected_language];
		m_label_game_processname.Text = UIText.Label_GameProcessName[selected_language];
		m_label_credit.Text = UIText.Label_Credit[selected_language];
		m_label_ads_by_3dm.Text = UIText.Label_AdsBy3DM[selected_language];
		m_label_flingtrainer_app.Text = UIText.Label_FLiNGTrainerApp[selected_language];
		m_label_contribute_reason.Text = UIText.Label_ContributeReason[selected_language];
		m_label_contribute.Text = UIText.Label_SupportAuthor[selected_language];
		m_label_request_trainers.Text = UIText.Label_TrainerRequest[selected_language];
		m_label_request_updates.Text = UIText.Label_UpdateRequest[selected_language];
		m_trainer_initialize_overlay.SetText(selected_language);
		RefreshGUIText();
		RefreshCheatOptionText();
	}

	private string StringInBetween(string source, string before, string after)
	{
		int num = source.IndexOf(before);
		if (num != -1)
		{
			int num2 = num + before.Length;
			int num3 = source.IndexOf(after, num2, StringComparison.Ordinal);
			if (num3 != -1)
			{
				return source.Substring(num2, num3 - num2);
			}
		}
		return string.Empty;
	}

	private void SendTrainerCommand(string command, string args)
	{
		ExecuteTrainerCommand?.Invoke(command, args);
	}

	private void CheatOptionClicked(CheatOptionClickedEventArgs args)
	{
		if (!IsGameRunning)
		{
			MessageBox.Show(UIText.GameNotDetectedError[UIText.SelectedLanguage], UIText.ErrorTitle[UIText.SelectedLanguage]);
		}
		else
		{
			SendTrainerCommand(args.ID, "");
		}
	}

	private void ForceDisconnect()
	{
		if (m_named_pipe == null)
		{
			return;
		}
		if (m_named_pipe.IsConnected)
		{
			Disconnect();
			return;
		}
		try
		{
			using (NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream("FLiNGTrainerNamedPipe_" + Process.GetCurrentProcess().Id))
			{
				namedPipeClientStream.Connect(1000);
			}
			Disconnect();
		}
		catch
		{
		}
	}

	private void CheckTrainerConnection()
	{
		for (int i = 0; i < 20; i++)
		{
			if (UIText.SelectedLanguage != UILanguage.NONE)
			{
				break;
			}
			Thread.Sleep(100);
		}
		if (UIText.SelectedLanguage == UILanguage.NONE)
		{
			ForceDisconnect();
			Close();
		}
	}

	private void TriggerAutoActivateOptions()
	{
		if (!HaveSettings || !trainer_settings.auto_activate_options)
		{
			return;
		}
		foreach (CheatOptionBase allOption in GetAllOptions())
		{
			try
			{
				if (!trainer_settings.options.ContainsKey(allOption.ID))
				{
					trainer_settings.options.Add(allOption.ID, new CheatOptionSettings());
				}
				if (trainer_settings.options[allOption.ID].auto_activate)
				{
					CheatOptionClicked(new CheatOptionClickedEventArgs(allOption.ID));
				}
			}
			catch
			{
			}
		}
	}

	private void ChangeOptionHotkey(CheatOptionBase option, int hotkey, int modifier)
	{
		if (hotkey == 0)
		{
			return;
		}
		string hotkeyString = HotkeyEditor.GetHotkeyString(hotkey, modifier);
		if (hotkeyString.Length > 0)
		{
			option.InitHotkeyText(UILanguage.CHS, hotkeyString.Replace("Num ", "数字键 "));
			option.InitHotkeyText(UILanguage.CHT, hotkeyString.Replace("Num ", "數字鍵 "));
			option.InitHotkeyText(UILanguage.ENG, hotkeyString);
			option.Hotkey = option.GetHotkeyText(UIText.SelectedLanguage);
			if (!trainer_settings.options.ContainsKey(option.ID))
			{
				trainer_settings.options.Add(option.ID, new CheatOptionSettings());
			}
			trainer_settings.options[option.ID].hotkey_value = hotkey;
			trainer_settings.options[option.ID].hotkey_modifier = modifier;
			trainer_settings.Save();
			string args = option.ID + ":" + ((modifier != 0) ? (modifier + "+" + hotkey) : hotkey.ToString());
			SendTrainerCommand("{CMD}_ChangeHotkey", args);
		}
	}

	private void ApplySavedSettings()
	{
		if (SettingsApplied || !HaveSettings)
		{
			return;
		}
		Dispatcher.Invoke(() =>
		{
			List<CheatOptionBase> allOptions = GetAllOptions();
			if (allOptions.Count != 0)
			{
				foreach (CheatOptionBase item in allOptions)
				{
					if (!trainer_settings.options.ContainsKey(item.ID))
					{
						trainer_settings.options.Add(item.ID, new CheatOptionSettings());
					}
					CheatOptionSettings cheatOptionSettings = trainer_settings.options[item.ID];
					if (trainer_settings.save_trainer_values)
					{
						string input_value = cheatOptionSettings.input_value;
						if (input_value.Length > 0 && input_value != "0")
						{
							item.SetInputValue(input_value);
						}
					}
					if (trainer_settings.customizable_hotkeys)
					{
						ChangeOptionHotkey(item, cheatOptionSettings.hotkey_value, cheatOptionSettings.hotkey_modifier);
					}
				}
				SettingsApplied = true;
			}
		});
	}

	private void SetHaveSettings(bool value)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				HaveSettings = value;
				if (HaveSettings)
				{
					GlobalVars.profiles_path = GlobalVars.app_settings_path + "\\Profiles\\" + app_settings.user_id;
					Utils.TryCreateDirectoryIfNotExists(GlobalVars.profiles_path);
					if (TrainerID.Length > 0)
					{
						if (File.Exists(GlobalVars.profiles_path + "\\" + TrainerID))
						{
							trainer_settings = TrainerSettings.Deserialize(Utils.ReadCompressedFile(GlobalVars.profiles_path + "\\" + TrainerID));
						}
						else
						{
							trainer_settings.customizable_hotkeys = app_settings.customizable_hotkeys;
							trainer_settings.save_trainer_values = app_settings.save_trainer_values;
							trainer_settings.auto_activate_options = app_settings.auto_activate_options;
						}
						trainer_settings.id = TrainerID;
						m_setting_hotkey.IsOn = trainer_settings.customizable_hotkeys;
						m_setting_auto_enable.IsOn = trainer_settings.auto_activate_options;
						m_setting_save_values.IsOn = trainer_settings.save_trainer_values;
						ApplySavedSettings();
					}
				}
			}
			catch
			{
			}
		});
	}

	private void CheckSettings()
	{
		if (HaveSettings || !File.Exists(GlobalVars.app_setting_file_path))
		{
			return;
		}
		try
		{
			app_settings = AppSettings.Deserialize(File.ReadAllText(GlobalVars.app_setting_file_path));
		}
		catch
		{
		}
		if (app_settings.user_id != null && app_settings.user_id.Length > 1)
		{
			try
			{
				IntPtr intPtr = TrMemoryMappedFile.OpenFileMapping(TrMemoryMappedFile.FileMapAccess.FileMapWrite | TrMemoryMappedFile.FileMapAccess.FileMapRead, bInheritHandle: false, "FLiNGTrainer_App_Instance_M");
				if (intPtr != IntPtr.Zero)
				{
					IntPtr intPtr2 = TrMemoryMappedFile.MapViewOfFile(intPtr, TrMemoryMappedFile.FileMapAccess.FileMapWrite | TrMemoryMappedFile.FileMapAccess.FileMapRead, 0u, 0u, 4096u);
					if (intPtr2 != IntPtr.Zero)
					{
						byte[] array = new byte[256];
						byte[] array2 = new byte[256];
						Marshal.Copy(new IntPtr(intPtr2.ToInt64() + 256), array, 0, array.Length);
						Marshal.Copy(new IntPtr(intPtr2.ToInt64() + 512), array2, 0, array2.Length);
						string text = Encoding.UTF8.GetString(array).TrimEnd(default(char));
						string text2 = Encoding.UTF8.GetString(array2).TrimEnd(default(char));
						if (Utils.HashString(text + "=>" + app_settings.user_id) == text2)
						{
							SetHaveSettings(value: true);
						}
						TrMemoryMappedFile.UnmapViewOfFile(intPtr2);
					}
					TrMemoryMappedFile.CloseHandle(intPtr);
				}
			}
			catch
			{
			}
		}
		if (HaveSettings || app_settings.saved_user_name.Length == 0 || app_settings.saved_password.Length == 0)
		{
			return;
		}
		new Thread(() =>
		{
			Dictionary<string, string> content = new Dictionary<string, string>
			{
				{ "user_name", app_settings.saved_user_name },
				{ "password", app_settings.saved_password }
			};
			LoginResult loginResult = LoginResult.Deserialize(Utils.PostRequest("https://flingtrainer.com/cn/community/api/v2/app-login.php", content));
			if (loginResult.status.Contains("login-ok") && loginResult.user_id.Length > 1)
			{
				app_settings.user_id = loginResult.user_id;
				SetHaveSettings(value: true);
				Dispatcher.Invoke(() =>
				{
					m_bottom_panel_chinese.Visibility = Visibility.Collapsed;
					m_bottom_panel_english.Visibility = Visibility.Collapsed;
					m_bottom_panel_v2.Visibility = Visibility.Visible;
				});
			}
		}).Start();
	}

	private bool IsVersionGreater(string lhs, string rhs)
	{
		string[] array = lhs.Split('.');
		string[] array2 = rhs.Split('.');
		if (array.Length == 0 || array2.Length == 0)
		{
			return false;
		}
		int num = ((array.Length >= array2.Length) ? array.Length : array2.Length);
		List<int> list = Enumerable.Repeat(0, num).ToList();
		List<int> list2 = Enumerable.Repeat(0, num).ToList();
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list[i] = result;
			}
		}
		for (int j = 0; j < array2.Length; j++)
		{
			if (int.TryParse(array2[j], out var result2))
			{
				list2[j] = result2;
			}
		}
		for (int k = 0; k < num; k++)
		{
			if (list[k] > list2[k])
			{
				return true;
			}
			if (list[k] < list2[k])
			{
				return false;
			}
		}
		return false;
	}

	private void CheckForTrainerUpdate(string trainer_version, string update_url)
	{
		Thread.Sleep(2000);
		string text = Utils.DownloadString(update_url).Replace("\"", "");
		if (text.StartsWith("1.0"))
		{
			bool has_update = IsVersionGreater(text, trainer_version);
			Dispatcher.Invoke(() =>
			{
				SetTrainerUpdateStatus(has_update);
			});
		}
		else if (trainer_version == "1.0.0.0")
		{
			Dispatcher.Invoke(() =>
			{
				SetTrainerUpdateStatus(update_avalable: false);
			});
		}
	}

	public void SyncComboBoxGroupItems(CheatOptionSetComboBox group_owner, CheatOptionSetComboBox group_member)
	{
		group_member.ClearComboBoxItems();
		foreach (object item in (IEnumerable)group_owner.m_combobox.m_box.Items)
		{
			group_member.AddComboBoxItem(item);
		}
		group_member.m_combobox.m_box.Text = group_owner.m_combobox.m_box.Text;
	}

	public void SyncComboBoxGroupItems(CheatOptionSetComboBox group_owner)
	{
		string groupName = group_owner.GroupName;
		foreach (CheatOptionBase allOption in GetAllOptions())
		{
			if (allOption is CheatOptionSetComboBox cheatOptionSetComboBox && cheatOptionSetComboBox != group_owner && cheatOptionSetComboBox.GroupName == groupName)
			{
				SyncComboBoxGroupItems(group_owner, cheatOptionSetComboBox);
			}
		}
	}

	public void SetComboBoxGroupOwner(string group_name, CheatOptionSetComboBox group_owner)
	{
		group_owner.GroupName = group_name;
		group_owner.IsGroupOwner = true;
		foreach (CheatOptionBase allOption in GetAllOptions())
		{
			if (allOption is CheatOptionSetComboBox cheatOptionSetComboBox && cheatOptionSetComboBox != group_owner && cheatOptionSetComboBox.GroupName == group_name)
			{
				cheatOptionSetComboBox.IsGroupOwner = false;
			}
		}
	}

	public bool IsComboBoxGroupExists(string group_name)
	{
		foreach (CheatOptionBase allOption in GetAllOptions())
		{
			if (allOption is CheatOptionSetComboBox cheatOptionSetComboBox && cheatOptionSetComboBox.GroupName == group_name)
			{
				return true;
			}
		}
		return false;
	}

	private void SetupCheckedNotes()
	{
		string checkedNoteFilePath = GetCheckedNoteFilePath();
		if (!File.Exists(checkedNoteFilePath))
		{
			return;
		}
		try
		{
			CheatOptionToolTip.CheckedHashes = File.ReadAllLines(checkedNoteFilePath).ToList();
		}
		catch
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
