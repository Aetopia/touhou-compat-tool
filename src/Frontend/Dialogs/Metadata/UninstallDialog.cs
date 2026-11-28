using Windows.Win32.UI.WindowsAndMessaging;
using static System.Windows.Forms.DialogResult;
using static Windows.Win32.UI.WindowsAndMessaging.MESSAGEBOX_STYLE;

namespace Touhou.Compat.Tool.Frontend.Dialogs.Metadata;

sealed class UninstallDialog : Dialog<UninstallDialog>
{
    internal new bool Show() => base.Show() is Yes;
    private protected override string Caption => "Touhou Compat Tool: Uninstall";
    private protected override MESSAGEBOX_STYLE Style => MB_YESNO | MB_ICONERROR;
    private protected override string Text => "Proceed with uninstalling patches for the selected games?";
}