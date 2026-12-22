using Microsoft.UI.Xaml;
using LookWise.WinUI3.Views;

namespace LookWise.WinUI3;

public partial class App : Application
{
    private Window? _notchWindow;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _notchWindow = new NotchWindow();
        _notchWindow.Activate();
    }
}
