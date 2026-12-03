namespace University.App.External;

/// <summary>
/// Зовнішній DTO з JSONPlaceholder. Це НЕ Student: лише довідкові контактні дані,
/// які не беруть участі в бізнес-правилах і не зараховуються на курси автоматично.
/// </summary>
public sealed record ExternalUser(int Id, string Name, string Email);
