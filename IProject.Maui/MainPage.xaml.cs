using IProject.Components;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Radzen.Blazor;

namespace IProject.Maui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // Renders <link id="radzen-theme-link"> and initializes ThemeService.
        // Without this the theme stylesheet has no id, so Radzen's JS setTheme()
        // cannot find it and RadzenAppearanceToggle (day/night) does nothing.
        blazorWebView.RootComponents.Add(new RootComponent
        {
            ComponentType = typeof(RadzenTheme),
            Selector = "#radzen-theme",
            Parameters = new Dictionary<string, object>
            {
                ["Theme"] = "material"
            }
        });

        blazorWebView.RootComponents.Add(new RootComponent
        {
            ComponentType = typeof(Routes),
            Selector = "#app"
        });
    }
}
