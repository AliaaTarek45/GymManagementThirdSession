using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.DAL.Models
{
    public class Plan : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = default!;

        [Required, MaxLength(200)]
        public string Description { get; set; } = default!;

        [Range(1, 365)]
        public int DurationDays { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> PlanMembers { get; set; } = default!;

    }
}
