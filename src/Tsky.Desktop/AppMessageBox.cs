using System.Windows;

namespace tsky;

public static class AppMessageBox
{
    public sealed record ButtonOption(string Label, MessageBoxResult Result, bool IsDefault = false, bool IsCancel = false);

    public static MessageBoxResult Show(
        Window? owner,
        string messageBoxText,
        string caption,
        MessageBoxButton button,
        MessageBoxImage icon,
        MessageBoxResult defaultResult = MessageBoxResult.None)
    {
        var dialog = new ThemedMessageBoxWindow(messageBoxText, caption, button, icon, defaultResult);

        if (owner is not null)
        {
            dialog.Owner = owner;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        else
        {
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        _ = dialog.ShowDialog();
        return dialog.Result;
    }

    public static MessageBoxResult Show(
        Window? owner,
        string messageBoxText,
        string caption,
        IReadOnlyList<ButtonOption> options,
        MessageBoxImage icon,
        MessageBoxResult escapeResult = MessageBoxResult.None)
    {
        var dialog = new ThemedMessageBoxWindow(messageBoxText, caption, options, icon, escapeResult);

        if (owner is not null)
        {
            dialog.Owner = owner;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        else
        {
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        _ = dialog.ShowDialog();
        return dialog.Result;
    }
}
