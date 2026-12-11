using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class TextButton : TextBlock, IComponentConnector
{
	private bool left_mouse_down;

	public event MouseButtonEventHandler MouseLeftButtonClicked;

	public TextButton()
	{
		InitializeComponent();
	}

	private void TextBlock_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		left_mouse_down = true;
		e.Handled = true;
	}

	private void TextBlock_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (left_mouse_down && MouseLeftButtonClicked != null)
		{
			MouseLeftButtonClicked(this, e);
		}
		left_mouse_down = false;
		e.Handled = true;
	}
}
