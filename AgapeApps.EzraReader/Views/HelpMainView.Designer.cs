namespace AgapeApps.EzraReader.Views;

internal sealed partial class HelpMainView
{
    private void InitializeComponent()
    {
        Content = new VerticalStackLayout
        {
            new Label { Text = "Why does it sometimes take a while for the content of a publication to become visible?" },
            new Label { Text = "In accordance with jw.org’s terms of use, texts cannot be stored in a database. Therefore, the application must open and parse a locally stored EPUB file, which may cause a delay when loading Bible texts." }
        };
    }
}
