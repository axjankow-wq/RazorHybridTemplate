namespace IProject.Maui;

// Nullable is disabled project-wide (matching Radzen Studio's generated code), so the
// nullable annotation on the override is dropped to keep the build warning-free.
public partial class App : Microsoft.Maui.Controls.Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Microsoft.Maui.Controls.Window CreateWindow(Microsoft.Maui.IActivationState activationState)
    {
        var window = new Microsoft.Maui.Controls.Window(new MainPage());
        window.Title = "IProject";
        return window;
    }
}
