using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace RootFinder.Android;

using global::Android.Views;

[Activity(
    Label = "RootFinder",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode,
    WindowSoftInputMode = SoftInput.AdjustResize)]
public class MainActivity : AvaloniaMainActivity
{
}