using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_Manage_System.Entities
{
    public class Membership : BaseEntity
    {
        public Member Member { get; set; }
        public int MemberId { get; set; }
        public Plan Plan { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        // Not a Column In The DataBase
        [NotMapped]
        public string Stutus => StartDate > DateTime.Now ? "Upcomping"
                            : EndDate > DateTime.Now ? "Active"
                            : "Expried";

    }
}
