using Microsoft.Extensions.Logging;
using Radzen;

namespace IProject.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        // Blazor WebView hosting the shared IProject.Components UI
        builder.Services.AddMauiBlazorWebView();

        // Radzen component services (DialogService, TooltipService, ContextMenuService, NotificationService)
        builder.Services.AddRadzenComponents();
        builder.Services.AddHttpClient();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
