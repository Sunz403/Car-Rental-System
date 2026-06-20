using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;  // using system.io namespace.

namespace Phase_1_Byte_Crunchers_2._0
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void llbForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) // link that opens the forgot password form.
        {
            this.Hide();
            frmForgotPassword FP = new frmForgotPassword();  
            FP.ShowDialog();
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHome H = new frmHome();
            H.Show();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string line = "";
            string userName, Password;
            string[] array = new string[4];

            userName = txtUserName.Text;
            Password = txtLPassword.Text;
            
            txtUserName.Clear();
            txtLPassword.Clear();

            if (userName == "" || Password == "")
            {
                MessageBox.Show("Please fill in your details", "Notification");
            }
            else
            {
                StreamReader RNA = new StreamReader(@"C:\Users\sanel\Desktop\Store Register.txt");
                
                using (RNA)
                {
                    line = RNA.ReadLine();

                    while (line != null)
                    {
                        array = line.Split('\t');

                        if (userName == array[0] && Password == array[3])
                        {
                            MessageBox.Show("Welcome ", "Access Granted");

                            this.Hide();
                            frmDash DB = new frmDash();
                            DB.ShowDialog();
                        }
                        else
                        {
                            
                        }

                        if (userName == array[0] && Password == array[3])
                        {
                            StreamReader Pro = new StreamReader(@"C:\Users\sanel\Desktop\Profile.txt");

                            using (Pro)
                            {
                                //StreamWriter MB = new StreamWriter(@"C:\Users\sanel\Desktop\Manage Booking.txt", true);

                                //using (MB)
                                //{
                                //    string name;

                                //    name = Pro.ReadLine();

                                //    while (name != null)
                                //    {
                                //        array = name.Split('\t');

                                //        if (userName == array[0])
                                //        {
                                //            MB.Write("\n" + array[0] + "\t" + array[1] + "\t");

                                //        }
                                //        else
                                //        {

                                //        }

                                //        name = Pro.ReadLine();
                                //    }
                                //}
                            }
                        }


                        line = RNA.ReadLine();

                    }
                    lblValidate.Text = "Incorrect password!";
                }
            }

        }

    }
}
