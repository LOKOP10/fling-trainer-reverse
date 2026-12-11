using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CustomTextBox : UserControl, IComponentConnector
{
	public bool NumbersOnly = true;

	public bool IntegersOnly = true;

	public string Text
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

	public CustomTextBox()
	{
		InitializeComponent();
	}

	public void SetEnable(bool enable)
	{
		IsEnabled = enable;
		m_textbox.Foreground = (enable ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 128, 0)) : new SolidColorBrush(Color.FromRgb(140, 140, 140)));
	}

	private void m_textbox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (!NumbersOnly)
		{
			return;
		}
		long result;
		if (e.Text == "-")
		{
			if (!m_textbox.Text.Contains("-"))
			{
				m_textbox.Text = "-" + m_textbox.Text;
				m_textbox.CaretIndex = m_textbox.Text.Length;
			}
			e.Handled = true;
		}
		else if (e.Text == ".")
		{
			if (IntegersOnly || m_textbox.Text.Contains("."))
			{
				e.Handled = true;
			}
		}
		else if (!long.TryParse(e.Text, out result))
		{
			e.Handled = true;
		}
		else if (m_textbox.Text.Contains("-") && m_textbox.CaretIndex <= m_textbox.Text.IndexOf("-"))
		{
			e.Handled = true;
		}
	}

	private void UserControl_GotFocus(object sender, RoutedEventArgs e)
	{
		m_textbox.Focus();
		Keyboard.Focus(m_textbox);
	}

	public void SetCaretIndexToEnd()
	{
		try
		{
			m_textbox.CaretIndex = m_textbox.Text.Length;
		}
		catch
		{
		}
	}
}
