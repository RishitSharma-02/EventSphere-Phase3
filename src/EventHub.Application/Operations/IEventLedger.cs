using EventHub.Domain.Entities;

namespace EventHub.Application.Operations;

public interface IEventLedger
{
    Task<T> LockedAsync<T>(Guid id, Func<Event, Task<T>> action, CancellationToken ct);
    Task<bool> MemberAsync(Guid id, string role, CancellationToken ct);
    Task<bool> CategoryAsync(Guid id, CancellationToken ct);
    Task<int> ConfirmedAsync(Guid id, CancellationToken ct);
    Task<Booking?> ActiveAsync(Guid id, Guid user, CancellationToken ct);
    Task<Booking?> ReplayAsync(Guid id, Guid user, Guid key, CancellationToken ct);
    Task<Booking> FindAsync(Guid eventId, Guid bookingId, CancellationToken ct);
    Task<List<Booking>> ActiveRowsAsync(Guid eventId, bool waitingOnly, CancellationToken ct);
    Task<bool> HasHistoryAsync(Guid eventId, CancellationToken ct);
    Task<DateTimeOffset> EnqueueTimeAsync(Guid id, DateTimeOffset now, CancellationToken ct);
    Task<Guid> CreateAsync(Event e, CancellationToken ct);
    void Delete(Event e);
    void Add(Booking b);
    void Notify(Booking b, Event e, string kind, string message);
}
