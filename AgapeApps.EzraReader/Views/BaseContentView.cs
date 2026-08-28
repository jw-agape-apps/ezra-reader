namespace AgapeApps.EzraReader.Views;

internal abstract class BaseContentView(IMediator mediator) : ContentView
{
    protected IMediator Mediator { get; set; } = mediator;
}
