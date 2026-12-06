using System.Text.Json;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Data;

public class JsonDataLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly DataValidator _validator = new();

    public LibraryData Load(string path)
    {
        if (!File.Exists(path))
            throw new DataLoadException($"A fájl nem található: {path}");
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataLoadException($"A fájl nem olvasható: {ex.Message}");
        }
        return LoadFromString(json);
    }

    public LibraryData LoadFromString(string json)
    {
        FileDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<FileDto>(json, Options);
        }
        catch (JsonException ex)
        {
            string where = ex.Path is null ? "" : $" ({ex.Path}, {ex.LineNumber + 1}. sor)";
            throw new DataLoadException($"Hibás JSON{where}: rossz szintaxis vagy rossz típusú érték.");
        }
        if (dto is null)
            throw new DataLoadException("A fájl üres.");

        var errors = new List<string>();
        var data = Map(dto, errors);
        if (errors.Count == 0)
            errors.AddRange(_validator.Check(data));
        if (errors.Count > 0)
            throw new DataLoadException(errors);
        return data;
    }

    private static LibraryData Map(FileDto dto, List<string> errors)
    {
        var data = new LibraryData();

        foreach (var (x, i) in List(dto.Categories, "categories", errors))
        {
            var f = new Fields("categories", i, x.CategoryId, errors);
            string id = f.Text(x.CategoryId, "categoryId"), name = f.Text(x.Name, "name");
            bool active = f.Value(x.Active, "active");
            if (f.Ok) data.Categories.Add(new Category { Id = id, Name = name, Active = active });
        }

        foreach (var (x, i) in List(dto.Books, "books", errors))
        {
            var f = new Fields("books", i, x.BookId, errors);
            string id = f.Text(x.BookId, "bookId"), title = f.Text(x.Title, "title"), author = f.Text(x.Author, "author");
            string isbn = f.Text(x.Isbn, "isbn"), categoryId = f.Text(x.CategoryId, "categoryId");
            int year = f.Value(x.PublishedYear, "publishedYear");
            bool active = f.Value(x.Active, "active");
            if (f.Ok)
                data.Books.Add(new Book { Id = id, Title = title, Author = author, Isbn = isbn, PublishedYear = year, CategoryId = categoryId, Active = active });
        }

        foreach (var (x, i) in List(dto.Members, "members", errors))
        {
            var f = new Fields("members", i, x.MemberId, errors);
            string id = f.Text(x.MemberId, "memberId"), name = f.Text(x.Name, "name"), email = f.Text(x.Email, "email");
            string roleText = f.Text(x.Role, "role");
            MemberRole role = MemberRole.Member;
            if (f.Ok)
            {
                if (roleText == "member") role = MemberRole.Member;
                else if (roleText == "club_leader") role = MemberRole.ClubLeader;
                else f.Error($"ismeretlen role érték: \"{roleText}\" (member vagy club_leader lehet)");
            }
            if (f.Ok) data.Members.Add(new Member { Id = id, Name = name, Email = email, Role = role });
        }

        foreach (var (x, i) in List(dto.Clubs, "clubs", errors))
        {
            var f = new Fields("clubs", i, x.ClubId, errors);
            string id = f.Text(x.ClubId, "clubId"), name = f.Text(x.Name, "name"), description = f.Text(x.Description, "description");
            string categoryId = f.Text(x.CategoryId, "categoryId"), leaderId = f.Text(x.LeaderId, "leaderId");
            bool active = f.Value(x.Active, "active");
            if (x.MemberIds is null) f.Error("hiányzik a memberIds mező");
            else if (x.MemberIds.Any(string.IsNullOrWhiteSpace)) f.Error("a memberIds üres elemet tartalmaz");
            if (f.Ok)
                data.Clubs.Add(new Club { Id = id, Name = name, Description = description, CategoryId = categoryId, LeaderId = leaderId, MemberIds = x.MemberIds!.Select(m => m.Trim()).ToList(), Active = active });
        }

        foreach (var (x, i) in List(dto.Events, "events", errors))
        {
            var f = new Fields("events", i, x.EventId, errors);
            string id = f.Text(x.EventId, "eventId"), clubId = f.Text(x.ClubId, "clubId"), bookId = f.Text(x.BookId, "bookId");
            string title = f.Text(x.Title, "title"), location = f.Text(x.Location, "location");
            DateTime dateTime = f.Value(x.DateTime, "dateTime"), deadline = f.Value(x.Deadline, "deadline");
            int max = f.Value(x.MaxCapacity, "maxCapacity");
            bool active = f.Value(x.Active, "active");
            if (f.Ok)
                data.Events.Add(new ClubEvent { Id = id, ClubId = clubId, BookId = bookId, Title = title, DateTime = dateTime, Location = location, MaxCapacity = max, Deadline = deadline, Active = active });
        }

        foreach (var (x, i) in List(dto.Registrations, "registrations", errors))
        {
            var f = new Fields("registrations", i, x.RegistrationId, errors);
            string id = f.Text(x.RegistrationId, "registrationId"), eventId = f.Text(x.EventId, "eventId"), memberId = f.Text(x.MemberId, "memberId");
            DateTime at = f.Value(x.RegisteredAt, "registeredAt");
            string statusText = f.Text(x.Status, "status");
            RegistrationStatus status = RegistrationStatus.Confirmed;
            if (f.Ok)
            {
                switch (statusText)
                {
                    case "confirmed": status = RegistrationStatus.Confirmed; break;
                    case "waitlisted": status = RegistrationStatus.Waitlisted; break;
                    case "cancelled": status = RegistrationStatus.Cancelled; break;
                    default: f.Error($"ismeretlen status érték: \"{statusText}\" (confirmed, waitlisted vagy cancelled lehet)"); break;
                }
            }
            if (f.Ok) data.Registrations.Add(new Registration(status) { Id = id, EventId = eventId, MemberId = memberId, RegisteredAt = at });
        }

        foreach (var (x, i) in List(dto.Reviews, "reviews", errors))
        {
            var f = new Fields("reviews", i, x.ReviewId, errors);
            string id = f.Text(x.ReviewId, "reviewId"), bookId = f.Text(x.BookId, "bookId"), memberId = f.Text(x.MemberId, "memberId");
            int rating = f.Value(x.Rating, "rating");
            DateTime ts = f.Value(x.Timestamp, "timestamp");
            if (f.Ok) data.Reviews.Add(new Review(rating, x.Comment ?? "", ts) { Id = id, BookId = bookId, MemberId = memberId });
        }

        return data;
    }

    private static IEnumerable<(T Item, int Index)> List<T>(List<T>? list, string name, List<string> errors) where T : class
    {
        if (list is null)
        {
            errors.Add($"Hiányzik a(z) \"{name}\" tömb.");
            yield break;
        }
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] is null)
                errors.Add($"{name}[{i}]: üres elem.");
            else
                yield return (list[i], i);
        }
    }

    private sealed class Fields(string collection, int index, string? id, List<string> errors)
    {
        public bool Ok { get; private set; } = true;

        private string Where => string.IsNullOrWhiteSpace(id) ? $"{collection}[{index}]" : $"{collection}[{id}]";

        public void Error(string message)
        {
            errors.Add($"{Where}: {message}");
            Ok = false;
        }

        public string Text(string? value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Error($"hiányzó vagy üres mező: {field}");
                return "";
            }
            return value.Trim();
        }

        public TV Value<TV>(TV? value, string field) where TV : struct
        {
            if (value is null)
            {
                Error($"hiányzó mező: {field}");
                return default;
            }
            return value.Value;
        }
    }
}
