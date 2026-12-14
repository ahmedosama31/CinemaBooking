using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaBooking
{
    // Same idea as the Lab 4 DBManager, with one change: values are passed as @parameters
    // instead of being glued into the query string.
    //
    // Example:
    //   var p = new Dictionary<string, object> { { "@Title", titleTextBox.Text } };
    //   DataTable dt = dbMan.ExecuteReader("SELECT * FROM Movie WHERE Title LIKE '%' + @Title + '%'", p);
    //
    // Stored procedures are called the same way:
    //   dbMan.ExecuteNonQuery("EXEC spCancelBooking @BookingID, @ActorID", p);
    public class DBManager
    {
        // Change Data Source to your server name from SSMS (for example . or .\SQLEXPRESS).
        static string DB_Connection_String = @"Data Source=DESKTOP-N0IMGVV;Initial Catalog=CinemaDB;Integrated Security=True";

        SqlConnection myConnection;

        public DBManager()
        {
            myConnection = new SqlConnection(DB_Connection_String);
            try
            {
                myConnection.Open();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not connect to the database. Check the connection string in DBManager.cs.");
            }
        }

        // INSERT, UPDATE, DELETE, or a procedure that changes data. Returns the number of rows changed (0 = failed).
        public int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                SqlCommand myCommand = MakeCommand(query, parameters);
                return myCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return 0;
            }
        }

        // SELECT that returns rows. Returns a DataTable, or null when there are no rows.
        public DataTable ExecuteReader(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                SqlCommand myCommand = MakeCommand(query, parameters);
                SqlDataReader reader = myCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    reader.Close();
                    return dt;
                }
                reader.Close();
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        // SELECT that returns one value (COUNT, SUM, a new ID...). Returns null on error.
        public object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                SqlCommand myCommand = MakeCommand(query, parameters);
                return myCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public void CloseConnection()
        {
            try
            {
                myConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Builds the command and adds every @parameter. An empty optional value is stored as NULL.
        SqlCommand MakeCommand(string query, Dictionary<string, object> parameters)
        {
            SqlCommand myCommand = new SqlCommand(query, myConnection);
            if (parameters != null)
            {
                foreach (var p in parameters)
                {
                    myCommand.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                }
            }
            return myCommand;
        }
    }
}
