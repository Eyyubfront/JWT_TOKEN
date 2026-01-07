using ConfigarutionPorject.Entities.BaseEntitiy;

namespace ConfigarutionPorject.Entities
{
    public class Order: BaseEntity
    {
       
      
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }
}
