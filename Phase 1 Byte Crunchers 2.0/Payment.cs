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
    public partial class frmPayment : Form
    {
        public frmPayment()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        { 

        }

        private void btnProcess_Click_1(object sender, EventArgs e)
        {
            string line = "";
            string[] array = new string[6];
            string name;
           
            name = txtName.Text;

            if (name == "")
            {
                MessageBox.Show("Incorrect, enter name", "Error");
            }
            else
            {
                StreamReader MB = new StreamReader(@"");    //Enter local path

                using (MB)
                {
                    line = MB.ReadLine();

                    while (line != null)
                    {
                        array = line.Split('\t');

                        if (name == array[0])
                        {
                            lblOutput2.Text = "These are the deatails of your current reservation:" + "\n";
                            lblOutput.Text = "ID Number: " + array[1] + "\n" + "PickUp Date: " + array[2] + "\n" + "PickUp Location: " + array[3] + "\n" + "DropOff Date " + array[4] + "\n" + "DropOff Location: " + array[5] + "\n" + "Vehicle Type: " + array[6];

                        }
                        line = MB.ReadLine();
                    }
                }

                StreamReader MB2 = new StreamReader(@"");   //Enter local path

                using (MB2)
                {
                    int total;
   
                    line = MB2.ReadLine();

                    while (line != null)
                    {
                        array = line.Split('\t');

                        if (name == array[0])
                        {
                            total = int.Parse(array[7]) + int.Parse(array[8]);
                            lblOutput3.Text = "Amount due: " + total.ToString("C");
                        }

                        line = MB2.ReadLine();
                    }
                }
            }
        }

        private void frmPayment_Load(object sender, EventArgs e)
        {

        }

        private void btnPay_Click(object sender, EventArgs e)
        {

        }

        private void btnAmount1_Click(object sender, EventArgs e)
        {
            string line = "";
            string[] array = new string[3];
            int total;
            int amount;

            amount = int.Parse(txtAmount.Text);

            StreamReader RTF = new StreamReader(@"");   //Enter local path

            using (RTF)
            {
                line = RTF.ReadLine();

                while(line != null)
                {
                    array = line.Split('\t');

                    if( array[0] == "Toyota Corolla" )
                    {
                        total = amount - (int.Parse(array[1]) + int.Parse(array[2]));

                        if (total > 0)
                        { 
                            lblTotal.Text = "Change: " + total.ToString("C");
                        }
                       
                        else if (total < 0)
                        {
                            lblTotal.Text = "Insufficient funds";
                        }

                    }

                    if (array[0] == "Subaru Crosstrek")
                    {
                        total = amount - (int.Parse(array[1]) + int.Parse(array[2]));

                        if (total > 0)
                        {
                            lblTotal.Text = "Change: " + total.ToString("C");
                        }

                        else if (total < 0)
                        {
                            lblTotal.Text = "Insufficient funds";
                        }

                    }

                    if (array[0] == "Toyota Sienna")
                    {
                        total = amount - (int.Parse(array[1]) + int.Parse(array[2]));

                        if (total > 0)
                        {
                            lblTotal.Text = "Change: " + total.ToString("C");
                        }

                        else if (total < 0)
                        {
                            lblTotal.Text = "Insufficient funds";
                        }

                    }

                    line = RTF.ReadLine();
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Successfully made reservation", "Notification");

            this.Hide();
            frmDash D = new frmDash();
            D.Show();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
