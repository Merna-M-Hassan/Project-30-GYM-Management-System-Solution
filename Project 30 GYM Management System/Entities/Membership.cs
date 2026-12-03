using System.ComponentModel.DataAnnotations.Schema;

namespace Project_30_GYM_Management_System.Entities
{
    public class Membership : BaseEntity
    {
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }



        /// <summary>
        /// ////////////////////Relationship: One memeber can subscribe in multiple plans, plans can be subscribed from multiple members [many-to-many]///////////////////////
        /// </summary>

        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }


        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }

        /// <summary>
        /// ///////////////////////////////No need to be mapped as a table in DB///////////////////////////////////
        /// </summary>

        public string Status => StartDate > DateTime.Now ? "upcoming" : EndDate > DateTime.Now ? "active" : "expired";
    }
}
