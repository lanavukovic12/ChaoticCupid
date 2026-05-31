using Cupid.Server.Models;
using Cupid.Server.Services;
using Microsoft.AspNetCore.SignalR;

namespace Cupid.Server.Hubs;

public class CupidHub : Hub
{
    private readonly CupidStore _store;

    public CupidHub(CupidStore store)
    {
        _store = store;
    }

    public Task InitSinglePerson(string username, string city, int age, string phoneNumber)
    {
        var person = new SinglePerson
        {
            Username = username,
            City = city,
            Age = age,
            PhoneNumber = phoneNumber,
            ConnectionId = Context.ConnectionId
        };

        _store.AddOrUpdate(person);

        Console.WriteLine($"[REGISTERED] {username}, {city}, {age}, {phoneNumber}");

        return Clients.Caller.SendAsync("Registered", $"Uspešno ste prijavljeni kao {username}.");
    }

    public Task ConfirmLetter()
    {
        _store.ConfirmLetter(Context.ConnectionId);

        return Task.CompletedTask;
    }

    public Task BlockUser(string username)
    {
        _store.BlockUser(Context.ConnectionId, username);

        return Clients.Caller.SendAsync("Blocked", $"Blokirali ste korisnika {username}.");
    }
}