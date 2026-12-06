namespace Konyvklub.Core.Services;

public record ClubStat(string ClubName, int ConfirmedCount);

public record BookStat(string Title, double Average, int Count);
