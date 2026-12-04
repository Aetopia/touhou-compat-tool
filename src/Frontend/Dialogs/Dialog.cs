using System;
using System.Windows;
using System.Windows.Interop;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;
using static System.Windows.MessageBoxResult;
using static Windows.Win32.PInvoke;

namespace Touhou.Compat.Tool.Frontend.Dialogs;

abstract class Dialog
{
    private protected Dialog() { }

    private protected abstract string Text { get; }
    private protected abstract string Caption { get; }
    private protected abstract MESSAGEBOX_STYLE Style { get; }

    internal unsafe bool Show()
    {
        fixed (char* text = Text)
        fixed (char* caption = Caption)
        {
            HWND hwnd = new();

            if (Application.Current?.MainWindow is { } window)
            {
                WindowInteropHelper helper = new(window);
                hwnd = new(helper.EnsureHandle());
            }

            return (MessageBoxResult)ShellMessageBox(new(), hwnd, text, caption, Style) switch
            {
                OK => true,
                Yes => true,
                _ => false
            };
        }
    }
}

abstract class Dialog<TSelf> : Dialog where TSelf : Dialog<TSelf>, new()
{
    internal static readonly TSelf _ = new();

    private protected Dialog()
    {
        if (_ is null) return;
        throw new InvalidOperationException();
    }
}