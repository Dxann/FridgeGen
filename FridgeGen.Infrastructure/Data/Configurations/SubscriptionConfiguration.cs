using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FridgeGen.Infrastructure.Data.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> b)
    {
        b.ToTable("Subscriptions");
        b.HasKey(x => new { x.SubscriberId, x.FollowingId });
        b.HasOne(x => x.Subscriber).WithMany(x => x.Subscriptions).HasForeignKey(x => x.SubscriberId);
        b.HasOne(x => x.Following).WithMany(x => x.Followers).HasForeignKey(x => x.FollowingId);
    }
}
