using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace My_Medical_Database
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            // --data-folder "path": use a different data folder (for screenshots or testing with sample data).
            int i = Array.FindIndex(args, a => a.Equals("--data-folder", StringComparison.OrdinalIgnoreCase));
            if (i >= 0 && i + 1 < args.Length) Db.UseFolder(args[i + 1]);

            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
    }

    internal sealed class App : Application
    {
        public override void Initialize()
        {
            Name = "My Medical Database";   // shown in the macOS app menu
            RequestedThemeVariant = ThemeVariant.Light;
            Styles.Add(new FluentTheme());
            Styles.Add(new StyleInclude(new Uri("avares://MyMedicalDatabase/"))
            {
                Source = new Uri("avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml"),
            });
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }
    }
}
