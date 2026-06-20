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
    public partial class frmChooseVehicle : Form
    {
        public frmChooseVehicle()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            Random value = new Random();  

            int price = value.Next(2000, 2999);  

            if (price >= 2000 && price <= 2999)  
            {
               price.ToString("C");  
            }

           /* int price = 2400;*/   
            string carName = "Toyota Corolla";   
            string avail = lblOutput.Text;   


            if (avail == "No")   
            {
                MessageBox.Show(carName + " Is currently unavialable", "Notification");  
            }
            else  
            {
                StreamWriter CV = new StreamWriter(@"", true);   //Enter local path 

                using (CV)  
                {
                    if (MessageBox.Show("Are you sure you want a " + carName + " ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        CV.Write(carName + "\t" + price.ToString() + "\t");  
                        

                        this.Hide();  
                        frmChooseAdditionalServices CAS = new frmChooseAdditionalServices(); 
                        CAS.Show();
                    }
                    else 
                    {
                        MessageBox.Show("Choose a vehicle of your choice", "Notification"); 
                    }

                    StreamWriter MB = new StreamWriter(@"",true);  //Enter local path

                    using (MB)  
                    {
                        MB.Write(carName + "\t" + price.ToString());
                        
                    }
                }
            }
        }

        private void frmChooseVehicle_Load(object sender, EventArgs e)
        {
            Random random = new Random();  

            int num = random.Next(0, 2);  

            if (num == 1)  
            {
                lblOutput.Text = "No";  
            }
            else if (num == 0)  
            {
                lblOutput.Text = "Yes";  
            }

            Random random2 = new Random();

            int num2 = random2.Next(0, 2);

            if (num2 == 0)
            {
                lblOutput2.Text = "No";

            }
            else if (num2 == 1)
            {
                lblOutput2.Text = "Yes";

            }

            Random random3 = new Random();

            int num3 = random3.Next(0, 3);

            if (num3 == 1)
            {
                lblOutput3.Text = "No";

            }
            else if (num3 == 0)
            {
                lblOutput3.Text = "Yes";

            }
            else if (num3 == 2)
            {
                lblOutput3.Text = "Under Maintenance";
            }

            Random price = new Random();   

            int value = price.Next(2000, 2999);  

            if (value >= 2000 && value <= 2999)  
            {
                lblPrice1.Text = value.ToString("C");  
            }

            Random price2 = new Random();

            int value2 = price2.Next(3000, 3999);

            if (value2 >= 3000 && value2 <= 3999)
            {
                lblPrice2.Text = value2.ToString("C");
            }

            Random price3 = new Random();

            int value3 = price3.Next(4000, 4999);

            if (value3 >= 4000 && value3 <= 4999)
            {
                lblPrice3.Text = value3.ToString("C");
            }


            StreamWriter VF = new StreamWriter(@"", true);  //Enter local path

            using (VF)  
            {
                if(lblOutput.Text == "No")   
                {
                    VF.WriteLine("Toyota Corolla: The Car is unavialble."); 
                }
                else  
                {
                    VF.WriteLine("Toyota Corolla: The Car is available."); 
                }

                if(lblOutput2.Text == "No")
                {
                    VF.WriteLine("Subaru Crosstrek: The car is unavilable.");
                }
                else
                {
                    VF.WriteLine("Subaru Crosstrek: The car is available.");
                }

                if(lblOutput3.Text == "No")
                {
                    VF.WriteLine("Toyota Sienna: The car is unavailble.");
                }
                else if(lblOutput3.Text == "Under Maintenance")
                {
                    VF.WriteLine("Toyota Sienna: This vehicle is currently under maintenance.");
                }
                else
                {
                    VF.WriteLine("Toyota Sienna: The car is available.");
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.Close();  // closes the current form.
            frmChooseVehicle CV = new frmChooseVehicle();  // opens the next form.
            CV.Show();
        }

        private void btnProcess2_Click(object sender, EventArgs e)
        {

            Random value = new Random();   

            int price = value.Next(3000, 3999);  

            if (price >= 3000 && price <= 3999)  
            {
                price.ToString("C");  
            }

            //int price = 3000;
            string carName = "Subaru Crosstrek";
            string avail = lblOutput2.Text;


            if (avail == "No")
            {
                MessageBox.Show(carName + " Is currently unavialable", "Notification");
            }
            else
            {

                StreamWriter CV = new StreamWriter(@"", true);  //Enter local path

                using (CV)
                {
                    if (MessageBox.Show("Are you sure you want a " + carName + " ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        CV.Write(carName + "\t" + price.ToString() + "\t");
                       
                        this.Hide();
                        frmChooseAdditionalServices CAS = new frmChooseAdditionalServices();
                        CAS.Show();
                    }
                    else
                    {
                        MessageBox.Show("Choose a vehicle of your choice", "Notification");
                    }

                    StreamWriter MB = new StreamWriter(@"", true);  //Enter local path

                    using (MB)
                    {
                        MB.Write(carName + "\t" + price.ToString());
                        
                    }
                }
            }
        }

        private void btnProcess3_Click(object sender, EventArgs e)
        {

            Random value = new Random();   

            int price = value.Next(4000, 4999);  

            if (price >= 4000 && price <= 4999)  
            {
                price.ToString("C");  
            }

            //int price = 4500;
            string carName = "Toyota Sienna";
            string avail = lblOutput3.Text;


            if (avail == "No" || avail == "Under Maintenance")
            {
                MessageBox.Show(carName + " Is currently unavialable", "Notification");
            }
            else
            {

                StreamWriter CV = new StreamWriter(@"", true);  //Enter local path

                using (CV)
                {
                    if (MessageBox.Show("Are you sure you want a " + carName + " ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        CV.Write(carName + "\t" + price.ToString() + "\t");
                        

                        this.Hide();
                        frmChooseAdditionalServices CAS = new frmChooseAdditionalServices();
                        CAS.Show();
                    }
                    else
                    {
                        MessageBox.Show("Choose a vehicle of your choice", "Notification");
                    }

                    StreamWriter MB = new StreamWriter(@"", true);  //Enter local path
                    using (MB)
                    {
                        MB.Write(carName + "\t" + price.ToString());
                    }
                }
            }
        }
    }
}
