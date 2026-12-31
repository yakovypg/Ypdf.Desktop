using System.Runtime.CompilerServices;

namespace Ypdf.Desktop.Models.Base;

internal interface IReactiveModel
{
    bool RaiseAndSetIfChanged<T>(ref T backingField, T newValue, [CallerMemberName] string? propertyName = null);
}
