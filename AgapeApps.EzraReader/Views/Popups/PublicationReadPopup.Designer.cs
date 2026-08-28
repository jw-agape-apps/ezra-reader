namespace AgapeApps.EzraReader.Views.Popups;

internal sealed partial class PublicationReadPopup
{
    private void InitializeComponent()
    {
        base.ReaderPopup = new ReaderPopup
        {
            WidthRequest = 150,
            HeightRequest = 100,
            AutoSizeMode = PopupAutoSizeMode.Both,
            ShowHeader = true,
            ShowFooter = false,
            ShowCloseButton = false,
            HeaderTitle = "Unpacking Publication", 
            ContentTemplate = new DataTemplate(() =>
            new Grid
            {
                new Label { Text = "Status" }
                    .CenterVertical()
                    .Margin(new Thickness(0)),
            })
        };
    }
}