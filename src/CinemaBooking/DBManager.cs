using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CinemaBooking
{
    public class DBManager
    {
        // Set Data Source to your local SQL Server name (e.g. . or .\SQLEXPRESS)
        static string DB_Connection_String = @"Data Source=.\SQLEXPRESS;Initial Catalog=CinemaDB;Integrated Security=True";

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

        // Bind @parameters (null becomes DBNull)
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
