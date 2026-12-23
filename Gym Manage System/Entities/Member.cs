namespace Gym_Manage_System.Entities
{
    public class Member:GymUser
    {
        public String? Photo { get; set; }
        public ICollection<Membership> MemberSubscription { get; set; } = default!;


    }
}
