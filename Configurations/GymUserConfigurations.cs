using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class GymUserConfigurations<TUser>
        : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar(50)");
            builder.Property(U => U.Email).HasColumnType("varchar(100)");
            builder.Property(U => U.Phone).HasColumnType("varchar(11)");

            builder.ComplexProperty(U => U.Address);

            // builder.OwnsOne(U => U.Address);

            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();

            // Constraints
            builder.ToTable(X =>
            {
                X.HasCheckConstraint(
                    $"CK_{typeof(TUser).Name}_Email",
                    "Email LIKE '_%@_%._%'");

                X.HasCheckConstraint(
                    $"CK_{typeof(TUser).Name}_Phone",
                    "LEN(Phone) = 11 AND " +
                    "(Phone LIKE '010%' OR " +
                    "Phone LIKE '011%' OR " +
                    "Phone LIKE '012%' OR " +
                    "Phone LIKE '015%') AND " +
                    "Phone NOT LIKE '%[^0-9]%'");
            });
        }
    }
}