using Windows.Win32.UI.WindowsAndMessaging;
using static Windows.Win32.UI.WindowsAndMessaging.MESSAGEBOX_STYLE;

namespace Touhou.Compat.Tool.Frontend.Dialogs.Metadata;

sealed class SuccessDialog : Dialog<SuccessDialog>
{
    internal new void Show() => base.Show();
    private protected override MESSAGEBOX_STYLE Style => MB_ICONINFORMATION;
    private protected override string Caption => "Touhou Compat Tool: Success";
    private protected override string Text => "The selected operation has succeeded.";
}