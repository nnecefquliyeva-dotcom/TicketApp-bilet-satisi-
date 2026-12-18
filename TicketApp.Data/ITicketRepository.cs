using System.Collections.Generic;

namespace TicketApp.Data
{
    public interface ITicketRepository
    {
        List<EventItem> GetEvents();
        void AddEvent(EventItem ev);
        void DeleteEvent(int eventId);
        List<Ticket> GetAllTickets();
        List<string> GetOccupiedSeats(int eventId);
        void BuyTicket(Ticket ticket);
        void CancelTicket(int ticketId);
        List<EventReportItem> GetEventReports();
    }
}
