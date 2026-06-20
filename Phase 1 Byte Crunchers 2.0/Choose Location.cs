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
    public partial class frmChooseLocation : Form
    {
        public frmChooseLocation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string Location;   // declaring our variables usind the string data type.
            string Location2;

            Location = cmbCityL.Text;
            Location2 = cmbCityL2.Text;

            if (Location == "" || Location2 == "")
            {
                MessageBox.Show("Please select location", "Error");
            }
            else
            {
                StreamWriter DAL = new StreamWriter(@"", true); //Enter local path  // Stream used to write customers details on the location text file.

                using (DAL) // using constructor to open and close streams automatically.
                {

                    //if (radAirport.Checked) // condtion to store string to the variable name when radio button is checked
                    //{
                    //    Location = "Airport";  // stores string on variable name.
                    //}
                    //else  //  if condtion is not met by the user stores different string on variable mane.
                    //{
                    //    Location = "City";  // different string is store on the variable name.
                    //}

                    //if (radCity2.Checked)
                    //{
                    //    Location2 = "City";
                    //}
                    //else
                    //{
                    //    Location2 = "Airport";
                    //}

                    DAL.WriteLine(this.dtpPickUp.Text + "\t" + Location + "\t" + this.dtpDropOff.Text + "\t" + Location2 + "\n"); // Stores users pickup date on to the text file.
                                                                                                                                  //DAL.WriteLine("PickUp Location: " + Location);            
                                                                                                                                  //DAL.WriteLine("DropOff Date: " + this.dtpDropOff.Text);   
                                                                                                                                  //DAL.WriteLine("DropOff Location: " + Location2 + "\n");  


                    StreamWriter MB = new StreamWriter(@"", true);  //Enter local path // Stream used to write customer choices on the manage booking text file.

                    using (MB) // using constructor to open and close streams automatically.
                    {
                        MB.Write(this.dtpPickUp.Text + "\t" + Location + "\t" + this.dtpDropOff.Text + "\t" + Location2 + "\t");
                        //MB.WriteLine("PickUp Date: " + this.dtpPickUp.Text);  //
                        //MB.WriteLine("PickUp Location: " + Location);        //
                        //MB.WriteLine("DropOff Date: " + this.dtpDropOff.Text); // Stores the users choices onto the manage booking text file. 
                        //MB.WriteLine("DropOff Location: " + Location2);        //
                    }
                }

                this.Hide();  // Hides the current form
                frmChooseVehicle CV = new frmChooseVehicle();  // opens the next form.
                CV.Show();
            }
        }

        private void cmbCityL_SelectedIndexChanged(object sender, EventArgs e)
        {        
         
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDash Dash = new frmDash();
            Dash.Show();
        }
    }
}
