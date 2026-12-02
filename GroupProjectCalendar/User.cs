using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace GroupProjectCalendar
{
    public class User
    {
        int id;
        String firstName;
        String lastName;
        Boolean isManager;

        public User(int id, String firstName, String lastName, int Manager)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;

            
            if (Manager == 1)
                isManager = true;

            else
                isManager = false;
        }

        public String getFirstName()
        {
            return firstName;
        }

        public Boolean getIsManager()
        {
            return isManager;
        }


        public static User login(int id)
        {
            string connStr = "server=csitmariadb.eku.edu;user=student;database=csc340_db;port=3306;password=Maroon@21?;";
            MySql.Data.MySqlClient.MySqlConnection conn = new MySql.Data.MySqlClient.MySqlConnection(connStr);

            try
            {
                //opening database connection
                Console.WriteLine("Attempting to connect to database");
                conn.Open();

                //preparing the sql statement for login
                string sql = "SELECT * FROM bcjpersonalcalendaruser WHERE id=@id";
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader myReader = cmd.ExecuteReader())
                {
                    if (myReader.Read())
                    {
                        return new User(id, myReader["firstName"].ToString(), myReader["lastName"].ToString(), myReader.GetInt32("isManager"));
                    }

                    else
                        return null;
                }
            }

            catch
            {
                Console.WriteLine("connection failed");
            }

            return null;


            
        }



    }
}
