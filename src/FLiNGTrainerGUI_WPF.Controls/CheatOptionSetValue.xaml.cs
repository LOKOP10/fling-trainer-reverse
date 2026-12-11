using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CheatOptionSetValue : CheatOptionBase, IComponentConnector
{
	public bool NumbersOnly
	{
		get
		{
			return m_textbox.NumbersOnly;
		}
		set
		{
			m_textbox.NumbersOnly = value;
		}
	}

	public bool IntegersOnly
	{
		get
		{
			return m_textbox.IntegersOnly;
		}
		set
		{
			m_textbox.IntegersOnly = value;
		}
	}

	public string Value
	{
		get
		{
			return m_textbox.Text;
		}
		set
		{
			m_textbox.Text = value;
		}
	}

	public override string Hotkey
	{
		get
		{
			return m_label_hotkey.Text;
		}
		set
		{
			m_label_hotkey.Text = value;
		}
	}

	public override string OptionName
	{
		get
		{
			return m_label_option_name.Text;
		}
		set
		{
			m_label_option_name.Text = value;
		}
	}

	public CheatOptionSetValue()
	{
		InitializeComponent();
	}

	public override void UpdateLanguage(UILanguage language = UILanguage.Current)
	{
		if (language == UILanguage.Current)
		{
			language = UIText.SelectedLanguage;
		}
		if (m_toggle_button.Template.FindName("_label_apply", m_toggle_button) is TextBlock textBlock)
		{
			textBlock.FontSize = ((language == UILanguage.ENG) ? 9 : 11);
			textBlock.Text = UIText.Text_Apply[language];
		}
	}

	public override string GetInputValue()
	{
		return m_textbox.Text;
	}

	public override void SetInputValue(string value)
	{
		m_textbox.Text = value;
	}

	public void ShowTextBox(bool show)
	{
		m_textbox.Visibility = ((!show) ? Visibility.Collapsed : Visibility.Visible);
	}

	public override void SetOptionState(bool enabled)
	{
		base.SetOptionState(enabled);
		if (enabled)
		{
			m_toggle_button.IsChecked = true;
			new Thread(() =>
			{
				Thread.Sleep(250);
				Dispatcher.Invoke(() =>
				{
					m_toggle_button.IsChecked = false;
				});
			}).Start();
		}
		else
		{
			m_toggle_button.IsChecked = false;
		}
	}

	public override void SetToolTipText(string text)
	{
		m_tooltip.SetText(text);
	}

	public override void SetToolTipFont(FontFamily font, double size = 15.0)
	{
		m_tooltip.m_tooltip.FontFamily = font;
		m_tooltip.m_tooltip.FontSize = size;
	}

	public override void SetTooltipBackgroundColor(Color backgroundColor)
	{
		m_tooltip.SetBackgroundColor(backgroundColor);
	}

	public override void SetTooltipMarkerColor(Color markerColor)
	{
		m_tooltip.SetMarkerColor(markerColor);
	}

	public override void SetTooltipID(string id)
	{
		m_tooltip.SetTooltipID(id);
	}

	private void m_toggle_button_Click(object sender, RoutedEventArgs e)
	{
		m_toggle_button.IsChecked = false;
		OnToggleCheat();
	}

	private void CheatOptionBase_Loaded(object sender, RoutedEventArgs e)
	{
		UpdateLanguage();
	}

	private void m_label_hotkey_MouseEnter(object sender, MouseEventArgs e)
	{
		Cursor = (MainWindow.trainer_settings.customizable_hotkeys ? Cursors.Hand : Cursors.Arrow);
	}

	private void m_label_hotkey_MouseLeave(object sender, MouseEventArgs e)
	{
		Cursor = Cursors.Arrow;
	}

	private void m_label_hotkey_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (MainWindow.trainer_settings.customizable_hotkeys && MainWindow.Instance != null)
		{
			MainWindow.Instance.BeginEditHotkey(ID);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
