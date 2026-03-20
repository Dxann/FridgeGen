namespace FridgeGen.Domain.Entities;

public class Subscription
{
    public Guid SubscriberId { get; set; }
    public User Subscriber { get; set; } = null!;
    public Guid FollowingId { get; set; }
    public User Following { get; set; } = null!;
    public DateTime SubscribedAt { get; set; }
}
