namespace Konyvklub.Core.Data;

internal class FileDto
{
    public List<CategoryDto>? Categories { get; set; }
    public List<BookDto>? Books { get; set; }
    public List<MemberDto>? Members { get; set; }
    public List<ClubDto>? Clubs { get; set; }
    public List<EventDto>? Events { get; set; }
    public List<RegistrationDto>? Registrations { get; set; }
    public List<ReviewDto>? Reviews { get; set; }
}

internal class CategoryDto
{
    public string? CategoryId { get; set; }
    public string? Name { get; set; }
    public bool? Active { get; set; }
}

internal class BookDto
{
    public string? BookId { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int? PublishedYear { get; set; }
    public string? CategoryId { get; set; }
    public bool? Active { get; set; }
}

internal class MemberDto
{
    public string? MemberId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
}

internal class ClubDto
{
    public string? ClubId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? CategoryId { get; set; }
    public string? LeaderId { get; set; }
    public List<string>? MemberIds { get; set; }
    public bool? Active { get; set; }
}

internal class EventDto
{
    public string? EventId { get; set; }
    public string? ClubId { get; set; }
    public string? BookId { get; set; }
    public string? Title { get; set; }
    public DateTime? DateTime { get; set; }
    public string? Location { get; set; }
    public int? MaxCapacity { get; set; }
    public DateTime? Deadline { get; set; }
    public bool? Active { get; set; }
}

internal class RegistrationDto
{
    public string? RegistrationId { get; set; }
    public string? EventId { get; set; }
    public string? MemberId { get; set; }
    public DateTime? RegisteredAt { get; set; }
    public string? Status { get; set; }
}

internal class ReviewDto
{
    public string? ReviewId { get; set; }
    public string? BookId { get; set; }
    public string? MemberId { get; set; }
    public int? Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime? Timestamp { get; set; }
}
