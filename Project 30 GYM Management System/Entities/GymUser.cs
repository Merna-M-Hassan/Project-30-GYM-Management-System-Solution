using Project_30_GYM_Management_System.Entities.Enum;

namespace Project_30_GYM_Management_System.Entities
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Phone { get; set; } = default!;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public Address Address { get; set; } = default!;

    }
}
