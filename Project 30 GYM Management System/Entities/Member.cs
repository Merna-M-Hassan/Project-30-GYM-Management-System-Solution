namespace Project_30_GYM_Management_System.Entities
{
    public class Member :GymUser
    {
        public string? Photo { get; set; }


        /// <summary>
        /// ////////////////////Relationship: One memeber can subscribe in multiple plans, plans can be subscribed from multiple members [many-to-many]///////////////////////
        /// </summary>
        public ICollection<Membership> MemberSubscription { get; set; } = default!;
    }
}
