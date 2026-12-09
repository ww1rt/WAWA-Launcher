using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using WAWALauncher.ViewModels;

namespace WAWALauncher.Views;

public partial class LogsView : UserControl
{
    public LogsView()
    {
        InitializeComponent();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        (DataContext as LogsViewModel)?.IsActive=false;
        base.OnDetachedFromVisualTree(e);
    }
}