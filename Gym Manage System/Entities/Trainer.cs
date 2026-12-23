namespace Gym_Manage_System.Entities
{
    public class Trainer:GymUser
    {
        public Specialties Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
