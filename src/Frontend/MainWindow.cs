using System.Windows;
using System.Windows.Interop;

namespace Touhou.Compat.Tool.Frontend;

sealed class MainWindow : Window
{
    internal MainWindow()
    {
        Title = "Touhou Compat Tool";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        UseLayoutRounding = true;
        SnapsToDevicePixels = true;

        ResizeMode = ResizeMode.NoResize;
        WindowStyle = WindowStyle.SingleBorderWindow;

        SizeToContent = SizeToContent.WidthAndHeight;
        Content = new MainView() { Width = 480, Height = 360 };
    }
}