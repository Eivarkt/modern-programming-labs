using System.Net.Http.Json;

namespace University.App.External;

/// <summary>Клієнт довідника контактів студентів (HTTP GET до JSONPlaceholder).</summary>
public sealed class ExternalContactsClient(HttpClient client)
{
    public Task<ExternalUser?> GetUserAsync(int id, CancellationToken token) =>
        client.GetFromJsonAsync<ExternalUser>($"users/{id}", token);

    /// <summary>Незалежні запити запускаються одночасно й очікуються через Task.WhenAll.</summary>
    public async Task<IReadOnlyList<ExternalUser>> GetUsersConcurrentlyAsync(
        IEnumerable<int> ids, CancellationToken token)
    {
        var tasks = ids.Select(id => GetUserAsync(id, token));
        ExternalUser?[] users = await Task.WhenAll(tasks);
        return users.OfType<ExternalUser>().ToList();
    }

    /// <summary>Для порівняння: ті самі запити по черзі.</summary>
    public async Task<IReadOnlyList<ExternalUser>> GetUsersSequentiallyAsync(
        IEnumerable<int> ids, CancellationToken token)
    {
        var result = new List<ExternalUser>();
        foreach (int id in ids)
        {
            var user = await GetUserAsync(id, token);
            if (user is not null)
                result.Add(user);
        }
        return result;
    }
}
