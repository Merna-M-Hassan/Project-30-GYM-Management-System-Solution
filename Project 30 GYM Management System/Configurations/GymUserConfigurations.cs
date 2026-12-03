using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project_30_GYM_Management_System.Entities;

namespace Project_30_GYM_Management_System.Configurations
{
    //If there is an existance for abstract class which doesn't have a DbSet, will not be converted into table in DB.
    //If apply configurations on an abstract class by using Fluent API, will be converted into a table in DB.
    //To avoid the convert abstract class, use Genaric.
    //<T> will be specified when inherited.
    //<T> indicates anyone inherits from GymUser.
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(X => X.Phone)
                .HasColumnType("varchar")
                .HasMaxLength (11);    //take the first 11 numbers only.


            builder.HasIndex( X => X.Email).IsUnique();

            builder.HasIndex(X => X.Phone).IsUnique();

            builder.ComplexProperty(X => X.Address);

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("Email_FormatCheck", "Email like '_%@_%._%'");
                T.HasCheckConstraint("Phone_FormatCheck", "Len(Phone)=11 AND (Phone like '010%' OR Phone like '011%' OR Phone like '012%' OR Phone like '015%')");
            });
        }
    }
}
