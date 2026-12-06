using System.Text.RegularExpressions;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Data;

public class LibraryData
{
    public List<Category> Categories { get; } = new();
    public List<Book> Books { get; } = new();
    public List<Member> Members { get; } = new();
    public List<Club> Clubs { get; } = new();
    public List<ClubEvent> Events { get; } = new();
    public List<Registration> Registrations { get; } = new();
    public List<Review> Reviews { get; } = new();

    private readonly Index<Category> _categories = new(x => x.Id);
    private readonly Index<Book> _books = new(x => x.Id);
    private readonly Index<Member> _members = new(x => x.Id);
    private readonly Index<Club> _clubs = new(x => x.Id);
    private readonly Index<ClubEvent> _events = new(x => x.Id);
    private readonly Index<Registration> _registrations = new(x => x.Id);
    private readonly Index<Registration> _registrationsByEvent = new(x => x.EventId);
    private readonly Dictionary<string, (long Max, int Width)> _lastIds = new();

    public Category? FindCategory(string id) => _categories.First(Categories, id);
    public Book? FindBook(string id) => _books.First(Books, id);
    public Member? FindMember(string id) => _members.First(Members, id);
    public Club? FindClub(string id) => _clubs.First(Clubs, id);
    public ClubEvent? FindEvent(string id) => _events.First(Events, id);
    public Registration? FindRegistration(string id) => _registrations.First(Registrations, id);

    public IReadOnlyList<Registration> RegistrationsOf(string eventId) => _registrationsByEvent.All(Registrations, eventId);

    public string NewId(string prefix)
    {
        if (!_lastIds.TryGetValue(prefix, out var last))
        {
            var pattern = new Regex("^" + Regex.Escape(prefix) + "(\\d+)$");
            var nums = AllIds().Select(id => pattern.Match(id)).Where(m => m.Success).Select(m => m.Groups[1].Value).ToList();
            last = nums.Count == 0 ? (0, 2) : (nums.Max(long.Parse), nums.Max(s => s.Length));
        }
        last.Max++;
        _lastIds[prefix] = last;
        return prefix + last.Max.ToString().PadLeft(last.Width, '0');
    }

    private IEnumerable<string> AllIds() =>
        Categories.Select(x => x.Id)
            .Concat(Books.Select(x => x.Id))
            .Concat(Members.Select(x => x.Id))
            .Concat(Clubs.Select(x => x.Id))
            .Concat(Events.Select(x => x.Id))
            .Concat(Registrations.Select(x => x.Id))
            .Concat(Reviews.Select(x => x.Id));

    private sealed class Index<T>(Func<T, string> key)
    {
        private Dictionary<string, List<T>> _map = new();
        private int _count;

        public T? First(List<T> list, string id) => Lookup(list).TryGetValue(id, out var items) ? items[0] : default;

        public IReadOnlyList<T> All(List<T> list, string id) => Lookup(list).TryGetValue(id, out var items) ? items : Array.Empty<T>();

        private Dictionary<string, List<T>> Lookup(List<T> list)
        {
            if (list.Count == _count)
                return _map;
            if (list.Count < _count)
            {
                _map = new Dictionary<string, List<T>>();
                _count = 0;
            }
            for (int i = _count; i < list.Count; i++)
            {
                string k = key(list[i]);
                if (!_map.TryGetValue(k, out var items))
                    _map[k] = items = new List<T>();
                items.Add(list[i]);
            }
            _count = list.Count;
            return _map;
        }
    }
}
