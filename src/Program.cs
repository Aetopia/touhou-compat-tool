using System;
using System.Threading;
using System.Windows;
using Touhou.Compat.Tool.Frontend;
using Touhou.Compat.Tool.Frontend.Dialogs;
using Windows.Win32.UI.WindowsAndMessaging;
using static System.AppDomain;
using static Windows.Win32.UI.WindowsAndMessaging.MESSAGEBOX_STYLE;

namespace Touhou.Compat.Tool;

sealed class Program : Dialog
{
    const string Name = "A67199E9-5859-4846-A795-C67000C2CD67";

    Program(string text) => Text = text;
    static Program() => CurrentDomain.UnhandledException += OnUnhandledException;

    private protected override string Text { get; }
    private protected override MESSAGEBOX_STYLE Style => MB_ICONERROR;
    private protected override string Caption => "Touhou Compat Tool: Error";

    static void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
    {
        var exception = (Exception)args.ExceptionObject;
        while (exception.InnerException is { }) exception = exception.InnerException;

        new Program(exception.Message).Show();
        Environment.Exit(1);
    }


    [STAThread]
    static void Main()
    {
        using Mutex mutex = new(false, Name, out var @new);
        if (@new) new Application().Run(new MainWindow());
    }
}