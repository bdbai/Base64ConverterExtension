using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Base64ConverterExtension.Commands;

internal sealed partial class CopyTextAndHideCommand : CopyTextCommand
{
    public CopyTextAndHideCommand(string text) : base(text)
    {
        if (base.Result.Args is ToastArgs toastArg)
        {
            toastArg.Result = CommandResult.Hide();
        }
    }
}
