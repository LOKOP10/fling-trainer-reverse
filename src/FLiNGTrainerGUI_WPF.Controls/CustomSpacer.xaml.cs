using System.Windows.Controls;
using System.Windows.Markup;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CustomSpacer : UserControl, IComponentConnector
{
	public bool SplitColumn;

	public CustomSpacer()
	{
		InitializeComponent();
	}

	public CustomSpacer(bool split_column)
	{
		SplitColumn = split_column;
		InitializeComponent();
	}
}
