using Avalonia;
using Avalonia.Xaml.Interactivity;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal abstract class TextValidatorBehavior<T> : Behavior<T>
    where T : Visual
{
    protected virtual bool IsPossibleTextValid(string? possibleText, string? currentText)
    {
        return true;
    }
}
