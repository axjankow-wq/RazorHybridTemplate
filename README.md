# IProject — one Blazor UI, web and desktop/mobile

A starter template for building **one Razor component tree** and hosting it in two places:

| Host | What it is | Runs |
|---|---|---|
| `IProject.Web` | Blazor Server | any browser |
| `IProject.Maui` | .NET MAUI Blazor Hybrid | Windows, Android, iOS, Mac Catalyst (embedded WebView) |

The UI is written **once**, in `IProject.Shared`. Both hosts render it. The component set is
[Radzen Blazor](https://blazor.radzen.com/), so pages can be laid out in Radzen Blazor Studio.

---

## Projects

| Project | SDK | Target | Role |
|---|---|---|---|
| `IProject.Shared` | `Microsoft.NET.Sdk.Razor` | `net11.0` | **All UI** — pages, layouts, routing |
| `IProject.Web` | `Microsoft.NET.Sdk.Web` | `net11.0` | Blazor Server host, owns `wwwroot` |
| `IProject.Maui` | `Microsoft.NET.Sdk.Razor` + MAUI | `net11.0-android`, `-ios`, `-maccatalyst`, `-windows10.0.19041.0` | Blazor Hybrid host |

```
IProject.Shared/Components/     <- write UI here
  _Imports.razor  Routes.razor
  Layout/  Pages/

IProject.Web/Components/        <- web-only, 3 files
  App.razor                     (the HTML document)
  Layout/ReconnectModal.razor   (server reconnect UI)

IProject.Maui/                  <- shell only
  MainPage.xaml                 (9 lines, hosts BlazorWebView)
  wwwroot/index.html            (the host page for the WebView)
```

---

## Requirements

- .NET SDK **11.0.100+** (`global.json` pins the feature band)
- `dotnet workload install maui` for the desktop/mobile head
- Android: `dotnet workload install maui-android`, JDK 17, and an Android SDK
- Optional: Radzen Blazor Studio for designing pages visually

## Run

```bash
# browser
dotnet run --project IProject.Web

# Windows desktop
dotnet build IProject.Maui -f net11.0-windows10.0.19041.0
./IProject.Maui/bin/Debug/net11.0-windows10.0.19041.0/win-x64/IProject.Maui.exe

# Android (needs the workload + SDK above)
dotnet build IProject.Maui -f net11.0-android
```

---

## Where to add UI

**Put every component in `IProject.Shared/Components/`.** That is the only place where a
page is visible to both hosts at the same time.

Adding a page is just a `.razor` file with `@page "/route"` — routing is automatic, because
`Routes.razor` scans the shared assembly.

Two things must stay host-side, and both already are:

| File | Why it cannot be shared |
|---|---|
| `IProject.Web/Components/App.razor` | It is the `<html>` document; MAUI uses `wwwroot/index.html` instead |
| `IProject.Web/Components/Layout/ReconnectModal.razor` | Blazor Server circuit reconnection — meaningless in a WebView |

---

## Design rules this template enforces

1. **Server-only code fails to compile, not on a device.** `IProject.Shared` is a real
   `ProjectReference`, not a copied file set, so `HttpContext`, `IHttpContextAccessor` or
   `@rendermode InteractiveServer` are compile errors here rather than crashes on Android.

2. **Keep MAUI XAML near zero.** Radzen Blazor Studio has **no MAUI support and no XAML
   designer** — it edits `.razor` files only. Every XAML control you add is UI that has no
   web equivalent and breaks the "one UI, two hosts" property. `MainPage.xaml` is a shell on
   purpose.

3. **Static assets live in `IProject.Web/wwwroot`.** `IProject.Maui` maps that folder into its
   own `wwwroot` at build time (`css`, `images`, `favicon`), so Radzen Studio edits apply to
   both apps with no copying. `index.html` is the sole exception and stays local.

4. **Platform divergence goes behind DI**, not inside `.razor` files. Theme storage is the
   existing example: the browser host registers `AddRadzenCookieThemeService`, the MAUI host
   registers nothing. (Radzen's JS keeps the choice in `localStorage`, which WebView2
   persists, so day/night survives restart on desktop anyway.)

---

## How the wiring works

`IProject.Web/Program.cs` — endpoint routing only scans the root component's assembly by
default, so the shared assembly must be registered explicitly or **every route returns 404**:

```csharp
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode()
   .AddAdditionalAssemblies(typeof(Routes).Assembly);
```

`IProject.Maui/MainPage.xaml.cs` mounts two root components into the WebView: `RadzenTheme`
(so the theme `<link>` exists and `ThemeService` is initialised) and `Routes`.

`Radzen.Blazor` is pinned to **13.4.0** in all three projects. Change it in all three together.

---

## Known gaps

- **Android is untested** — the target and workload plumbing are correct but no APK has been
  run on a device or emulator here.
- **No CI** — the highest-value addition would be a build matrix (web + Windows + Android).
- **No license file** — add one before publishing if you intend others to reuse this.

---

## Credits

Built on [Radzen.Blazor](https://github.com/radzenhq/radzen-blazor) (MIT).
