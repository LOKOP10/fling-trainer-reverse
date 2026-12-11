using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CheatOptionToolTip : UserControl, IComponentConnector
{
	public static List<string> CheckedHashes = new List<string>();

	public static Color ImportantTooltipBackgroundColor = Color.FromRgb(218, 44, 67);

	public static Color UnreadTooltipMarkerColor = Color.FromRgb(byte.MaxValue, byte.MaxValue, 100);

	public static Color DefaultTooltipMarkerColor = Color.FromRgb(200, 200, 200);

	public static bool GlobalUseUnreadTooltipColor = true;

	private bool UseUnreadTooltipColor;

	private bool Important;

	private string ID = string.Empty;

	private string CurrentHash = string.Empty;

	private Color CurrentMarkerColor = DefaultTooltipMarkerColor;

	public CheatOptionToolTip()
	{
		InitializeComponent();
		Visibility = Visibility.Collapsed;
	}

	public void SetText(string tooltip_text)
	{
		if (tooltip_text.Trim().Length > 1)
		{
			m_tooltip.ToolTip = tooltip_text.Replace("\\n", "\n");
			Visibility = Visibility.Visible;
			if (GlobalUseUnreadTooltipColor && UseUnreadTooltipColor && !Important)
			{
				CurrentHash = Utils.HashString(ID + "|" + tooltip_text);
				SetMarkerColor(CheckedHashes.Contains(CurrentHash) ? DefaultTooltipMarkerColor : UnreadTooltipMarkerColor);
			}
		}
		else
		{
			Visibility = Visibility.Collapsed;
		}
	}

	public void SetTooltipID(string id)
	{
		ID = id;
	}

	public void SetBackgroundColor(Color color)
	{
		m_tooltip.ApplyTemplate();
		if (m_tooltip.Template.FindName("_background", m_tooltip) is Path path)
		{
			path.Fill = new SolidColorBrush(color);
		}
		Important = color == ImportantTooltipBackgroundColor;
	}

	public void SetMarkerColor(Color color)
	{
		m_tooltip.ApplyTemplate();
		if (m_tooltip.Template.FindName("_mark", m_tooltip) is Grid grid)
		{
			grid.Background = new SolidColorBrush(color);
		}
		if (color == UnreadTooltipMarkerColor)
		{
			UseUnreadTooltipColor = true;
		}
		CurrentMarkerColor = color;
	}

	private void UserControl_MouseDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void m_tooltip_ToolTipOpening(object sender, ToolTipEventArgs e)
	{
		if (CurrentMarkerColor == UnreadTooltipMarkerColor)
		{
			SetMarkerColor(DefaultTooltipMarkerColor);
			if (!CheckedHashes.Contains(CurrentHash))
			{
				CheckedHashes.Add(CurrentHash);
			}
		}
	}
}
