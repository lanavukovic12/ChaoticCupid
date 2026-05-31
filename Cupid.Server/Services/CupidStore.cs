using Cupid.Server.Models;

namespace Cupid.Server.Services;

public class CupidStore
{
    private readonly object _lock = new();

    private readonly Dictionary<string, SinglePerson> _peopleByUsername = new();

    public void AddOrUpdate(SinglePerson person)
    {
        lock (_lock)
        {
            _peopleByUsername[person.Username] = person;
        }
    }

    public List<SinglePerson> GetAll()
    {
        lock (_lock)
        {
            return _peopleByUsername.Values.ToList();
        }
    }

    public void ConfirmLetter(string connectionId)
    {
        lock (_lock)
        {
            var person = _peopleByUsername.Values
                .FirstOrDefault(p => p.ConnectionId == connectionId);

            if (person != null)
            {
                person.HasPendingLetter = false;
            }
        }
    }

    public void BlockUser(string connectionId, string blockedUsername)
    {
        lock (_lock)
        {
            var person = _peopleByUsername.Values
                .FirstOrDefault(p => p.ConnectionId == connectionId);

            if (person != null)
            {
                person.BlockedUsers.Add(blockedUsername);
            }
        }
    }

    public void MarkPending(string username)
    {
        lock (_lock)
        {
            if (_peopleByUsername.TryGetValue(username, out var person))
            {
                person.HasPendingLetter = true;
            }
        }
    }
}