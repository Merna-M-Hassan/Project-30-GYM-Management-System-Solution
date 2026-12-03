using Project_30_GYM_Management_System.Entities.Enum;

namespace Project_30_GYM_Management_System.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }

        public Specialties Specialties { get; set; }


        /// <summary>
        /// ////////////////////Relationship: One trainer can give multiple sessions, one session can have multiple trainers [one-to-many]///////////////////////
        /// </summary>

        public ICollection<Session> Sessions { get; set; } = default!;

    }
}
