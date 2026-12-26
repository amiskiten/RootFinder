using CommunityToolkit.Mvvm.ComponentModel;
using RootFinder.Math;
using RootFinder.Math.Parser;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RootFinder.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial bool ComplexMode { get; set; } = false;
    [ObservableProperty] public partial string Error { get; set; } = "";

    public Equation? CurrentEquation { get; private set; }

    private CancellationTokenSource? _cts;

    public void ApplyLatex(string latex)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        _ = ParseDebounced(latex, token);
    }

    private async Task ParseDebounced(string latex, CancellationToken token)
    {
        try { await Task.Delay(260, token); }
        catch (OperationCanceledException) { return; }
        ParseNow(latex);
    }

    private void ParseNow(string latex)
    {
        if (string.IsNullOrWhiteSpace(latex))
        {
            CurrentEquation = null;
            Error = "";
            return;
        }
        try
        {
            CurrentEquation = LatexParser.ParseEquation(latex);
            Error = "";
        }
        catch (Exception ex)
        {
            CurrentEquation = null;
            Error = ex.Message;
        }
    }
}