using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RootFinder.Math;
using RootFinder.Math.Parser;
using RootFinder.Models;
using RootFinder.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RootFinder.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    [ObservableProperty] public partial bool GraphComplexMode { get; set; }

    [ObservableProperty] public partial double? X0 { get; set; } = -10;
    [ObservableProperty] public partial double? X1 { get; set; } = 10;
    [ObservableProperty] public partial double? Y0 { get; set; } = -10;
    [ObservableProperty] public partial double? Y1 { get; set; } = 10;


    private bool CanBuildGraph { get; set; } = true;
    [ObservableProperty] public partial string? GraphBuildStatus { get; set; }
    [RelayCommand(CanExecute = nameof(CanBuildGraph))]
    private async Task BuildGraph()
    {
        CanBuildGraph = false;
        BuildGraphCommand.NotifyCanExecuteChanged();
        X0 ??= 0;
        Y0 ??= 0;
        X1 ??= 0;
        Y1 ??= 0;
        PxGraphX ??= 400;
        PxGraphY ??= 200;

        if (CurrentEquation == null)
        {
            GraphBuildStatus = "Выражение пустое";
            CanBuildGraph = true;
            BuildGraphCommand.NotifyCanExecuteChanged();
            return;
        }
        if (X0 >= X1 || Y0 >= Y1)
        {
            GraphBuildStatus = "Неверно задан интервал";
            CanBuildGraph = true;
            BuildGraphCommand.NotifyCanExecuteChanged();
            return;
        }
        if (PxGraphX <= 1 || PxGraphY <= 1)
        {
            GraphBuildStatus = "Картинка не может быть величиной в пиксель";
            CanBuildGraph = true;
            BuildGraphCommand.NotifyCanExecuteChanged();
            return;
        }
        _graphicsService.PixelsX = PxGraphX.Value;
        _graphicsService.PixelsY = PxGraphY.Value;

        if (ComplexMode)
        {
            Graph = null;
            _complexGraphImage?.Dispose();
            GraphBuildStatus = "строится...";
            (Graph, _complexGraphImage) = await _graphicsService.BuildComplexGraph(CurrentEquation.F, X0.Value, X1.Value, Y0.Value, Y1.Value);
            GraphBuildStatus = null;
        }
        else
        {
            Graph = null;
            GraphBuildStatus = "строится...";
            Graph = await _graphicsService.BuildRealGraph(CurrentEquation.F, X0.Value, X1.Value, Y0.Value, Y1.Value);
            GraphBuildStatus = null;
        }
        CanBuildGraph = true;
        BuildGraphCommand.NotifyCanExecuteChanged();
    }


    [ObservableProperty] public partial Avalonia.Controls.Control? Graph { get; set; }
    private IDisposable? _complexGraphImage;
    private readonly GraphicsService _graphicsService;

    [ObservableProperty] public partial bool ComplexMode { get; set; } = false;
    partial void OnComplexModeChanged(bool value)
    {
        Methods = value ? _complexMethods : _realMethods;
    }
    [ObservableProperty] public partial string Error { get; set; } = "";

    public Equation? CurrentEquation { get; private set; }

    private CancellationTokenSource? _cts;

    [ObservableProperty]
    public partial MethodOption[] Methods { get; set; }


    private readonly MethodOption[] _realMethods = [.. NumericalMethods.For(NumberDomain.Real).Select(m => new MethodOption(MethodCatalog.Title(m.Id), m))];
    private readonly MethodOption[] _complexMethods = [.. NumericalMethods.For(NumberDomain.Complex).Select(m => new MethodOption(MethodCatalog.Title(m.Id), m))];

    public MainViewModel()
    {
        Methods = _realMethods;
        _graphicsService = new(PxGraphX.Value, PxGraphY.Value);
    }

    [ObservableProperty]
    public partial MethodOption? SelectedMethod { get; set; }


    public void ApplyLatex(string latex)
    {
        _cts?.Cancel();
        _cts?.Dispose();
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



    public record MethodOption(string Name, INumericalMethod Method)
    {
        public override string ToString() => Name;
    }


    public decimal? Tolerance { get; set; } = 0.00001m;

    public int? MaxIterations { get; set; } = 200;


    public double? A { get; set; }
    public double? B { get; set; }

    public double? Z0Re { get; set; }
    public double? Z0Im { get; set; }
    public double? Z1Re { get; set; }
    public double? Z1Im { get; set; }


    [ObservableProperty] public partial ushort? PxGraphX { get; set; } = 400;
    [ObservableProperty] public partial ushort? PxGraphY { get; set; } = 200;


    [ObservableProperty]
    public partial Result? SolveResult { get; set; }
    partial void OnSolveResultChanged(Result? value) => ResultShowed = SolveResult != null;

    [ObservableProperty]
    public partial bool ResultShowed { get; set; } = false;

    private bool CanSolve { get; set; } = true;
    [RelayCommand(CanExecute = nameof(CanSolve))]
    private async Task Solve()
    {
        CanSolve = false;
        SolveCommand.NotifyCanExecuteChanged();
        try
        {
            var (settings, input) = BuildSolveSettings();
            var method = SelectedMethod!.Method;
            if (CurrentEquation == null || !string.IsNullOrEmpty(Error)) throw new("Выражение пустое/неправильное");
            await Task.Run(() =>
            {
                var result = method.Solve(CurrentEquation, settings, input);
                SolveResult = new(true, result);
            });
        }
        catch (Exception ex)
        {
            SolveResult = new(false, null, ex.Message);
        }
        finally
        {
            CanSolve = true;
            SolveCommand.NotifyCanExecuteChanged();
        }

    }


    private (SolveSettings, MethodInput) BuildSolveSettings()
    {
        if (!MaxIterations.HasValue || !Tolerance.HasValue) throw new Exception("Не заполнены поля итераций/погрешности");
        if (SelectedMethod == null) throw new Exception("Метод не выбран");
        SolveSettings settings = new()
        {
            Domain = ComplexMode ? NumberDomain.Complex : NumberDomain.Real,
            MaxIterations = MaxIterations.Value,
            Tolerance = (double)Tolerance.Value
        };
        MethodInput input = SelectedMethod.Method.RequiredInput switch
        {
            InputKind.Bracket => new BracketInput(A ?? 0, B ?? 0),
            InputKind.Point => new PointInput(new System.Numerics.Complex(Z0Re ?? 0, Z0Im ?? 0)),
            InputKind.TwoPoint => new TwoPointInput(new System.Numerics.Complex(Z0Re ?? 0, Z0Im ?? 0), new System.Numerics.Complex(Z1Re ?? 0, Z1Im ?? 0)),
            _ => throw new Exception("Неизвестный тип ввода")
        };
        return (settings, input);
    }
}