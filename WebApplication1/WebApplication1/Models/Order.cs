namespace WebApplication1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public string Status { get; set; } = "Pending"; // Pending, In Progress, Completed
    }
}
