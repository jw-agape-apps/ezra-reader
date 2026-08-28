namespace AgapeApps.EzraReader.Core.Models;

public interface IDomainModel<TID>
{
    TID ID { get; set; }
}