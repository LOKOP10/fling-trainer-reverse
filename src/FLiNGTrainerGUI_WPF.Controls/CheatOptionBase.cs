using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FLiNGTrainerGUI_WPF.Controls;

public class CheatOptionBase : UserControl
{
	public delegate void CheatOptionClickedEvent(CheatOptionClickedEventArgs args);

	public string ID = string.Empty;

	protected Dictionary<UILanguage, string> m_hotkey_texts = new Dictionary<UILanguage, string>();

	protected Dictionary<UILanguage, string> m_option_texts = new Dictionary<UILanguage, string>();

	protected Dictionary<UILanguage, string> m_tooltip_texts = new Dictionary<UILanguage, string>();

	public CheatOptionClickedEvent Toggled;

	public bool OptionEnabled;

	public virtual string Hotkey { get; set; }

	public virtual string OptionName { get; set; }

	protected CheatOptionBase()
	{
		FontFamily = new FontFamily("Microsoft YaHei");
		FontSize = 15.0;
		m_hotkey_texts[UILanguage.CHS] = "快捷键";
		m_hotkey_texts[UILanguage.CHT] = "快捷鍵";
		m_hotkey_texts[UILanguage.ENG] = "HOTKEY";
		m_option_texts[UILanguage.CHS] = "功能说明";
		m_option_texts[UILanguage.CHT] = "功能說明";
		m_option_texts[UILanguage.ENG] = "OPTION NAME";
	}

	public virtual void UpdateLanguage(UILanguage language = UILanguage.Current)
	{
	}

	public virtual string GetHotkeyText(UILanguage language = UILanguage.Current)
	{
		if (language == UILanguage.Current)
		{
			language = UIText.SelectedLanguage;
		}
		if (!m_hotkey_texts.TryGetValue(language, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public virtual string GetOptionText(UILanguage language = UILanguage.Current)
	{
		if (language == UILanguage.Current)
		{
			language = UIText.SelectedLanguage;
		}
		if (!m_option_texts.TryGetValue(language, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public virtual string GetToolTipText(UILanguage language = UILanguage.Current)
	{
		if (language == UILanguage.Current)
		{
			language = UIText.SelectedLanguage;
		}
		if (!m_tooltip_texts.TryGetValue(language, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public virtual void InitHotkeyText(UILanguage language, string text)
	{
		m_hotkey_texts[language] = text;
	}

	public virtual void InitOptionText(UILanguage language, string text)
	{
		m_option_texts[language] = text;
	}

	public virtual void InitToolTipText(UILanguage language, string text)
	{
		m_tooltip_texts[language] = text;
	}

	public virtual void SetTooltipID(string id)
	{
	}

	public virtual void SetToolTipText(string text)
	{
	}

	public virtual void SetToolTipFont(FontFamily font, double size = 15.0)
	{
	}

	public virtual void SetTooltipBackgroundColor(Color backgroundColor)
	{
	}

	public virtual void SetTooltipMarkerColor(Color markerColor)
	{
	}

	public virtual string GetInputValue()
	{
		return "0";
	}

	public virtual void SetInputValue(string value)
	{
	}

	public virtual void SetOptionState(bool enabled)
	{
		OptionEnabled = enabled;
		if (Parent is FrameworkElement frameworkElement && MainWindow.Instance != null && MainWindow.Instance.edit_hotkey_overlay.Visibility != Visibility.Visible)
		{
			frameworkElement.Focus();
		}
	}

	public virtual void OnToggleCheat()
	{
		Toggled?.Invoke(new CheatOptionClickedEventArgs(ID));
	}
}
