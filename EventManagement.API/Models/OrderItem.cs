namespace EventManagement.API.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public Decimal UnitPrice { get; set; }
        public Decimal TotalPrice => UnitPrice*Quantity;//Expression-bodied بتُستخدم بالظبط للحالات اللي فيها "القيمة دايمًا مشتقة/محسوبة من خصائص تانية

        public Guid OrderId { get; set; }
        public Order? Order { get; set; }

        public Guid TicketId { get; set; }
        public Ticket? Ticket { get; set; }

    }
}
