using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class InitializingOverlay : UserControl, IComponentConnector
{
	protected Dictionary<UILanguage, string> m_message_text = new Dictionary<UILanguage, string>();

	protected Dictionary<UILanguage, string> m_custom_message_text = new Dictionary<UILanguage, string>();

	public InitializingOverlay()
	{
		m_message_text[UILanguage.CHS] = "正在初始化修改器...";
		m_message_text[UILanguage.CHT] = "正在初始化修改器...";
		m_message_text[UILanguage.ENG] = "Initializing Trainer...";
		m_custom_message_text[UILanguage.CHS] = "";
		m_custom_message_text[UILanguage.CHT] = "";
		m_custom_message_text[UILanguage.ENG] = "";
		InitializeComponent();
	}

	public void SetText(UILanguage language)
	{
		m_message.Text = m_message_text[language];
		m_custom_message.Text = m_custom_message_text[language];
		m_custom_message.Visibility = ((m_custom_message_text[language].Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	public void SetCustomMessage(string message_chs, string message_cht, string message_eng)
	{
		if (message_chs.StartsWith("{<}"))
		{
			message_chs = message_chs.Substring(3);
			m_custom_message.TextAlignment = TextAlignment.Left;
		}
		else
		{
			m_custom_message.TextAlignment = TextAlignment.Center;
		}
		if (message_cht.Trim().Length == 0)
		{
			message_cht = Interop.ToTraditional(message_chs);
		}
		m_custom_message_text[UILanguage.CHS] = message_chs;
		m_custom_message_text[UILanguage.CHT] = message_cht;
		m_custom_message_text[UILanguage.ENG] = message_eng;
		SetText(UIText.SelectedLanguage);
	}
}
