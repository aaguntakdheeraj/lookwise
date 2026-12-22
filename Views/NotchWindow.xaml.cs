using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using WinRT.Interop;

namespace LookWise.WinUI3.Views;

public sealed partial class NotchWindow : Window
{
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const int WS_EX_NOACTIVATE = 0x08000000;
    private static readonly IntPtr HWND_TOPMOST = new(-1);
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_NOMOVE = 0x0002;

    public NotchWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        ConfigureTopCenterNotch(widthDip: 360, heightDip: 52);
    }

    public void SetBackdropMode(string mode)
    {
        SystemBackdrop = mode switch
        {
            "mica" => new MicaBackdrop(),
            "mica-alt" => new MicaBackdrop { Kind = MicaKind.BaseAlt },
            _ => new DesktopAcrylicBackdrop()
        };
    }

    private void ConfigureTopCenterNotch(int widthDip, int heightDip)
    {
        var hwnd = WindowNative.GetWindowHandle(this);
        var exStyle = GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64();
        SetWindowLongPtr(hwnd, GWL_EXSTYLE, new IntPtr(exStyle | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE));

        uint dpi = GetDpiForWindow(hwnd);
        double scale = dpi / 96.0;
        int widthPx = (int)(widthDip * scale);
        int heightPx = (int)(heightDip * scale);

        int screenWidthPx = GetSystemMetrics(0);
        int x = (screenWidthPx - widthPx) / 2;
        int y = (int)(10 * scale);

        SetWindowPos(hwnd, HWND_TOPMOST, x, y, widthPx, heightPx, SWP_NOACTIVATE);
    }

    private void ExpandButton_Click(object sender, RoutedEventArgs e)
    {
        bool expanding = TrayPanel.Visibility != Visibility.Visible;
        TrayPanel.Visibility = expanding ? Visibility.Visible : Visibility.Collapsed;
        ExpandButton.Content = expanding ? "Collapse" : "Expand";

        var hwnd = WindowNative.GetWindowHandle(this);
        uint dpi = GetDpiForWindow(hwnd);
        double scale = dpi / 96.0;
        int widthPx = (int)((expanding ? 540 : 360) * scale);
        int heightPx = (int)((expanding ? 210 : 52) * scale);
        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, widthPx, heightPx, SWP_NOACTIVATE | SWP_NOMOVE);
    }

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
}
