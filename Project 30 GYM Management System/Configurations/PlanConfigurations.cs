using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project_30_GYM_Management_System.Entities;

namespace Project_30_GYM_Management_System.Configurations
{
    public class PlanConfigurations: IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {

            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("DurationDays_Check", "DurationDays BETWEEN 1 AND 356");
            });

        }
    }
}
