namespace Todo.Infrastructure.Persistence.Entities
{
    public abstract class BaseAuditableEntity() : BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public  DateTime? ModifiedAt { get; set; }
        public  string? Createdby { get; set; }
        public  string? Modifiedby { get; set; }





    }




}
