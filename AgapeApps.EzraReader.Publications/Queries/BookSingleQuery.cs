namespace AgapeApps.EzraReader.Publications.Queries;

public sealed class BookSingleQuery(BookID BookID)
    : IRequest<Book>
{
    public BookID BookID { get; } = BookID;
}

internal sealed class BookSingleQueryHandler(
    IBookRepository repository)
    : IRequestHandler<BookSingleQuery, Book>
{
    public async Task<Book> Handle(
        BookSingleQuery request,
        CancellationToken cancellationToken)
    {
        var entity = repository.Get(request.BookID.Value);

        var result = entity?.ToDomain();

        return result;
    }
}