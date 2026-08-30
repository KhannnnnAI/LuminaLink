using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Threading;
using ui_avalonia.ViewModels;

namespace ui_avalonia.Views
{
    public partial class RouterSshView : UserControl
    {
        private ScrollViewer? _consoleScrollViewer;

        public RouterSshView()
        {
            InitializeComponent();
            _consoleScrollViewer = this.FindControl<ScrollViewer>("ConsoleScrollViewer");

            DataContextChanged += (s, e) =>
            {
                if (DataContext is RouterSshViewModel vm)
                {
                    vm.ConsoleLogs.CollectionChanged += OnConsoleLogsCollectionChanged;
                }
            };
        }

        private void OnConsoleLogsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Reset)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    _consoleScrollViewer?.ScrollToEnd();
                }, DispatcherPriority.Background);
            }
        }
    }
}
