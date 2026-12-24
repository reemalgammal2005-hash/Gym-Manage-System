using Gym_Manage_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Manage_System.Context.Configuration
{
    public class MemberConfiguration : GymUserConfigurations<Member> ,IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasColumnName("JoinDate")
                   .HasDefaultValueSql("GETDATE()");


            base.Configure(builder);//Apply Configuration of GymUser
        }
    }
}
