namespace AgapeApps.EzraReader.Pages;

internal sealed partial class HelpPage
{
    private void InitializeComponent()
    {
        Content = new VerticalStackLayout
        {
            new SfTabView
            {
                TabBarHeight = 40,
                TabBarBackground = Colors.LightGray,
                TabBarPlacement = TabBarPlacement.Top,
                Items =
                {
                    new SfTabItem
                    {
                        Header = "Help",
                        Content = _helpMainView,
                    },
                    new SfTabItem
                    {
                        Header = "Settings",
                        Content = _helpSettingsView,
                    },
                    new SfTabItem
                    {
                        Header = "About",
                        Content = _helpAboutView,
                    }
                }
            },
        };
    }

    private HelpMainView _helpMainView;
    private HelpSettingsView _helpSettingsView;
    private HelpAboutView _helpAboutView;
}