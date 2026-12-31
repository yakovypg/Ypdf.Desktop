using Ypdf.Desktop.Models.Base;

namespace Ypdf.Desktop.Models.Enumeration;

internal sealed class Range : ReactiveModel, IRange
{
    private int _start = 1;
    private int _end = 1;
    private bool _isStartCorrect = true;
    private bool _isEndCorrect = true;
    private bool _isCorrect = true;

    public Range(int min, int max)
        : this(min, max, min, max)
    {
    }

    public Range(int min, int max, int start, int end)
    {
        Min = min;
        Max = max;
        Start = start;
        End = end;
    }

    public int Min { get; }
    public int Max { get; }

    public Range Self => this;

    public int Start
    {
        get => _start;
        set
        {
            if (RaiseAndSetIfChanged(ref _start, value))
                VerifyEnds();
        }
    }

    public int End
    {
        get => _end;
        set
        {
            if (RaiseAndSetIfChanged(ref _end, value))
                VerifyEnds();
        }
    }

    public bool IsStartCorrect
    {
        get => _isStartCorrect;
        private set => RaiseAndSetIfChanged(ref _isStartCorrect, value);
    }

    public bool IsEndCorrect
    {
        get => _isEndCorrect;
        private set => RaiseAndSetIfChanged(ref _isEndCorrect, value);
    }

    public bool IsCorrect
    {
        get => _isCorrect;
        private set => RaiseAndSetIfChanged(ref _isCorrect, value);
    }

    private void VerifyEnds()
    {
        IsStartCorrect = _start >= Min;
        IsEndCorrect = _end <= Max && _start <= _end;
        IsCorrect = IsStartCorrect && IsEndCorrect;
    }
}
