# D19 - Hot Reload

A demonstration single-window app with Hot Reload, using the helpers provided by WPFX.

## Purpose

This project demonstrates rebuilding the `MainWindow` UI while the application is running and visually exploring WPF layout, colors, and controls.

## WPFX Hot Reload hook

The constructor first builds the window's initial content.

`AddHotReload(this, Build)` opts-in to Hot Reload by registering the window instance and `Build()` method so WPFX can recreate its content when Visual Studio applies an edit.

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

### Optional: apply Hot Reload on save

For the quickest feedback, also check **Apply on file save** on the same Options page. While the app is running under the debugger, saving an applicable code edit applies Hot Reload automatically. With this option off, save the edit and then click the **Hot Reload** flame icon (or press **Alt+F10**) to apply it.

![Visual Studio 2026 Hot Reload options with Apply on file save enabled](Images/img1.2.png)

## Hot Reload walkthrough

1. Open `D19_HotReload` in Visual Studio and press **Start Debugging** (F5).
2. Arrange Visual Studio and the running app side by side using Windows 11 Snap Layouts:
    - Hover over the app window's **Maximize/Restore** button.
    - Choose the left-half layout from the snap menu.
    - Place Visual Studio on the right.
3. In Visual Studio's **Output** pane (bottom-left), select **Hot Reload** in the **Show output from** list. This keeps the Hot Reload messages separate from the noisier general Debug output.

The first walkthrough screenshot shows the app, Visual Studio, the Windows 11 snap menu, and the Hot Reload output pane:

![App and Visual Studio snapped side by side with the snap menu and Hot Reload output visible](Images/img2.1.png)

4. In `MainWindow.cs`, find `Build()` and change the background assigned to `x.Background`. The initial version uses the light green brush:

```csharp
x.Background = Brushes.LightGreen;
//x.Background = BuildRadialGradientBrush();
//x.Background = BuildLinearGradientBrush();
```
The app starts with a light green background:

![The running app with a light green background](Images/img2.2.png)

5. Try an alternative background brush by commenting out the `Brushes.LightGreen` assignment and uncommenting `BuildRadialGradientBrush()`.
    - Save the file using either the **Save** icon or **Ctrl+S**. If **Apply on file save** is enabled, Hot Reload applies the edit automatically
    - Otherwise, click the Hot Reload flame icon or press **Alt+F10**.
6. Confirm the new background appears in the app window. 
    - The Hot Reload output pane should report **“Code changes were successfully applied.”** 
    - The button-click counter should retain its value after the UI is rebuilt.

The background brush changes to a blue radial gradient with a bright center:

![The running app with the radial gradient background](Images/img2.3.png)

7. Try another alternative background brush by commenting out `BuildRadialGradientBrush()` and uncommenting `BuildLinearGradientBrush()`.
    - Save the file using either the **Save** icon or **Ctrl+S**. If **Apply on file save** is enabled, Hot Reload applies the edit automatically
    - Otherwise, click the Hot Reload flame icon or press **Alt+F10**.

The background brush changes to a linear gradient with a vertical rainbow of colors:

![The running app with the linear rainbow gradient background](Images/img2.4.png)
