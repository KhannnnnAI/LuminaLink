using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ui_avalonia.Views
{
    public partial class RouterManagerView : UserControl
    {
        private TextBox? _consoleTextBox;
        private ScrollViewer? _terminalScrollViewer;

        public RouterManagerView()
        {
            InitializeComponent();
            
            _consoleTextBox = this.Find<TextBox>("ConsoleTextBox");
            _terminalScrollViewer = this.Find<ScrollViewer>("TerminalScrollViewer");

            if (_consoleTextBox != null)
            {
                _consoleTextBox.PropertyChanged += (sender, e) =>
                {
                    if (e.Property.Name == nameof(TextBox.Text))
                    {
                        // Tự động cuộn xuống cuối màn hình terminal khi nhận text mới
                        _terminalScrollViewer?.ScrollToEnd();
                    }
                };
            }
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
