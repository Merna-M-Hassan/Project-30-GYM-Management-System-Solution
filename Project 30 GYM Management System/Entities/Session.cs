namespace Project_30_GYM_Management_System.Entities
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = default! ;

        public int Capacity { get; set; }

        public DateTime StartDate {  get; set; }

        public DateTime EndDate { get; set; }


        /// <summary>
        /// ////////////////////Relationship: One trainer can give multiple sessions [one-to-many]///////////////////////
        /// </summary>

        //Reference navigation
        public Trainer Trainer { get; set; } = default!;
        //fk
        public int TrainerId { get; set; }
    }
}
