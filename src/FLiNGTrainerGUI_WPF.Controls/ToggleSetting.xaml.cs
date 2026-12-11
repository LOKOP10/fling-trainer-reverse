using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class ToggleSetting : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ButtonTextProperty = DependencyProperty.Register("ButtonText", typeof(string), typeof(ToggleSetting), new PropertyMetadata(null));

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

	public bool IsOn
	{
		get
		{
			return m_toggle_button.IsChecked.Value;
		}
		set
		{
			m_toggle_button.IsChecked = value;
		}
	}

	public event EventHandler SettingChanged;

	public ToggleSetting()
	{
		InitializeComponent();
		DataContext = this;
	}

	private void m_label_name_MouseDown(object sender, MouseButtonEventArgs e)
	{
		m_toggle_button.IsChecked = !m_toggle_button.IsChecked;
		e.Handled = true;
	}

	private void OnCheckChange(object sender, RoutedEventArgs e)
	{
		if (SettingChanged != null)
		{
			SettingChanged(this, new EventArgs());
		}
	}
}
