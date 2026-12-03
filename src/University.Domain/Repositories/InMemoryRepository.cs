namespace University.Domain.Repositories;

/// <summary>
/// Узагальнене (generic) сховище в пам'яті.
/// Constraint where T : class — зберігаємо лише reference types (entities).
/// </summary>
public class InMemoryRepository<T> where T : class
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public void AddRange(IEnumerable<T> items)
    {
        foreach (var item in items)
            Add(item);
    }

    public bool Remove(T item) => _items.Remove(item);

    public IReadOnlyCollection<T> GetAll() => _items.AsReadOnly();
}
