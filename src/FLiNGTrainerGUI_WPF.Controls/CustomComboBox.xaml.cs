using System.Windows.Controls;
using System.Windows.Markup;

namespace FLiNGTrainerGUI_WPF.Controls;

public partial class CustomComboBox : UserControl, IComponentConnector
{
	public string SelectedText
	{
		get
		{
			return m_box.Text;
		}
		set
		{
			m_box.Text = value;
		}
	}

	public CustomComboBox()
	{
		InitializeComponent();
	}

	public void SetEnable(bool enable)
	{
		IsEnabled = enable;
	}
}
