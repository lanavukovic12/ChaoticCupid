using System.Security.Cryptography;
using Cupid.Server.Hubs;
using Cupid.Server.Models;
using Microsoft.AspNetCore.SignalR;

namespace Cupid.Server.Services;

public class CupidWorker : BackgroundService
{
    private readonly CupidStore _store;
    private readonly IHubContext<CupidHub> _hubContext;

    private readonly string[] _messages =
    {
        "Radujem se našem susretu!",
        "Želim da se upoznamo.",
        "Nisam zainteresovan/a za upoznavanje."
    };

    public CupidWorker(CupidStore store, IHubContext<CupidHub> hubContext)
    {
        _store = store;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            await SendLoveLetters();
        }
    }

    private async Task SendLoveLetters()
    {
        var people = _store.GetAll();

        foreach (var receiver in people)
        {
            if (receiver.HasPendingLetter)
            {
                Console.WriteLine($"[SKIPPED] {receiver.Username} has pending letter.");
                continue;
            }

            var candidates = people
                .Where(sender => sender.Username != receiver.Username)
                .Where(sender => !receiver.BlockedUsers.Contains(sender.Username))
                .ToList();

            if (!candidates.Any())
            {
                continue;
            }

            var bestCandidate = candidates
                .Select(sender => new
                {
                    Sender = sender,
                    Score = CalculateScore(receiver, sender)
                })
                .OrderByDescending(x => x.Score)
                .First();

            var randomMessage = GetRandomMessage();
            var shouldHidePhone = randomMessage == "Nisam zainteresovan/a za upoznavanje.";

            var letter = new LoveLetterDto
            {
                FromUsername = bestCandidate.Sender.Username,
                City = bestCandidate.Sender.City,
                Age = bestCandidate.Sender.Age,
                PhoneNumber = shouldHidePhone ? null : bestCandidate.Sender.PhoneNumber,
                Message = randomMessage
            };

            _store.MarkPending(receiver.Username);

            await _hubContext.Clients
                .Client(receiver.ConnectionId)
                .SendAsync("ReceiveLoveLetter", letter);

            Console.WriteLine(
                $"[LETTER] {receiver.Username} got letter from {bestCandidate.Sender.Username}, score: {bestCandidate.Score}");
        }
    }

    private int CalculateScore(SinglePerson receiver, SinglePerson sender)
    {
        var score = 0;

        if (receiver.City.Equals(sender.City, StringComparison.OrdinalIgnoreCase))
        {
            score += 30;
        }

        if (Math.Abs(receiver.Age - sender.Age) <= 2)
        {
            score += 20;
        }

        score += GetSecureRandomNumber(0, 101);

        return score;
    }

    private string GetRandomMessage()
    {
        var index = GetSecureRandomNumber(0, _messages.Length);
        return _messages[index];
    }

    private int GetSecureRandomNumber(int minValue, int maxValue)
    {
        using var rng = new RNGCryptoServiceProvider();

        var randomBytes = new byte[4];
        rng.GetBytes(randomBytes);

        var randomInt = BitConverter.ToInt32(randomBytes, 0) & int.MaxValue;

        return minValue + randomInt % (maxValue - minValue);
    }
}