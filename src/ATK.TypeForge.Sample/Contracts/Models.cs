namespace ATK.TypeForge.Sample.Contracts;

/// <summary>
/// Role of a user.
/// </summary>
public enum UserRole
{
    User,
    Admin,
    Support
}

/// <summary>
/// Base contract for entities with an id.
/// </summary>
public interface IEntity
{
    long Id { get; set; }
}

/// <summary>
/// Result of a user search.
/// </summary>
public class FoundUsers : IEntity
{
    public long Id { get; set; }
    public int UsersCount { get; set; }
    public PaginationResponse<User> Users { get; set; } = new();
}

/// <summary>
/// A single user.
/// </summary>
public class User : IEntity
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public UserRole Role { get; set; }
    public Address Address { get; set; } = new();
}

/// <summary>
/// Postal address as value type.
/// </summary>
public struct Address
{
    public string Street { get; set; }
    public string City { get; set; }
    public int ZipCode { get; set; }
}

/// <summary>
/// Immutable money value.
/// </summary>
public record Money(decimal Amount, string Currency);

/// <summary>
/// Immutable order line.
/// </summary>
public record struct OrderLine(string ProductName, int Quantity, Money Price);

/// <summary>
/// Summary of a created order.
/// </summary>
public class OrderSummary : IEntity
{
    public long Id { get; set; }
    public Money Total { get; set; } = new(0, "EUR");
    public DateTimeOffset CreatedAt { get; set; }
    public TimeSpan ProcessingTime { get; set; }
    public object[] Payload { get; set; } = [];
}

/// <summary>
/// Generic paged response.
/// </summary>
public class PaginationResponse<T>
{
    public int Total { get; set; }
    public IEnumerable<T> Items { get; set; } = [];
}
