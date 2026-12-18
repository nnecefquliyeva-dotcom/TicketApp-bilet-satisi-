using System;
using System.Configuration;
using System.Data.SqlClient;

namespace TicketApp.Data
{
    public static class Db
    {
        public static SqlConnection CreateConnection()
        {
            var cs = ConfigurationManager.ConnectionStrings["TicketDB"];
            if (cs == null)
                throw new InvalidOperationException("TicketDB bağlantı sətri App.config faylında tapılmadı!");
            return new SqlConnection(cs.ConnectionString);
        }
    }
}
