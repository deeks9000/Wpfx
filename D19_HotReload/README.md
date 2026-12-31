# D19 - Hot Reload

Demonstration app with Hot Reload. Single-window application built with WPFX.

## Purpose

This project demonstrates rebuilding the `MainWindow` UI while the application is running and visually exploring WPF layout, colors, and controls.

## WPFX Hot Reload hook

Each constructor builds the initial content.

`AddHotReload(this, Build)` is the opt-in method for Hot Reload: it registers the `ContentControl` host and its `Build()` method with WPFX, allowing the host’s content to be recreated when Visual Studio applies an edit.

`Window` and `UserControl` are valid hosts since they both derive from `ContentControl`.

#### `MainWindow` constructor
```csharp
public MainWindow()
{
    Title = "Demo 19 Hot Reload";
    WindowStartupLocation = WindowStartupLocation.CenterScreen;
    Width = 600;
    Height = 400;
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
2. In **Solution Explorer**, right-click **D19_HotReload** and select **Set as Startup Project**.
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

1. Start `D19_HotReload` with **F5**. The app opens with its light green background.
2. Arrange Visual Studio and the running app side by side using Windows 11 Snap Layouts:
   - Hover over the app window's **Maximize/Restore** button.
   - Choose the highlighted left/right split layout, then place the app on the left and Visual Studio on the right.
3. In Visual Studio's **Output** pane (at bottom-left), select **Hot Reload** in the **Show output from** list.

The app starts on the `MainWindow`. The following screenshots show the Windows 11 left/right Snap Layout menu and the app snapped beside Visual Studio:

![D19 app window with the highlighted left/right Snap Layout menu open and Visual Studio visible](Images/img2.1.png)

4. In `MainWindow.cs`, find `Build()` and change the background assigned to `x.Background`. The initial version uses the light green brush:

```csharp
x.Background = Brushes.LightGreen;
//x.Background = BuildRadialGradientBrush();
//x.Background = BuildLinearGradientBrush();
```
The app starts with a light green background:

![The running app with a light green background](Images/img2.2.png)

5. Try an alternative background brush by commenting out the `Brushes.LightGreen` assignment and uncommenting `BuildRadialGradientBrush()`.
    - Save the file using either the **Save** icon or **Ctrl+S**. If **Apply on file save** is enabled, Hot Reload applies the edit automatically.
    - Otherwise, click the Hot Reload flame icon or press **Alt+F10**.
6. Confirm the new background appears in the app window.
    - The Hot Reload output pane should report **“Code changes were successfully applied.”**
    - The button-click counter should retain its value after the UI is rebuilt.

The background brush changes to a blue radial gradient with a bright center:

![The running app with the radial gradient background](Images/img2.3.png)

7. Try another alternative background brush by commenting out `BuildRadialGradientBrush()` and uncommenting `BuildLinearGradientBrush()`.
    - Save the file using either the **Save** icon or **Ctrl+S**. If **Apply on file save** is enabled, Hot Reload applies the edit automatically.
    - Otherwise, click the Hot Reload flame icon or press **Alt+F10**.

The background brush changes to a linear gradient with a vertical rainbow of colors:

![The running app with the linear rainbow gradient background](Images/img2.4.png)
