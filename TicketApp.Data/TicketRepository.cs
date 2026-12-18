using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace TicketApp.Data
{
    public class TicketRepository : ITicketRepository
    {
        public List<EventItem> GetEvents()
        {
            var list = new List<EventItem>();
            string sql = "SELECT EventId, Title, Venue, EventDate, BasePrice FROM Events ORDER BY EventDate";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new EventItem
                        {
                            EventId = (int)r["EventId"],
                            Title = r["Title"].ToString(),
                            Venue = r["Venue"].ToString(),
                            EventDate = (DateTime)r["EventDate"],
                            BasePrice = (decimal)r["BasePrice"]
                        });
                    }
                }
            }
            return list;
        }

        public void AddEvent(EventItem ev)
        {
            string sql = @"INSERT INTO Events (Title, Venue, EventDate, BasePrice)
                           VALUES (@title, @venue, @date, @price)";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@title", ev.Title);
                cmd.Parameters.AddWithValue("@venue", ev.Venue);
                cmd.Parameters.AddWithValue("@date", ev.EventDate);
                cmd.Parameters.AddWithValue("@price", ev.BasePrice);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEvent(int eventId)
        {
            string sql = "DELETE FROM Events WHERE EventId = @id";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", eventId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Ticket> GetAllTickets()
        {
            var list = new List<Ticket>();
            string sql = @"SELECT t.TicketId, t.EventId, e.Title AS EventTitle,
                                  t.SeatNumber, t.CustomerName, t.IsVip, t.FinalPrice,
                                  t.PurchaseDate, t.TicketCode
                           FROM Tickets t
                           JOIN Events e ON t.EventId = e.EventId
                           ORDER BY t.TicketId DESC";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Ticket
                        {
                            TicketId = (int)r["TicketId"],
                            EventId = (int)r["EventId"],
                            EventTitle = r["EventTitle"].ToString(),
                            SeatNumber = r["SeatNumber"].ToString(),
                            CustomerName = r["CustomerName"].ToString(),
                            IsVip = (bool)r["IsVip"],
                            FinalPrice = (decimal)r["FinalPrice"],
                            PurchaseDate = (DateTime)r["PurchaseDate"],
                            TicketCode = r["TicketCode"] == DBNull.Value ? ("BK-" + r["TicketId"]) : r["TicketCode"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<string> GetOccupiedSeats(int eventId)
        {
            var seats = new List<string>();
            string sql = "SELECT SeatNumber FROM Tickets WHERE EventId = @eventId";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@eventId", eventId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        seats.Add(r["SeatNumber"].ToString());
                    }
                }
            }
            return seats;
        }

        public void BuyTicket(Ticket t)
        {
            string sql = @"INSERT INTO Tickets (EventId, SeatNumber, CustomerName, IsVip, FinalPrice, TicketCode)
                           VALUES (@eventId, @seat, @customer, @isVip, @price, @code)";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@eventId", t.EventId);
                cmd.Parameters.AddWithValue("@seat", t.SeatNumber);
                cmd.Parameters.AddWithValue("@customer", t.CustomerName);
                cmd.Parameters.AddWithValue("@isVip", t.IsVip);
                cmd.Parameters.AddWithValue("@price", t.FinalPrice);
                cmd.Parameters.AddWithValue("@code", t.TicketCode);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CancelTicket(int ticketId)
        {
            string sql = "DELETE FROM Tickets WHERE TicketId = @id";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", ticketId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<EventReportItem> GetEventReports()
        {
            var list = new List<EventReportItem>();
            string sql = @"SELECT e.EventId, e.Title, e.Venue, e.EventDate, e.BasePrice,
                                  COUNT(t.TicketId) AS SoldTickets,
                                  ISNULL(SUM(t.FinalPrice), 0) AS TotalRevenue
                           FROM Events e
                           LEFT JOIN Tickets t ON e.EventId = t.EventId
                           GROUP BY e.EventId, e.Title, e.Venue, e.EventDate, e.BasePrice
                           ORDER BY TotalRevenue DESC, e.EventDate ASC";

            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new EventReportItem
                        {
                            EventId = (int)r["EventId"],
                            Title = r["Title"].ToString(),
                            Venue = r["Venue"].ToString(),
                            EventDate = (DateTime)r["EventDate"],
                            BasePrice = (decimal)r["BasePrice"],
                            SoldTickets = Convert.ToInt32(r["SoldTickets"]),
                            TotalRevenue = Convert.ToDecimal(r["TotalRevenue"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
