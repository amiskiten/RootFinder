using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Threading;
using RootFinder.Services;
using RootFinder.ViewModels;
using System;
using System.ComponentModel;
using System.IO;
using System.Text.Json;

namespace RootFinder.Views;

public partial class MainView : UserControl
{
    private NativeWebView? _web;
    private MainViewModel? _vm;

    public MainView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        _vm?.PropertyChanged -= OnVmPropertyChanged;
        _vm = DataContext as MainViewModel;
        _vm?.PropertyChanged += OnVmPropertyChanged;
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.Error))
            PushStatus(_vm?.Error ?? "");
    }

    private static Uri WebRootUri()
    {
        if (OperatingSystem.IsAndroid())
        {
            return new Uri("file:///android_asset/web/index.html");
        }
        else
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Assets", "web", "index.html");
            return new Uri("file:///" + path.Replace('\\', '/'));
        }
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        _web = new NativeWebView();
        _web.WebMessageReceived += (s, msg) =>
        {
            var body = msg.Body ?? "";
            if (body.StartsWith('{'))
            {
                using var doc = JsonDocument.Parse(body);
                var t = doc.RootElement.TryGetProperty("t", out var tt) ? tt.GetString() : null;
                if (t == "wheel")
                {
                    var d = doc.RootElement.GetProperty("d").GetDouble();
                    Dispatcher.UIThread.Post(() => Scroll.Offset = new Vector(0, Scroll.Offset.Y + d));
                    return;
                }
                if (t == "status")
                {
                    Dispatcher.UIThread.Post(() => PushStatus(_vm?.Error ?? ""));
                    return;
                }
            }
            Dispatcher.UIThread.Post(() => _vm?.ApplyLatex(body));
        };
        _web.NavigationCompleted += (s, a) => PushStatus(_vm?.Error ?? "");
        _web.Navigate(WebRootUri());
        EditorHost.Content = _web;
    }
    private void PushStatus(string error)
    {
        if (_web == null) return;
        var js = "window.setStatus(" + JsonSerializer.Serialize(error, AppJsonContext.Default.String) + ");";
        Dispatcher.UIThread.Post(async () =>
        {
            try { await _web.InvokeScript(js); }
            catch { }
        });
    }
}