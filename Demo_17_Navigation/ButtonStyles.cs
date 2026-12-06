using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Demo_17_Navigation;

public static class ButtonStyles
{
    public static ResourceDictionary Build()
    {
        var visualTree = FrameworkElementFactoryX<Border>(
            name: "PART_Border",
            setters: [
                SetterX(Border.BackgroundProperty, TemplateBindingX(Border.BackgroundProperty)),
                SetterX(Border.CornerRadiusProperty, TemplateBindingX(Border.CornerRadiusProperty)),
                SetterX(Border.PaddingProperty, TemplateBindingX(Control.PaddingProperty)),
            ],
            children: [
                FrameworkElementFactoryX<ContentPresenter>(
                    name: "PART_Presenter",
                    setters: [
                        SetterX(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center),
                        SetterX(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center),
                    ]
                )
            ]
        );

        var controlTemplate = ControlTemplateX<Button>(
            visualTree: visualTree,
            triggers: [
                TriggerX(
                    property: UIElement.IsMouseOverProperty,
                    value: true,
                    setters: [
                        SetterX(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(20,96,96,96)), targetName: "PART_Border"),
                    ]
                ),
                TriggerX(
                    property: Button.IsPressedProperty,
                    value: true,
                    setters: [
                        SetterX(Border.BackgroundProperty,  new SolidColorBrush(Color.FromArgb(40,38,100,235)), targetName: "PART_Border"),
                    ]
                ),
                TriggerX(
                    property: UIElement.IsEnabledProperty,
                    value: false,
                    setters: [
                        SetterX(Button.OpacityProperty,  0.25),
                    ]
                )
            ]
        );

        var ghostButtonStyle = StyleX<Button>(
            setters: [
                SetterX(Border.BackgroundProperty, Brushes.Transparent),
                SetterX(Control.ForegroundProperty, Brushes.Black),
                SetterX(Border.CornerRadiusProperty, CornerRadiusX(4)),
                SetterX(Control.CursorProperty, Cursors.Hand),

                SetterX(Control.TemplateProperty, controlTemplate),
            ]
        );

        ResourceDictionary dict = new ResourceDictionary();
        dict.Add("GhostButton", ghostButtonStyle);          // KEY: String

        return dict;
    }
}
