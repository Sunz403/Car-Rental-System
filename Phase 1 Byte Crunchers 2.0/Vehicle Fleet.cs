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
    public partial class frmVehicleFleet : Form
    {
        public frmVehicleFleet()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            lstFleet.Items.Clear();
            string line = "";
            string[] array = new string[3]; 
             
            StreamReader VF = new StreamReader(@"");    //Enter local path  

            using (VF) 
            {
                line = VF.ReadLine();  

                while(line != null) 
                {
                    lstFleet.Items.Add("Latest Details");  
                    lstFleet.Items.Add(line);
                    lstFleet.Items.Add("\n");

                    line = VF.ReadLine();  
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminDashboard AD = new frmAdminDashboard();
            AD.Show();
        }
    }
}
