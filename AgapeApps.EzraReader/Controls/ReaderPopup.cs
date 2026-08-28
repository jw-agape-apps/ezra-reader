namespace AgapeApps.EzraReader.Controls;

public class ReaderPopup : SfPopup
{
    public ReaderPopup()
    {
        PopupStyle = new PopupStyle
        {
            HasShadow = true,
            CornerRadius = 20,
            PopupBackground = Color.FromArgb("#FFFFFF")
        };
    }
}

public class ReaderPopupMainGrid : Grid
{
    public ReaderPopupMainGrid()
    {
        RowDefinitions = Rows.Define(Auto, Star, Auto);
        Children.Add(new HorizontalSeparator());
    }

    public View Content
    {
        get; set
        {
            field = value;
            Children.Add(new ScrollView
            {
                Padding = new Thickness(24, 0),
                Margin = new Thickness(0, 10, 0, 0),
                Content = value
            }
            .Row(1));
        }
    }

    public View Footer
    {
        get; set
        {
            field = value;
            Children.Add(value.Row(2));
        }
    }
}
