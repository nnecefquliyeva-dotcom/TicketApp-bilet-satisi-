using System;

namespace TicketApp.Data
{
    public class EventItem
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public string Venue { get; set; }
        public DateTime EventDate { get; set; }
        public decimal BasePrice { get; set; }

        public string DisplayText => $"{Title} — {Venue} ({EventDate:dd.MM HH:mm})";
    }
}
