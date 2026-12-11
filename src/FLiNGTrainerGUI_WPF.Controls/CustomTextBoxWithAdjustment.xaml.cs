using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CustomTextBoxWithAdjustment : UserControl, IComponentConnector
{
	public enum Direction
	{
		LEFT,
		RIGHT,
		NONE
	}

	private DispatcherTimer m_repeat_timer = new DispatcherTimer();

	public bool NumbersOnly = true;

	public bool IntegersOnly;

	public bool IsArrowDown;

	public double Stepping = 0.1;

	public double MinimumValue;

	public double MaximumValue = 100.0;

	public Direction PressingDirection = Direction.NONE;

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

	public double Value
	{
		get
		{
			double result = 0.0;
			if (double.TryParse(Text, out result))
			{
				return result;
			}
			return 0.0;
		}
	}

	public CustomTextBoxWithAdjustment()
	{
		InitializeComponent();
		m_repeat_timer.Interval = TimeSpan.FromMilliseconds(500.0);
		m_repeat_timer.Tick += m_repeat_timer_Tick;
		m_repeat_timer.IsEnabled = false;
	}

	public void SetEnable(bool enable)
	{
		IsEnabled = enable;
		m_textbox.Foreground = (enable ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 128, 0)) : new SolidColorBrush(Color.FromRgb(140, 140, 140)));
	}

	public bool GetEnabled()
	{
		return m_textbox.IsEnabled;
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

	private void AdjustValue()
	{
		if (PressingDirection == Direction.NONE || !m_textbox.IsEnabled)
		{
			m_repeat_timer.IsEnabled = false;
			PressingDirection = Direction.NONE;
			return;
		}
		string text = "0";
		double num = Value;
		if (PressingDirection == Direction.LEFT)
		{
			num -= Stepping;
		}
		else if (PressingDirection == Direction.RIGHT)
		{
			num += Stepping;
		}
		if (num < MinimumValue)
		{
			num = MinimumValue;
		}
		else if (num > MaximumValue)
		{
			num = MaximumValue;
		}
		if (Stepping >= 0.1 && Stepping < 1.0)
		{
			text = "0.0";
		}
		else if (Stepping >= 0.01 && Stepping < 0.1)
		{
			text = "0.00";
		}
		Text = num.ToString(text, CultureInfo.InvariantCulture);
	}

	private void m_left_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (m_textbox.IsEnabled)
		{
			PressingDirection = Direction.LEFT;
			AdjustValue();
			m_repeat_timer.Interval = TimeSpan.FromMilliseconds(500.0);
			m_repeat_timer.IsEnabled = true;
			e.Handled = true;
		}
	}

	private void m_right_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (m_textbox.IsEnabled)
		{
			PressingDirection = Direction.RIGHT;
			AdjustValue();
			m_repeat_timer.Interval = TimeSpan.FromMilliseconds(500.0);
			m_repeat_timer.IsEnabled = true;
			e.Handled = true;
		}
	}

	private void m_arrow_MouseLeave(object sender, MouseEventArgs e)
	{
		m_repeat_timer.IsEnabled = false;
	}

	private void m_arrow_MouseUp(object sender, MouseButtonEventArgs e)
	{
		m_repeat_timer.IsEnabled = false;
	}

	private void m_repeat_timer_Tick(object sender, EventArgs e)
	{
		m_repeat_timer.Interval = TimeSpan.FromMilliseconds(100.0);
		AdjustValue();
	}

	private void m_textbox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (!NumbersOnly)
		{
			return;
		}
		TextBox textBox = (TextBox)sender;
		if (textBox.Text.Contains("-"))
		{
			if (MinimumValue > 0.0)
			{
				textBox.Text = textBox.Text.Replace("-", "");
			}
			else
			{
				int num = textBox.Text.IndexOf('-');
				int num2 = textBox.Text.LastIndexOf('-');
				if (num != num2)
				{
					textBox.Text = textBox.Text.Substring(0, num2);
				}
			}
		}
		double result = 0.0;
		if (double.TryParse(textBox.Text, out result) && (result != 0.0 || IntegersOnly))
		{
			string text = ((Math.Truncate(Stepping) == Stepping) ? "0" : "0.0");
			if (result < MinimumValue)
			{
				result = MinimumValue;
				textBox.Text = result.ToString(text, CultureInfo.InvariantCulture);
			}
			else if (result > MaximumValue)
			{
				result = MaximumValue;
				textBox.Text = result.ToString(text, CultureInfo.InvariantCulture);
			}
		}
	}
}
