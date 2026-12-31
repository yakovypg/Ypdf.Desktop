using System.Collections.Generic;
using Ypdf.Core.Design.Pages;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultPageNumberTextPresenters
{
    private static readonly Dictionary<string, PageNumberTextPresenter> _pageNumberTextPresenters = new()
    {
        { nameof(PageNumberTextPresenter.Default), PageNumberTextPresenter.Default },
        { nameof(PageNumberTextPresenter.Fractional), PageNumberTextPresenter.Fractional },
        { nameof(PageNumberTextPresenter.Verbal), PageNumberTextPresenter.Verbal }
    };

    public static IReadOnlyDictionary<string, PageNumberTextPresenter> PageNumberTextPresenters => _pageNumberTextPresenters;
}
