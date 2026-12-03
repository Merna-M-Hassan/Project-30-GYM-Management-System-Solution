namespace Project_30_GYM_Management_System.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public int DurationDays { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        /// <summary>
        /// ////////////////////Relationship: One memeber can subscribe in multiple plans, plans can be subscribed from multiple members [many-to-many]///////////////////////
        /// </summary>
        public ICollection<Membership> PlanSubscription { get; set; } = default!;

    }
}
