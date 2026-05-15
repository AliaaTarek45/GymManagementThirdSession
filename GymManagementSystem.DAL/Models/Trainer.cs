using GymManagementSystem.DAL.Models.Enums;

namespace GymManagementSystem.DAL.Models
{
    public class Trainer : GymUser
    {
        public Specialties Specialties { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
