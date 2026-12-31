using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace Ypdf.Desktop.Infrastructure.Search;

internal static class WindowFinder
{
    public static Window? FindMainWindow()
    {
        return Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime app
            ? null
            : app.MainWindow;
    }

    public static Window? Find(Func<Window, bool> predicate)
    {
        return Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime app
            ? null
            : app.Windows.FirstOrDefault(predicate);
    }

    public static Window? FindByName(string name)
    {
        return Find(t => t.Name == name);
    }
}
