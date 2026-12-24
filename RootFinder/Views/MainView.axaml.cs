using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Threading;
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
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "web", "index.html");
        return new Uri("file:///" + path.Replace('\\', '/'));
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        _web = new NativeWebView();
        _web.WebMessageReceived += (s, msg) =>
            Dispatcher.UIThread.Post(() => _vm?.ApplyLatex(msg.Body ?? ""));
        _web.NavigationCompleted += (s, a) => PushStatus(_vm?.Error ?? "");
        _web.Navigate(WebRootUri());
        EditorHost.Content = _web;
    }

    private void PushStatus(string error)
    {
        if (_web == null) return;
        var js = "window.setStatus(" + JsonSerializer.Serialize(error) + ");";
        _ = _web.InvokeScript(js);
    }

    private static string LoadHtml()
    {
        var uri = new Uri("avares://RootFinder/Assets/mathquill.html");
        using var stream = AssetLoader.Open(uri);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}