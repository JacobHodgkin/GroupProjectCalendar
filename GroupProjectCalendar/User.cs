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


        public static User login(int id)
        {
            string connStr ="server=csitmariadb.eku.edu;user=ChangK;database=test;port=3306;password=Wallace#409;";
            MySql.Data.MySqlClient.MySqlConnection conn = new MySql.Data.MySqlClient.MySqlConnection(connStr);

            return User(id, firstName, lastName, isManager);
        }



    }
}
