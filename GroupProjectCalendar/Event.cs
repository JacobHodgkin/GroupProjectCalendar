using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectCalendar
{
    public class Event
    {
        public int EventID { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public bool IsMeeting { get; set; }
        public User CreatedBy { get; set; }


        string connStr =
                "server=csitmariadb.eku.edu;" +
                "port=3306;" +
                "database=csc340_db;" +
                "user=student;" +
                "password=Maroon@21?;";


        // This method will add a new event to the database
        public void AddEvent()
        {
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string sql =
                    "INSERT INTO BCJPersonalCalendar_Events " +
                    "(Name, StartTime, EndTime, Location, " +
                    "Description, IsMeeting, CreatedBy) " +
                    "VALUES (@name, @startTime, @endTime, " +
                    "@location, @description, @isMeeting, @createdBy)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", Name);
                cmd.Parameters.AddWithValue("@startTime", StartTime);
                cmd.Parameters.AddWithValue("@endTime", EndTime);
                cmd.Parameters.AddWithValue("@location", Location);
                cmd.Parameters.AddWithValue("@description", Description);
                cmd.Parameters.AddWithValue("@isMeeting", IsMeeting);
                //cmd.Parameters.AddWithValue("@createdBy", CreatedBy.ID);

                cmd.ExecuteNonQuery();

                //EventID = Convert.ToInt32(cmd.LastInsertedId);
            }
            finally
            {
                conn.Close();
            }
        }
    }

}
