namespace Konyvklub.Core.Services;

public record EventFilter(string? ClubId = null, string? BookId = null, DateOnly? From = null, DateOnly? To = null);

public record NewEvent(string ClubId, string BookId, string Title, DateTime DateTime, string Location, int MaxCapacity, DateTime Deadline);

public record BookInput(string Title, string Author, string Isbn, int PublishedYear, string CategoryId);
