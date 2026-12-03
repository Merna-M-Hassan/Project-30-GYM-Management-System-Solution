using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project_30_GYM_Management_System.Entities;

namespace Project_30_GYM_Management_System.Configurations
{
    public class MemberConfigurations : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        //Inherted configure method from the parent class, also apply configure method for the class. OOP warning occurs.
        //New keyword is added to remove hidden from parent configuration, and add new configurations on the class.
        public new void Configure(EntityTypeBuilder<Member> builder)
        {

            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GETDATE()")
                .HasColumnName("JoinDate");

            //Already inherited from parent configurations, and need to add the extra configurations
            //also call the parent  configurations, using Base keyword.
            base.Configure(builder);
            //Apply "Member" class configurations. Also take the remain inhereted configurations from parent.
        }
    }
}
