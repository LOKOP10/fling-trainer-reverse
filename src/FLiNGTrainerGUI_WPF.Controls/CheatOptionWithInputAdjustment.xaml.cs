using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CheatOptionWithInputAdjustment : CheatOptionBase, IComponentConnector
{
	public bool NumbersOnly
	{
		get
		{
			return m_input.NumbersOnly;
		}
		set
		{
			m_input.NumbersOnly = value;
		}
	}

	public bool IntegersOnly
	{
		get
		{
			return m_input.IntegersOnly;
		}
		set
		{
			m_input.IntegersOnly = value;
		}
	}

	public double MinimumValue
	{
		get
		{
			return m_input.MinimumValue;
		}
		set
		{
			m_input.MinimumValue = value;
		}
	}

	public double MaximumValue
	{
		get
		{
			return m_input.MaximumValue;
		}
		set
		{
			m_input.MaximumValue = value;
		}
	}

	public double Stepping
	{
		get
		{
			return m_input.Stepping;
		}
		set
		{
			m_input.Stepping = value;
		}
	}

	public double Value
	{
		get
		{
			return m_input.Value;
		}
		set
		{
			m_input.Text = value.ToString((Math.Truncate(Stepping) == Stepping) ? "0" : "0.0", CultureInfo.InvariantCulture);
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

	public CheatOptionWithInputAdjustment()
	{
		InitializeComponent();
	}

	public override string GetInputValue()
	{
		return m_input.Text;
	}

	public override void SetInputValue(string value)
	{
		m_input.Text = value;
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

	public override void SetOptionState(bool enabled)
	{
		base.SetOptionState(enabled);
		if (m_toggle_button.IsChecked.Value != enabled)
		{
			m_toggle_button.IsChecked = enabled;
		}
		m_input.SetEnable(!enabled);
	}

	private void m_toggle_button_Click(object sender, RoutedEventArgs e)
	{
		m_toggle_button.IsChecked = false;
		OnToggleCheat();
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
