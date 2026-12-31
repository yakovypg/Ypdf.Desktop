using System;
using System.Reflection;
using Ypdf.Desktop.Models.Localization;

namespace Ypdf.Desktop.Infrastructure.Reflection;

internal static class LazyLocalizer
{
    public static void LazyLocalize(object sourceObject)
    {
        PropertyInfo[] props = sourceObject.GetType().GetProperties();

        foreach (var p in props)
        {
            Type? interfaceType = p.PropertyType.GetInterface(nameof(ILazyLocalizable));

            if (interfaceType is not null)
            {
                var localizable = p.GetValue(sourceObject) as ILazyLocalizable;
                localizable?.Localize();
            }
        }
    }
}
