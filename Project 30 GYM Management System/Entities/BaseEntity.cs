namespace Project_30_GYM_Management_System.Entities
{
    //Abstract class, because no need to create object from. Not change into a table in DB. Just a container for common attributes.
    //Not have a DBSet because unchangable into table in the database.
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
