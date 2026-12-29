using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace LibraryBookApp
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        // Create the main window when the desktop application starts.
        public override void OnFrameworkInitializationCompleted()
        {
            IClassicDesktopStyleApplicationLifetime? desktop =
                ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;

            if (desktop != null)
            {
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
