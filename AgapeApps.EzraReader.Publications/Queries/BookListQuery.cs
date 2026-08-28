namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class BookListQuery(
    PublicationID publicationID)
    : IRequest<List<Book>>
{
    public PublicationID PublicationID { get; set; } = publicationID;
}

internal sealed class BookListQueryHandler(
    IBookRepository repository)
    : IRequestHandler<BookListQuery, List<Book>>
{
    public async Task<List<Book>> Handle(
        BookListQuery request,
        CancellationToken cancellationToken)
    {
        var books = repository
            .GetAll(request.PublicationID)
            .Select(e => e.ToDomain())
            .OrderBy(b => b.Number)
            .ToList();

        return books;
    }
}
