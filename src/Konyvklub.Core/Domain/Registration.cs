namespace Konyvklub.Core.Domain;

public class Registration
{
    public required string Id { get; init; }
    public required string EventId { get; init; }
    public required string MemberId { get; init; }
    public DateTime RegisteredAt { get; init; }
    public RegistrationStatus Status { get; private set; }

    public Registration(RegistrationStatus status = RegistrationStatus.Confirmed)
    {
        Status = status;
    }

    public void Confirm()
    {
        if (Status != RegistrationStatus.Waitlisted)
            throw new InvalidOperationException("Csak várólistás jelentkezés fogadható el.");
        Status = RegistrationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("A jelentkezés már le van mondva.");
        Status = RegistrationStatus.Cancelled;
    }
}
