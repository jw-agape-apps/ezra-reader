namespace AgapeApps.EzraReader.Styles;

public class TransparentSelectionListView : ListView
{
    public TransparentSelectionListView()
    {
        BackgroundColor = Themes.GetColor(ThemeKey.GrayBg);
        //SelectionBackground = Colors.Transparent;
        //ScrollBarVisibility = ScrollBarVisibility.Never;
        VerticalOptions = LayoutOptions.Fill;
    }
}
