using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.DAL.Models
{
    public class Membership : BaseEntity
    {
        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;

        [NotMapped]
        public string Status => EndDate > DateTime.UtcNow ? "Active" : "Expired";

        [NotMapped]
        public bool IsActive => EndDate > DateTime.UtcNow;
    }
}
