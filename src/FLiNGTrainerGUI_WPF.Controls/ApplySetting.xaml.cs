using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class ApplySetting : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ButtonTextProperty = DependencyProperty.Register("ButtonText", typeof(string), typeof(ApplySetting), new PropertyMetadata(null));

	public string ButtonText
	{
		get
		{
			return (string)GetValue(ButtonTextProperty);
		}
		set
		{
			SetValue(ButtonTextProperty, value);
		}
	}

	public event EventHandler SettingChecked;

	public ApplySetting()
	{
		InitializeComponent();
		DataContext = this;
	}

	private void m_label_name_MouseDown(object sender, MouseButtonEventArgs e)
	{
		m_toggle_button.IsChecked = true;
		e.Handled = true;
	}

	public void UpdateLanguage(UILanguage language = UILanguage.Current)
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

	private void m_toggle_button_Checked(object sender, RoutedEventArgs e)
	{
		if (SettingChecked != null)
		{
			SettingChecked(this, new EventArgs());
		}
		if (m_toggle_button.IsChecked != true)
		{
			return;
		}
		new Thread(() =>
		{
			Thread.Sleep(250);
			Dispatcher.Invoke(() =>
			{
				m_toggle_button.IsChecked = false;
			});
		}).Start();
	}
}
