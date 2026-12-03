using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using University.App.External;

namespace University.App.Demos;

/// <summary>ЛР №8: async/await, HttpClient, Task.WhenAll, CancellationToken.</summary>
public static class HttpDemo
{
    private static readonly int[] UserIds = [1, 2, 3];

    public static async Task RunAsync(IConfiguration config)
    {
        Console.WriteLine("\n=== Lab 08: Async & HTTP ===");

        string baseUrl = config["ExternalApi:BaseUrl"]
            ?? throw new InvalidOperationException("ExternalApi:BaseUrl is not configured.");
        int timeoutSeconds = int.TryParse(config["ExternalApi:TimeoutSeconds"], out int t) ? t : 10;

        // Один HttpClient на всі запити
        using var httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
        var contacts = new ExternalContactsClient(httpClient);

        Console.WriteLine("Довідник контактів студентів (демонстраційні дані JSONPlaceholder)");
        Console.WriteLine("Loading external contacts...");

        await LoadSafeAsync(async token =>
        {
            var sw = Stopwatch.StartNew();
            var users = await contacts.GetUsersConcurrentlyAsync(UserIds, token);
            sw.Stop();

            Console.WriteLine($"Received: {users.Count}");
            foreach (var user in users)
                Console.WriteLine($"{user.Id} | {user.Name} | {user.Email}");
            Console.WriteLine($"Task.WhenAll time: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            await contacts.GetUsersSequentiallyAsync(UserIds, token);
            sw.Stop();
            Console.WriteLine($"Sequential time:   {sw.ElapsedMilliseconds} ms");
        }, timeoutSeconds);

        Console.WriteLine("Contacts are NOT enrolled to any course automatically.");

        // Демонстрація обробки помилки: неіснуючий сервер
        Console.WriteLine("\nError scenario (invalid host):");
        using var brokenClient = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.invalid/") };
        var brokenContacts = new ExternalContactsClient(brokenClient);
        await LoadSafeAsync(async token =>
        {
            var users = await brokenContacts.GetUsersConcurrentlyAsync(UserIds, token);
            Console.WriteLine($"Received: {users.Count}");
        }, timeoutSeconds);

        // Демонстрація скасування: дуже малий тайм-аут
        Console.WriteLine("\nCancellation scenario (timeout 1 ms):");
        await LoadSafeAsync(async token =>
        {
            var user = await contacts.GetUserAsync(1, token);
            Console.WriteLine($"Received: {user?.Name}");
        }, timeoutSeconds: 0.001);
    }

    private static async Task LoadSafeAsync(Func<CancellationToken, Task> operation, double timeoutSeconds)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
        try
        {
            await operation(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Error: the request was cancelled (timeout).");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error: network/HTTP problem — {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Error: invalid JSON in response — {ex.Message}");
        }
    }
}
