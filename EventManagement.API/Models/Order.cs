using EventManagement.API.Models.Enums;

namespace EventManagement.API.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; }= DateTime.UtcNow;
        public OrderStatus Status { get; set; }

        public string UserId { get; set; }= string.Empty;
        public ApplicationUser? User { get; set; }
    }
}
