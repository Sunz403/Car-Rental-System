using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;  // using the system.io namespace.

namespace Phase_1_Byte_Crunchers_2._0
{
    public partial class frmAdminLogin : Form
    {
        public frmAdminLogin()
        {
            InitializeComponent();
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            string line = "";
            string AdminUser;       // declares string variable.
            string Password;
            string[] array = new string[2];   // declare an array and gives it an element of 2.

            AdminUser = txtAdminName.Text;
            Password = txtAdminPassword.Text;    // stores admin details to the variable name.

            if (AdminUser + Password == "")  // condition to check if text boxes are empty.
            { 
                MessageBox.Show("Fill in your deatails", "Error");  // if condition is met, message box is displayed.
            }
            else if (AdminUser == "" || Password == "") // condition to check if admin name or password is empty. 
            {
                MessageBox.Show("Missing details", "Error");     // if condition is met, message box is displayed.
            }
            else  // if non of the conditions are met, runs code below.
            {
                StreamReader File = new StreamReader(@"C:\Users\sanel\Desktop\Admin Login.txt");  // stream used to write users details to text file.

                using (File) // using constructor used to open and close stream automatically.
                {
                    line = File.ReadLine();  // reads each line of the text file.

                    while (line != null) // sentinal to read each line until the end of the text.
                    {
                        array = line.Split('\t');  // separate lines using tab.

                        if (AdminUser == array[0] && Password == array[1]) // condition to check admins userName and passsword.
                        {
                            MessageBox.Show("Access Granted.", "Notification"); // if condition is met, statement executes. 

                            this.Hide();   // hides the admin form.
                            frmAdminDashboard AD = new frmAdminDashboard();  // opens admin dashboard form.
                            AD.Show();
                        }
                        else
                        {
                            // reads text file
                        }
                        line = File.ReadLine();  // reads each line of the text file.
                    }
                    lblValidate.Text = "Incorrect password!";  // label stores string.
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();  // hides the admin form.
            frmHome H = new frmHome();  // opens the home form.
            H.Show();
        }
    }
}
    

