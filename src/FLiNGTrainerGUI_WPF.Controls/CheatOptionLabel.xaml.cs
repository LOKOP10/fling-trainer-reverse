using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CheatOptionLabel : UserControl, IComponentConnector
{
	protected Dictionary<UILanguage, string> m_label_texts = new Dictionary<UILanguage, string>();

	protected Dictionary<UILanguage, string> m_tooltip_texts = new Dictionary<UILanguage, string>();

	public string LabelText
	{
		get
		{
			return m_label.Text;
		}
		set
		{
			m_label.Text = value;
		}
	}

	public CheatOptionLabel()
	{
		m_label_texts[UILanguage.CHS] = ".";
		m_label_texts[UILanguage.CHT] = ".";
		m_label_texts[UILanguage.ENG] = ".";
		InitializeComponent();
	}

	public void SetLabelText(UILanguage language, string text)
	{
		m_label_texts[language] = text;
	}

	public string GetLabelText(UILanguage language = UILanguage.Current)
	{
		if (language == UILanguage.Current)
		{
			language = UIText.SelectedLanguage;
		}
		if (!m_label_texts.ContainsKey(language))
		{
			return string.Empty;
		}
		return m_label_texts[language];
	}

	public void InitToolTipText(UILanguage language, string text)
	{
		m_tooltip_texts[language] = text;
	}

	public void SetToolTipText(string text)
	{
		m_tooltip.SetText(text);
	}

	public void SetToolTipFont(FontFamily font, double size = 15.0)
	{
		m_tooltip.m_tooltip.FontFamily = font;
		m_tooltip.m_tooltip.FontSize = size;
	}

	public void SetTooltipBackgroundColor(Color backgroundColor)
	{
		m_tooltip.SetBackgroundColor(backgroundColor);
	}

	public void SetTooltipMarkerColor(Color markerColor)
	{
		m_tooltip.SetMarkerColor(markerColor);
	}

	public void SetTooltipID(string id)
	{
		m_tooltip.SetTooltipID(id);
	}

	public virtual string GetToolTipText(UILanguage language = UILanguage.Current)
	{
		if (language == UILanguage.Current)
		{
			language = UIText.SelectedLanguage;
		}
		if (!m_tooltip_texts.ContainsKey(language))
		{
			return string.Empty;
		}
		return m_tooltip_texts[language];
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
