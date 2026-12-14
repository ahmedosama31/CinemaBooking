using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    public partial class Controller
    {
        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }

        public DataTable GetPublishedMovies()
        {
            string query = "SELECT MovieID, Title FROM Movie WHERE IsPublished = 1 ORDER BY Title;";
            return dbMan.ExecuteReader(query);
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }
    }
}
