namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal sealed class NotNegativeIntNumberBoxBehavior : IntNumberBoxBehavior
{
    protected override bool IsPossibleTextValid(string? possibleText, string? currentText)
    {
        return int.TryParse(possibleText, out int value) && value >= 0;
    }
}
