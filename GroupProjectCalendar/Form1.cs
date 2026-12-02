using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 



namespace GroupProjectCalendar
{
    public partial class Form1 : Form
    {

        public static User currUser = null;


        public Form1()
        {
            InitializeComponent();

            LoginPanel.Visible = true;
            CalendarPanel.Visible = false;


        }

        private void LoginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            currUser = User.login((int)IdLoginUpDown.Value);
            if(currUser != null)
            {
                //personalize the labels to the current user
                CalendarLabel.Text = currUser.getFirstName() + "'s Personal Calendar";
                if (currUser.getIsManager() == true)
                    UserTypeLabel.Text = "User Type: Manager";

                else
                    UserTypeLabel.Text = "User Type: Employee";

                //make the calendar visible
                LoginPanel.Visible = false;
                CalendarPanel.Visible = true;
            }

            else
            {
                MessageBox.Show("Login failed. Please try another Id.");
            }
            

        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            currUser = null;
            CalendarPanel.Visible = false;
            LoginPanel.Visible = true;
        }
    }
}
