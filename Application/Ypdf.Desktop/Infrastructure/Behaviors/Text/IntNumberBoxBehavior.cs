using System.Globalization;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal class IntNumberBoxBehavior : NumberBoxBehavior
{
    protected override bool IsPossibleTextValid(string? possibleText, string? currentText)
    {
        possibleText ??= string.Empty;
        currentText ??= string.Empty;

        string negativeSign = CultureInfo.InvariantCulture.NumberFormat.NegativeSign;
        bool isCorrectSign = possibleText == negativeSign && string.IsNullOrEmpty(currentText);

        return isCorrectSign || int.TryParse(possibleText, out _);
    }
}
