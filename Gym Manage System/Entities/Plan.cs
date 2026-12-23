namespace Gym_Manage_System.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = default;
        public string DurationDays { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Membership> PlanSubscription { get; set; } = default!;

    }
}
