namespace AgapeApps.EzraReader.Controls;

internal sealed class IconLabel : Label
{
    public IconLabel()
    {
        TextColor = Themes.GetColor(ThemeKey.Gray600);
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;

        if (IconDefinition != null)
        {
            Text = IconDefinition.Source;
            FontFamily = IconDefinition.FontFamily;
            FontSize = IconDefinition.Size;
        }
    }

    public IconLabel(IconDefinition iconDefinition) : this() =>
        IconDefinition = iconDefinition;

    public IconDefinition IconDefinition
    {
        get; set
        {
            field = value;
            if (value == null) return;
            Text = value.Source;
            FontFamily = value.FontFamily;
            FontSize = value.Size;
        }
    }
}
