namespace AgapeApps.EzraReader;

internal class AppShell : Shell
{
    public AppShell(
        HomePage homePage,
        BiblePage biblePage,
        BooksPage booksPage,
        LiteraturePage literaturePage,
        HelpPage settingsPage,
        IServiceProvider serviceProvider)
    {
        Log.Information($"Initialize {GetType().Name}.");

        FlyoutBehavior = FlyoutBehavior.Disabled;

        Routing.RegisterRoute(nameof(ReaderPage), typeof(ReaderPage));
        Routing.RegisterRoute(nameof(SelectPublicationPage), typeof(SelectPublicationPage));
        Routing.RegisterRoute(nameof(SelectWatchtowerPage), typeof(SelectWatchtowerPage));

        CreateTabbar(homePage, biblePage, booksPage, literaturePage, settingsPage);
    }

    private void CreateTabbar(
        HomePage homePage,
        BiblePage biblePage,
        BooksPage booksPage,
        LiteraturePage literaturePage,
        HelpPage settingsPage)
    {
        Items.Add(new TabBar
        {
            Items =
            {
                CreateTab("Home", icon: "home.png", homePage),
                CreateTab("Bible", icon: "", biblePage),
                CreateTab("Books", icon: "", booksPage),
                CreateTab("Literature", icon: "", literaturePage),
                CreateTab("Help", icon: "", settingsPage)
            },
        });
        return;

        ShellContent CreateTab(string title, string icon, BaseContentPage contentPage) => new()
        {
            Title = title,
            //Icon = icon,
            ContentTemplate = new DataTemplate(() => contentPage),
            Route = title.ToLower()
        };
    }
}
