using System;

namespace TicketApp.Data
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public int EventId { get; set; }
        public string EventTitle { get; set; }
        public string SeatNumber { get; set; }
        public string CustomerName { get; set; }
        public bool IsVip { get; set; }
        public decimal FinalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TicketCode { get; set; }
    }
}
