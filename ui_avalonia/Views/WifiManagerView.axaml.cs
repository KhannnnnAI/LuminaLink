using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ui_avalonia.Views
{
    public partial class WifiManagerView : UserControl
    {
        public WifiManagerView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
