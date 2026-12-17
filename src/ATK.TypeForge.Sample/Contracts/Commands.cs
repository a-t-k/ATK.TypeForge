namespace ATK.TypeForge.Sample.Contracts;

/// <summary>
/// Contract for all request commands. The generic parameter is the return type.
/// </summary>
public interface ICommand<T>;

/// <summary>
/// Marker interface to identify request commands.
/// </summary>
public interface IRequestCommand;

/// <summary>
/// Changes the role of a user.
/// </summary>
public class ChangeUserRoleRequestCommand : IRequestCommand, ICommand<bool>
{
    public string? UserId { get; set; }
    public UserRole NewRole { get; set; }
}

/// <summary>
/// Returns a paged list of users.
/// </summary>
public class GetUsersRequestCommand : IRequestCommand, ICommand<IEnumerable<FoundUsers>>
{
    public int Skip { get; set; }
    public int Take { get; set; }
    public string? SearchFilter { get; set; }
}

/// <summary>
/// Creates a new order.
/// </summary>
public class CreateOrderRequestCommand : IRequestCommand, ICommand<OrderSummary>
{
    public Guid CustomerId { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public List<OrderLine> Lines { get; set; } = [];
    public Dictionary<string, string> Metadata { get; set; } = [];
}
