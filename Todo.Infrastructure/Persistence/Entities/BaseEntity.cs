namespace Todo.Infrastructure.Persistence.Entities
{
    //columns 
    //id - guid
    //created at 
    //created by 
    //modified by 
    //since the columns are repeatable across table create a class called baseEntity

    public abstract class BaseEntity() 
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }




}
