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
    public partial class frmReservation : Form
    {
        public frmReservation()
        {
            InitializeComponent();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {

            lstReview2.Items.Clear();
            string line = "";
            string[] array = new string[6];
            string name;

            name = txtName.Text;

            if (name == "")
            {
                MessageBox.Show("Please Enter Name", "Error");
            }
            else
            {
                StreamReader MB = new StreamReader(@"C:\Users\sanel\Desktop\Manage Booking.txt");

                using (MB)
                {
                    line = MB.ReadLine();

                    while (line != null)
                    {
                        array = line.Split('\t');

                        if (name == array[0])
                        {
                            lstReview2.Items.Add("These are the deatails of your current reservation:" + "\n");
                            lstReview2.Items.Add("\n");
                            lstReview2.Items.Add("ID Number: " + array[1]);
                            lstReview2.Items.Add("\n" + "PickUp Date: " + array[2]);
                            lstReview2.Items.Add("\n" + "PickUp Location: " + array[3]);
                            lstReview2.Items.Add("\n" + "DropOff Date " + array[4]);
                            lstReview2.Items.Add("\n" + "DropOff Location: " + array[5]);
                            lstReview2.Items.Add("\n" + "Vehicle Type: " + array[6]);
                            lstReview2.Items.Add("\n");
                        }

                        line = MB.ReadLine();
                    }
                }
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            lstReview2.Items.Clear();
            string line = "";
            string[] array = new string[6];


            StreamReader MB = new StreamReader(@"C:\Users\sanel\Desktop\Manage Booking.txt");

            using (MB)
            {
                line = MB.ReadLine();

                while (line != null)
                {
                    array = line.Split('\t');

                    lstReview2.Items.Add(line);


                    line = MB.ReadLine();
                }
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminDashboard AD = new frmAdminDashboard();
            AD.Show();
        }
    }
}
