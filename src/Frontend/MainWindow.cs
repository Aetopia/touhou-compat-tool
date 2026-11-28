using System.Windows;
using System.Windows.Interop;

namespace Touhou.Compat.Tool.Frontend;

sealed class MainWindow : Window, System.Windows.Forms.IWin32Window
{
    public nint Handle { get; }

    internal MainWindow()
    {
        Handle = new WindowInteropHelper(this).EnsureHandle();

        Title = "Touhou Compat Tool";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        UseLayoutRounding = true;
        SnapsToDevicePixels = true;

        ResizeMode = ResizeMode.NoResize;
        WindowStyle = WindowStyle.SingleBorderWindow;

        SizeToContent = SizeToContent.WidthAndHeight;
        Content = new MainView(this) { Width = 480, Height = 360 };
    }
}