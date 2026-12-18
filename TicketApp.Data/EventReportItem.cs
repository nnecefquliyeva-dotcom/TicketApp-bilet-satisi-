using System;

namespace TicketApp.Data
{
    public class EventReportItem
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public string Venue { get; set; }
        public DateTime EventDate { get; set; }
        public decimal BasePrice { get; set; }
        public int SoldTickets { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
