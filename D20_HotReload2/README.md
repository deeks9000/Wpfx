# D20 - Hot Reload 2: ShellWindow and multiple Views

Demonstration app with Hot Reload. Shell-window application with multiple views built with WPFX.

## Purpose

This project demonstrates Hot Reload in a single `ShellWindow` that hosts multiple navigable views.

The navigation bar switches between **Alpha**, **Bravo**, **Charlie**, and **Delta** views. The back button returns to the previous view.

Each of the **Alpha**, **Bravo**, **Charlie**, and **Delta** views has a Home button that navigates directly to **Home** view.

## WPFX Hot Reload hook

Each constructor builds the initial content.

`AddHotReload(this, Build)` is the opt-in method for Hot Reload: it registers the `ContentControl` host and its `Build()` method with WPFX, allowing the host’s content to be recreated when Visual Studio applies an edit.

`Window` and `UserControl` are valid hosts since they both derive from `ContentControl`.

#### `ShellWindow` constructor
```csharp
public ShellWindow(IServiceProvider serviceProvider, INavigationService navigationService)
{
    _serviceProvider = serviceProvider;
    _navigationService = navigationService;

    Width = 800;
    Height = 500;
    WindowStartupLocation = WindowStartupLocation.CenterScreen;
    Title = "Demo 20 Hot Reload Views";
    Content = Build();

    AddHotReload(this, Build);
}
```

#### `AlphaView` constructor
```csharp
 public AlphaView(AlphaViewModel vm, INavigationService navigationService)
 {
     _vm = vm;
     _navigationService = navigationService;

     DataContext = _vm;
     Content = Build();

     AddHotReload(this, Build);
 }
```

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio 2026

## Open and run in Visual Studio 2026

1. Open the `Wpfx` solution in Visual Studio 2026.
2. In **Solution Explorer**, right-click **D20_HotReload2** and select **Set as Startup Project**.
3. Press **F5** or select **Start Debugging** to build and launch the app.

## Hot Reload Options

In Visual Studio 2026, open **Tools → Options → Debugging → .NET / C++ Hot Reload**.

- Make sure **Enable Hot Reload** is checked.
- **Logging verbosity** can stay at **Minimal** to keep the Hot Reload output easier to scan.
- The **Automatically apply changes on continue** and **Warn about stale code** options are marked **Native only**; they are not required for this WPF/.NET walkthrough.
- **Enable when not debugging** is optional; this walkthrough starts the app under the debugger.

![Basic Visual Studio 2026 Hot Reload options](Images/img1.1.png)

### Optional: Hot Reload _Apply on file save_

While the app is running under the debugger, the option **Apply on file save** controls how Visual Studio applies code edits:

- **Unchecked:** Save your code edit, then click the **Hot Reload** flame icon or press **Alt+F10** to apply it.
- **Checked:** Saving an applicable code edit applies it automatically.

![Visual Studio 2026 Hot Reload options with Apply on file save enabled](Images/img1.2.png)

## Hot Reload walkthrough

1. Start `D20_HotReload2` with **F5**. The app opens to **Home**. Use the top navigation buttons to open **Alpha**, **Bravo**, **Charlie**, or **Delta**; use the back button to return through navigation history.
2. Arrange the app and Visual Studio side by side with Windows 11 Snap Layouts:
   - Hover over the app window's **Maximize/Restore** button.
   - Choose the highlighted left/right split layout, then place the app on the left and Visual Studio on the right.
3. In Visual Studio's **Output** pane (at bottom-left), select **Hot Reload** in the **Show output from** list.

The app starts on the `ShellWindow`, and navigates to the **Home** view by default. The following screenshot shows the Windows 11 left/right Snap Layout menu:

![D20 Home window with the Windows 11 left/right Snap Layout menu open](Images/img2.1.png)

The app window snapped beside the Visual Studio window:

![D20 Home window snapped beside Visual Studio](Images/img2.2.png)

### Hot Reload an individual view

1. Navigate to **Alpha** view.
2. In `Views\AlphaView.cs`, within the `Build()` method, find the root `Grid` configure section and change the background from `Brushes.Gold` to `Brushes.LightYellow`.
3. Save using the **Save** icon or **Ctrl+S**. If **Apply on file save** is enabled, Hot Reload applies the edit automatically; otherwise, click the Hot Reload flame icon or press **Alt+F10**.
4. Confirm the **Alpha** view changes color and the Hot Reload output reports **“Code changes were successfully applied.”**

![Alpha view with its original gold background](Images/img2.3.png)

![Alpha view with the updated light yellow background and Hot Reload output](Images/img2.4.png)

### Hot Reload the shell layout

1. In Visual Studio, select the `ShellWindow.cs` tab.

![ShellWindow before the content margin is applied](Images/img2.5.png)

2. In `ShellWindow.cs`, find `BuildContentControl()` and uncomment `x.Margin = ThicknessX(20);`.
3. Save and apply the UI change.
    - The shell layout content area gains a margin.
    - NOTE: Rebuilding the shell creates a new `ContentControl` host, so the app returns to **Home** view via the `Loaded` event.

![ShellWindow after Hot Reload applies the content margin](Images/img2.6.png)

### Hot Reload another view

1. Navigate to **Delta** view.

![Delta view with its original lime green background](Images/img2.7.png)

2. In `Views\DeltaView.cs`, within the `Build()` method, find the root `Grid` configure section and change the background from `Brushes.LimeGreen` to `Brushes.LightGreen`.
3. Save and apply the UI change.
    - The **Delta** view updates.
    - The shell and navigation remain in place.

![Delta view with the updated light green background and Hot Reload output](Images/img2.8.png)
