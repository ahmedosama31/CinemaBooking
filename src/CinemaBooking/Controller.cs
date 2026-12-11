using System.Collections.Generic;
using System.Data;

namespace CinemaBooking
{
    // One function per feature, like the labs: build the SQL, pass the values as @parameters,
    // call DBManager and return the result to the form.
    //
    // To avoid merge conflicts, don't all edit this file. Put your functions in your own file
    // in the Controllers folder, written as:  public partial class Controller { ... }
    // (partial means the class is split over several files; forms still use one Controller object.)
    public partial class Controller
    {
        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }

        // Example: every published movie, for a ComboBox or DataGridView.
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
