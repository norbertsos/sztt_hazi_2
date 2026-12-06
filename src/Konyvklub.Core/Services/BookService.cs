using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Services;

public class BookService(LibraryData data, IClock clock)
{
    public List<Book> All() => data.Books.OrderBy(b => b.Title).ToList();

    public List<Category> Categories() => data.Categories.OrderBy(c => c.Name).ToList();

    public Book Add(BookInput input)
    {
        var (title, author, isbn) = Check(input, null);
        var book = new Book
        {
            Id = data.NewId("B"),
            Title = title,
            Author = author,
            Isbn = isbn,
            PublishedYear = input.PublishedYear,
            CategoryId = input.CategoryId,
        };
        data.Books.Add(book);
        return book;
    }

    public void Update(string bookId, BookInput input)
    {
        var book = data.FindBook(bookId) ?? throw new BusinessRuleException("Nincs ilyen könyv.");
        var (title, author, isbn) = Check(input, book);
        book.Title = title;
        book.Author = author;
        book.Isbn = isbn;
        book.PublishedYear = input.PublishedYear;
        book.CategoryId = input.CategoryId;
    }

    public void Deactivate(string bookId)
    {
        var book = data.FindBook(bookId) ?? throw new BusinessRuleException("Nincs ilyen könyv.");
        if (!book.Active)
            throw new BusinessRuleException("A könyv már inaktív.");
        book.Deactivate();
    }

    private (string Title, string Author, string Isbn) Check(BookInput input, Book? current)
    {
        string title = Guard.Text(input.Title, "cím");
        string author = Guard.Text(input.Author, "szerző");
        string isbn = Guard.Text(input.Isbn, "ISBN");
        if (!IsbnRules.IsValid(isbn))
            throw new BusinessRuleException("Az ISBN 10 vagy 13 számjegyből áll.");
        string normalized = IsbnRules.Normalize(isbn);
        if (data.Books.Any(b => b != current && IsbnRules.Normalize(b.Isbn) == normalized))
            throw new BusinessRuleException("Már van könyv ezzel az ISBN-nel.");
        if (input.PublishedYear < 1 || input.PublishedYear > clock.Now().Year)
            throw new BusinessRuleException("A kiadási év nem lehet jövőbeli.");
        var category = data.FindCategory(input.CategoryId) ?? throw new BusinessRuleException("Nincs ilyen kategória.");
        if (!category.Active && current?.CategoryId != category.Id)
            throw new BusinessRuleException("Inaktív kategória nem választható.");
        return (title, author, isbn);
    }
}
