using System.Threading.Tasks;
using Avalonia.Controls;
using MsBox.Avalonia;
using MsBox.Avalonia.Base;
using MsBox.Avalonia.Enums;

namespace Ypdf.Desktop.Infrastructure.Communication;

internal sealed class QuickMessage : IQuickMessage
{
    public QuickMessage(string? message = null)
    {
        Message = message ?? string.Empty;
    }

    public string Message { get; set; }

    public Task<ButtonResult> Show(
        string title = "",
        ButtonEnum buttons = ButtonEnum.Ok,
        Icon icon = Icon.None)
    {
        return GetMessageBox(title, buttons, icon).ShowAsync();
    }

    public Task<ButtonResult> ShowDialog(
        Window window,
        string title = "",
        ButtonEnum buttons = ButtonEnum.Ok,
        Icon icon = Icon.None)
    {
        return GetMessageBox(title, buttons, icon).ShowWindowDialogAsync(window);
    }

    public Task<ButtonResult> ShowEmpty(ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetEmptyBox(buttons).ShowAsync();
    }

    public Task<ButtonResult> ShowEmptyDialog(Window window, ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetEmptyBox(buttons).ShowWindowDialogAsync(window);
    }

    public Task<ButtonResult> ShowError(ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetErrorBox(buttons).ShowAsync();
    }

    public Task<ButtonResult> ShowErrorDialog(Window window, ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetErrorBox(buttons).ShowWindowDialogAsync(window);
    }

    public Task<ButtonResult> ShowWarning(ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetWarningBox(buttons).ShowAsync();
    }

    public Task<ButtonResult> ShowWarningDialog(Window window, ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetWarningBox(buttons).ShowWindowDialogAsync(window);
    }

    public Task<ButtonResult> ShowQuestion(ButtonEnum buttons = ButtonEnum.YesNo)
    {
        return GetQuestionBox(buttons).ShowAsync();
    }

    public Task<ButtonResult> ShowQuestionDialog(Window window, ButtonEnum buttons = ButtonEnum.YesNo)
    {
        return GetQuestionBox(buttons).ShowWindowDialogAsync(window);
    }

    public Task<ButtonResult> ShowInformation(ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetInfoBox(buttons).ShowAsync();
    }

    public Task<ButtonResult> ShowInformationDialog(Window window, ButtonEnum buttons = ButtonEnum.Ok)
    {
        return GetInfoBox(buttons).ShowWindowDialogAsync(window);
    }

    private IMsBox<ButtonResult> GetMessageBox(string title, ButtonEnum buttons, Icon icon)
    {
        return MessageBoxManager.GetMessageBoxStandard(title, Message, buttons, icon);
    }

    private IMsBox<ButtonResult> GetEmptyBox(ButtonEnum buttons)
    {
        return GetMessageBox(string.Empty, buttons, Icon.None);
    }

    private IMsBox<ButtonResult> GetErrorBox(ButtonEnum buttons)
    {
        return GetMessageBox("Error", buttons, Icon.Error);
    }

    private IMsBox<ButtonResult> GetWarningBox(ButtonEnum buttons)
    {
        return GetMessageBox("Warning", buttons, Icon.Warning);
    }

    private IMsBox<ButtonResult> GetQuestionBox(ButtonEnum buttons)
    {
        return GetMessageBox("Question", buttons, Icon.Question);
    }

    private IMsBox<ButtonResult> GetInfoBox(ButtonEnum buttons)
    {
        return GetMessageBox("Info", buttons, Icon.Info);
    }
}
