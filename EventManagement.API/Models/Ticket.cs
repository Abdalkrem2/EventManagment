namespace EventManagement.API.Models
{
    public class Ticket
    {
        public Guid Id { get; set; }
        public string Type { get; set; }=string.Empty;
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }
    }
}
