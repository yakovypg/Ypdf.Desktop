using System.Globalization;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal class PositiveFloatNumberBoxBehavior : FloatNumberBoxBehavior
{
    protected override bool IsPossibleTextValid(string? possibleText, string? currentText)
    {
        possibleText ??= string.Empty;

        string dot = CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator;
        bool isStartZero = possibleText == "0" || possibleText == $"0{dot}";

        if (isStartZero)
            return true;

        NumberStyles numStyle = NumberStyles.AllowDecimalPoint;

        return float.TryParse(possibleText, numStyle, CultureInfo.InvariantCulture, out float value)
            && !float.IsNaN(value)
            && !float.IsInfinity(value)
            && value > 0;
    }
}
