using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("=== Haotični Kupidon ===");

var username = ReadRequiredText("Unesite username: ");
var city = ReadRequiredText("Unesite grad: ");
var age = ReadPositiveInt("Unesite godine: ");
var phoneNumber = ReadPositivePhone("Unesite broj telefona: ");

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5245/cupidHub")
    .WithAutomaticReconnect()
    .Build();

connection.On<string>("Registered", message =>
{
    Console.WriteLine(message);
});

connection.On<string>("Blocked", message =>
{
    Console.WriteLine(message);
});

connection.On<LoveLetterDto>("ReceiveLoveLetter", async letter =>
{
    Console.WriteLine();
    Console.WriteLine("=== Stiglo je ljubavno pismo! ===");
    Console.WriteLine($"Od korisnika: {letter.FromUsername}");
    Console.WriteLine($"Grad: {letter.City}");
    Console.WriteLine($"Godine: {letter.Age}");

    if (!string.IsNullOrWhiteSpace(letter.PhoneNumber))
    {
        Console.WriteLine($"Broj telefona: {letter.PhoneNumber}");
    }

    Console.WriteLine($"Poruka: {letter.Message}");
    Console.WriteLine();

    Console.WriteLine("Pritisnite ENTER da potvrdite prijem pisma...");
    Console.ReadLine();

    await connection.InvokeAsync("ConfirmLetter");

    Console.WriteLine("Potvrdili ste prijem pisma.");
});

await connection.StartAsync();

await connection.InvokeAsync(
    "InitSinglePerson",
    username,
    city,
    age,
    phoneNumber
);

Console.WriteLine();
Console.WriteLine("Komande:");
Console.WriteLine("/block username - blokira korisnika");
Console.WriteLine("CTRL + C - izlaz");
Console.WriteLine();

while (true)
{
    var command = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(command))
    {
        continue;
    }

    if (command.StartsWith("/block "))
    {
        var blockedUsername = command.Replace("/block ", "").Trim();

        if (string.IsNullOrWhiteSpace(blockedUsername))
        {
            Console.WriteLine("Morate uneti username koji želite da blokirate.");
            continue;
        }

        await connection.InvokeAsync("BlockUser", blockedUsername);
    }
    else
    {
        Console.WriteLine("Nepoznata komanda.");
    }
}

static string ReadRequiredText(string message)
{
    while (true)
    {
        Console.Write(message);
        var input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Unos ne sme biti prazan.");
    }
}

static int ReadPositiveInt(string message)
{
    while (true)
    {
        Console.Write(message);
        var input = Console.ReadLine();

        if (!int.TryParse(input, out var number))
        {
            Console.WriteLine("Morate uneti broj.");
            continue;
        }

        if (number <= 0)
        {
            Console.WriteLine("Broj mora biti pozitivan.");
            continue;
        }

        return number;
    }
}

static string ReadPositivePhone(string message)
{
    while (true)
    {
        Console.Write(message);
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Broj telefona ne sme biti prazan.");
            continue;
        }

        if (!long.TryParse(input, out var phone))
        {
            Console.WriteLine("Broj telefona sme sadržati samo cifre.");
            continue;
        }

        if (phone <= 0)
        {
            Console.WriteLine("Broj telefona ne sme biti negativan.");
            continue;
        }

        return input.Trim();
    }
}

public class LoveLetterDto
{
    public string FromUsername { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? PhoneNumber { get; set; }
    public string Message { get; set; } = string.Empty;
}