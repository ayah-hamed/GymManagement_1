using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class MembershipConfigurations 
        : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(M => M.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(M => M.Member)
                .WithMany(M => M.Memberships)
                .HasForeignKey(M => M.MemberId);

            builder.HasOne(M => M.Plan)
                .WithMany(P => P.Memberships)
                .HasForeignKey(M => M.PlanId);
        }
    }
}