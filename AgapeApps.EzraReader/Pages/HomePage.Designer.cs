namespace AgapeApps.EzraReader.Pages;

internal sealed partial class HomePage
{
    private void InitializeComponent()
    {
        Content = new VerticalStackLayout
        {
            ReaderBorder.Create(new VerticalStackLayout
            {
                new Label { Text = "WordRead can be helpful with" },

                new SfAccordion
                {
                    Items =
                    {
                        new AccordionItem
                        {
                            Header = new ExplanationHeader("ADHD"),
                            Content = new ExplanationLayout
                            {
                                new Label { Text = "Uitleg ADHD" }
                            }
                        },
                        new AccordionItem
                        {
                            Header = new ExplanationHeader("Dyslexia"),
                            Content = new ExplanationLayout
                            {
                                new Label { Text = "Uitleg Dyslexia" }
                            }
                        },
                        new AccordionItem
                        {
                            Header = new ExplanationHeader("Speed Reading"),
                            Content = new ExplanationLayout
                            {
                                new Label { Text = "Uitleg Speed Reading" }
                            }
                        },
                    }
                }
            }),
        };
    }

    private sealed class ExplanationHeader : Grid
    {
        public ExplanationHeader(string title)
        {
            HeightRequest = 48;
            Children.Add(new Label
            {
                Text = title,
                CharacterSpacing = 0.25,
                FontFamily = "Roboto-Regular",
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                Margin = new Thickness(16, 14, 0, 14)
            });
        }
    }

    private sealed class ExplanationLayout : VerticalStackLayout
    {
        public ExplanationLayout()
        {
            BackgroundColor = Color.FromArgb("#f4f4f4");
            Margin = new Thickness(20, 10, 20, 10);
            Spacing = 20;
        }
    }
}
