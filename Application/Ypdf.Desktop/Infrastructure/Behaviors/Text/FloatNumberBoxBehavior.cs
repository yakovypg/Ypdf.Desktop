using System.Globalization;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal class FloatNumberBoxBehavior : NumberBoxBehavior
{
    protected override bool IsPossibleTextValid(string? possibleText, string? currentText)
    {
        possibleText ??= string.Empty;
        currentText ??= string.Empty;

        string negativeSign = CultureInfo.InvariantCulture.NumberFormat.NegativeSign;
        bool isCorrectSign = possibleText == negativeSign && string.IsNullOrEmpty(currentText);

        if (isCorrectSign)
            return true;

        NumberStyles numStyle = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

        return float.TryParse(possibleText, numStyle, CultureInfo.InvariantCulture, out float value)
            && !float.IsNaN(value)
            && !float.IsInfinity(value);
    }
}
