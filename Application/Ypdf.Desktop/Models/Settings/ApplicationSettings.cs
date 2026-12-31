using System;
using System.Collections.Generic;

namespace Ypdf.Desktop.Models.Settings;

internal sealed class ApplicationSettings
{
    internal string? PythonAlias { get; set; }
    internal string? VirtualEnvironmentPath { get; set; }
    internal string? SelectedLocaleId { get; set; }
    internal string? SelectedThemeId { get; set; }
    internal bool? ResetAfterExecution { get; set; }
    internal List<ToolType>? FavoriteTools { get; set; }

    internal void UpdateNotNullValues(ApplicationSettings updates)
    {
        ArgumentNullException.ThrowIfNull(updates, nameof(updates));

        if (updates.PythonAlias is not null)
            PythonAlias = updates.PythonAlias;

        if (updates.VirtualEnvironmentPath is not null)
            VirtualEnvironmentPath = updates.VirtualEnvironmentPath;

        if (updates.SelectedLocaleId is not null)
            SelectedLocaleId = updates.SelectedLocaleId;

        if (updates.SelectedThemeId is not null)
            SelectedThemeId = updates.SelectedThemeId;

        if (updates.ResetAfterExecution is not null)
            ResetAfterExecution = updates.ResetAfterExecution;

        if (updates.FavoriteTools is not null)
            FavoriteTools = updates.FavoriteTools;
    }
}
