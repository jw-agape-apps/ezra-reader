namespace AgapeApps.EzraReader.Publications.ImportHandlers;

[AttributeUsage(AttributeTargets.Class)]
internal sealed class HandlerOrderAttribute(int order) : Attribute
{
    public int Order { get; } = order;
}

internal static class HandlerOrderResolver
{
    public static int GetOrder(IImportHandler handler)
    {
        var attribute = handler.GetType()
            .GetCustomAttributes(typeof(HandlerOrderAttribute), false)
            .FirstOrDefault() as HandlerOrderAttribute;

        return attribute?.Order ?? int.MaxValue;
    }
}