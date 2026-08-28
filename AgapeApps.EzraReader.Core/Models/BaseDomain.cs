namespace AgapeApps.EzraReader.Core.Models;

public abstract class BaseDomain<TID> 
    : IDomainModel<TID>
{
    public TID ID
    {
        get => _id;
        set => _id = value;
    }

    private TID _id = DefaultID;

    private static TID DefaultID => (TID)typeof(TID)
        .GetMethod("New")?
        .Invoke(null, null)!;
}
