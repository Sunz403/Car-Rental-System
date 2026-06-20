using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Phase_1_Byte_Crunchers_2._0
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHome H = new frmHome();
            H.Show();
           
        }

        private void txtSurname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name, surname, email, password, conPassword;

            name = txtName.Text;
            surname = txtSurname.Text;
            email = txtEmail.Text;
            password = txtPassword.Text;
            conPassword = txtConfirmPassword.Text;

            if (name + surname + email + password + conPassword == "")
            {
                MessageBox.Show("Please fill in your details!", "Notification");

            }
            else if (name == "" || surname == "" || email == "" || password == "" || conPassword == "")
            {     
                    MessageBox.Show("Missing details", "Notification");
                   
            }
                else
                {

                    StreamWriter SNA = new StreamWriter(@"", true);     //Enter local path

                using (SNA)
                    {

                        if (conPassword == password)
                        {
                           SNA.WriteLine(name + "\t" + surname + "\t" + email + "\t" + password);
                           MessageBox.Show("Successfully Registered Account!", "Notification");

                           this.Hide();
                           frmProfile PF = new frmProfile();
                           PF.Show();

                        }

                        else
                        {
                            MessageBox.Show("Incorrect password!", "Notification");
                     
                        }

                       StreamWriter MB = new StreamWriter(@"", true);   //Enter local path

                    using (MB)
                       {
                          MB.Write("\n" + name + "\t");
                       }
                    }    
                }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSurname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
