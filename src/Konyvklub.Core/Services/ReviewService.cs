using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Services;

public class ReviewService(LibraryData data, IClock clock)
{
    public Review Rate(Member member, string bookId, int rating, string? comment)
    {
        var book = data.FindBook(bookId) ?? throw new BusinessRuleException("Nincs ilyen könyv.");
        if (rating < 1 || rating > 10)
            throw new BusinessRuleException("Az értékelés 1 és 10 között lehet.");
        comment = comment?.Trim() ?? "";
        var now = clock.Now();

        var existing = data.Reviews.Find(r => r.BookId == book.Id && r.MemberId == member.Id);
        if (existing is not null)
        {
            existing.Update(rating, comment, now);
            return existing;
        }
        var review = new Review(rating, comment, now) { Id = data.NewId("REV"), BookId = book.Id, MemberId = member.Id };
        data.Reviews.Add(review);
        return review;
    }

    public List<Review> OfBook(string bookId) =>
        data.Reviews.Where(r => r.BookId == bookId).OrderByDescending(r => r.Timestamp).ToList();

    public List<Review> OfMember(Member member) =>
        data.Reviews.Where(r => r.MemberId == member.Id).OrderByDescending(r => r.Timestamp).ToList();

    public double? Average(string bookId)
    {
        var ratings = data.Reviews.Where(r => r.BookId == bookId).Select(r => r.Rating).ToList();
        return ratings.Count == 0 ? null : ratings.Average();
    }
}
