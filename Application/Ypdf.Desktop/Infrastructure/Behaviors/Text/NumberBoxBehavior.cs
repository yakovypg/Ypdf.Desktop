using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal abstract class NumberBoxBehavior : TextValidatorBehavior<TextBox>
{
    protected static string GetPossibleText(string? receivedText, TextBox textBox)
    {
        ArgumentNullException.ThrowIfNull(textBox, nameof(textBox));

        int selectionStart = Math.Min(textBox.SelectionStart, textBox.SelectionEnd);
        int selectionEnd = Math.Max(textBox.SelectionStart, textBox.SelectionEnd);

        string currentText = textBox.Text ?? string.Empty;

        selectionStart = Math.Clamp(selectionStart, 0, currentText.Length);
        selectionEnd = Math.Clamp(selectionEnd, 0, currentText.Length);

        string textBeforeSelection = currentText[..selectionStart];
        string textAfterSelection = currentText[selectionEnd..];

        return $"{textBeforeSelection}{receivedText}{textAfterSelection}";
    }

    protected override void OnAttachedToVisualTree()
    {
        base.OnAttachedToVisualTree();

        if (AssociatedObject is null)
            return;

        AssociatedObject.AddHandler(
            InputElement.TextInputEvent,
            OnTextInput,
            RoutingStrategies.Tunnel);

        AssociatedObject.AddHandler(
            TextBox.PastingFromClipboardEvent,
            OnPastingFromClipboard,
            RoutingStrategies.Tunnel);
    }

    protected override void OnDetachedFromVisualTree()
    {
        AssociatedObject?.RemoveHandler(InputElement.TextInputEvent, OnTextInput);
        AssociatedObject?.RemoveHandler(TextBox.PastingFromClipboardEvent, OnPastingFromClipboard);

        base.OnDetachedFromVisualTree();
    }

    protected virtual void CheckCorrectness(string? receivedText, TextBox textBox, RoutedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(textBox, nameof(textBox));
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        string possibleText = GetPossibleText(receivedText, textBox);
        e.Handled = !IsPossibleTextValid(possibleText, textBox.Text);
    }

    private static async Task<string?> GetClipboardTextAsync(Control control)
    {
        ArgumentNullException.ThrowIfNull(control, nameof(control));

        IClipboard? clipboard = TopLevel.GetTopLevel(control)?.Clipboard;

        if (clipboard is null)
            return null;

        return await clipboard.TryGetTextAsync();
    }

    private void OnTextInput(object? sender, TextInputEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        if (AssociatedObject is null)
            return;

        CheckCorrectness(e.Text, AssociatedObject, e);
    }

    private async void OnPastingFromClipboard(object? sender, RoutedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        if (AssociatedObject is null)
            return;

        e.Handled = true;

        string? clipboardText = await GetClipboardTextAsync(AssociatedObject);

        if (string.IsNullOrEmpty(clipboardText))
            return;

        string possibleText = GetPossibleText(clipboardText, AssociatedObject);

        if (IsPossibleTextValid(possibleText, AssociatedObject.Text))
            AssociatedObject.SelectedText = clipboardText;
    }
}
