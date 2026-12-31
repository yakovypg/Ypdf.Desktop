using System.Globalization;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Text;

internal sealed class CoefficientNumberBoxBehavior : PositiveFloatNumberBoxBehavior
{
    protected override bool IsPossibleTextValid(string? possibleText, string? currentText)
    {
        possibleText ??= string.Empty;
        NumberStyles numStyle = NumberStyles.AllowDecimalPoint;

        return float.TryParse(possibleText, numStyle, CultureInfo.InvariantCulture, out float value)
            && !float.IsNaN(value)
            && !float.IsInfinity(value)
            && value >= 0
            && value <= 1;
    }
}
