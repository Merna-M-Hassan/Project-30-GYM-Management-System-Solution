using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project_30_GYM_Management_System.Entities;

namespace Project_30_GYM_Management_System.Configurations
{
    public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
    {

        public void Configure(EntityTypeBuilder<Membership> builder)
        {

            builder.HasKey(X  => X.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()") ;

            builder.HasOne(Ms => Ms.Plan)
                .WithMany(P => P.PlanSubscription)
                .HasForeignKey(Ms => Ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(Ms => Ms.Member)
                .WithMany(M => M.MemberSubscription)
                .HasForeignKey(Ms => Ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Ignore(X => X.Status);
        }
    }
}
