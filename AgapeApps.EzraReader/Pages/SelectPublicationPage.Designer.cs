namespace AgapeApps.EzraReader.Pages;

internal sealed partial class SelectPublicationPage
{
    private void InitializeComponent()
    {
        Content = new VerticalStackLayout
        {
            new Label { Text = "Select a publication", FontAttributes = FontAttributes.Bold },

            _publicationListView
        };
    }

    private PublicationListView _publicationListView;
}
