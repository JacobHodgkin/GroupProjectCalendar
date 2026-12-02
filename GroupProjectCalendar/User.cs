using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectCalendar
{
    internal class User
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


            return User(id, firstName, lastName, isManager);
        }



    }
}
