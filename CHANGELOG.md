# Changelog

All notable changes to this project are documented here.

## 0.1.0-alpha.17 — 2026-12-31

### Highlights
- Add `D19_HotReload`, a single-window demo showing the `AddHotReload(this, Build)` opt-in and rebuilding window content after Visual Studio applies edits
- Add `D20_HotReload2`, a multi-view `ShellWindow` demo showing Hot Reload updates to the shell layout and individual views
- Documentation for Hot Reload: setup with Visual Studio 2026, debugging options, walkthrough and screenshots

### Features
- WPFX: Add Hot Reload functionality and an assembly-level `MetadataUpdateHandler` attribute

## Maintenance — 2026-12-26

### Highlights
- Refactor/simplify the demo project names using the format: `Dnn_ProjectName`

### Tidy-up actions
The old name style demo project folders can be safely removed using either of the following methods:

#### Option 1 – Windows File Explorer

Manually locate and delete the obsolete demo folders using Windows File Explorer.


#### Option 2 – `git clean`

Open a terminal at the repository root.

To preview what will be deleted before actually removing anything:
```
git clean -ndx Demo_01_Simple Demo_02_Grid Demo_03_GridSplitter Demo_04_ComboBox Demo_05_MVVM Demo_06_TwoWayMVVM Demo_07_Style Demo_08_FluentTheme Demo_09_SkiaChart Demo_10_SkiaAnimation Demo_11_ControlTemplate Demo_12_Triggers Demo_13_EventAnimations Demo_14_DataTemplate Demo_15_DataTemplate2 Demo_16_DynamicContent Demo_17_Navigation Demo_18_Canvas
```

To delete the obsolete demo folders:
```
git clean -fdx Demo_01_Simple Demo_02_Grid Demo_03_GridSplitter Demo_04_ComboBox Demo_05_MVVM Demo_06_TwoWayMVVM Demo_07_Style Demo_08_FluentTheme Demo_09_SkiaChart Demo_10_SkiaAnimation Demo_11_ControlTemplate Demo_12_Triggers Demo_13_EventAnimations Demo_14_DataTemplate Demo_15_DataTemplate2 Demo_16_DynamicContent Demo_17_Navigation Demo_18_Canvas
```


## 0.1.0-alpha.16 — 2026-12-23

### Highlights
- Add `Demo_18_Canvas`, demonstrating Canvas drag behaviors, MVVM bindings and position updates, polylines, and Bezier paths

### Features
- WPFX: Add `CanvasX` helper

## 0.1.0-alpha.15 — 2026-12-11

### Highlights
- Add `Demo_17_Navigation`, dependency-injected view navigation, back navigation, and navigation parameters
- Improve and tidy the WPFX demo layouts

### Features
- WPFX: Refactor `SolidColorBrushX` and `StringBrushX` helpers

## 0.1.0-alpha.14 — 2026-10-07

### Highlights
- Add `Demo_16_DynamicContent`, lazy-load and switch content layout using a `ContentControl` to host the UI sub-trees

### Features
- WPFX: Add `ContentControlX` and `FontFamilyX` helpers

## 0.1.0-alpha.13 — 2026-09-27

### Highlights
- `Demo_05_MVVM`: Demonstrate a `TextBox` `KeyBinding` that executes a ViewModel command when the **Enter** key is pressed

### Features
- WPFX: Add `KeyBindingX` helper

## 0.1.0-alpha.12 — 2026-09-12

### Highlights
- `Demo_14_DataTemplate`: Improve `DataTemplate` using a `Grid`
- Logic tidy-ups for `Demo_03_GridSplitter` and other uses of `GridSplitterX`

### Features
- WPFX: Revise `FrameworkElementFactoryX` type constraint as `DependencyObject`, to support `RowDefinition` and `ColumnDefinition` for `Grid`
- WPFX: Add `RelativeSourceX` helper
- WPFX: Logic simplifications using `Array.Empty` pattern

## 0.1.0-alpha.11 — 2026-09-05

### Highlights
- `DataTemplate` demo apps: `Demo_14_DataTemplate` & `Demo_15_DataTemplate2`
- Better organised and easier to read fragments of UI sections with their own `BuildXyz()` function, called from within the main UI tree
- Simplify the Triggers / EventAnimations demo apps
- Improve local window resources with strong type returning functions rather than use a local `ResourceDictionary`

### Features
- WPFX: Add `DataTemplateX`


## 0.1.0-alpha.10 — 2026-08-26

### Highlights
- Simplify function name for additional WPFX helpers: `WpfxAdditions(...)`

### Breaking change
- Switch to **.NET 10**


## 0.1.0-alpha.9 — 2026-08-16

### Highlights
- Add project: `Demo_12_Triggers`

### Features
- WPFX: Add `StyleX` triggers, `EventTriggerX`, `BeginStoryboardX`, `BeginAnimationX` etc


## 0.1.0-alpha.8 — 2026-08-06

### Highlights
- Separate stages for clarity when building a Visual Tree, `ControlTemplate` and `Style` using WPFX

### Features
- WPFX: Add `Transform` types, space savings using expression-bodied members
- `Demo_07_Style` & `Demo_11_ControlTemplate` logic improvements and tidy-ups


## 0.1.0-alpha.7 — 2026-08-05

### Highlights
- **Breaking change:** Simplify `Grid` extension methods for adding rows and columns, removing the `DefinitionX` suffix
- Rationale: `Grid.AddRow()` and `Grid.AddColumn()` are _extension_ methods that do not clash with the existing WPF framework, therefore the `X` suffix is not required

### Breaking Changes
- Rename `AddRowDefinitionX()` -> `AddRow()`
- Rename `AddColumnDefinitionX()` -> `AddColumn()`

### Features
- `Demo_08_FluentTheme` logic improvements, and suppress warning moved to `csproj`


## 0.1.0-alpha.6 — 2026-08-02

### Highlights
- WPFX helper API cleaned and standardized (generic `FrameworkElementX` factory; many helpers added/normalized)
- Improve binding support for `BindingX`. Also includes `MultiBindingX`

### Features
- `PathStringX`: expression-to-path-string conversion, e.g. "ViewModel.SelectedCat.Type"
- MVVM demo apps revise to showcase the new binding features