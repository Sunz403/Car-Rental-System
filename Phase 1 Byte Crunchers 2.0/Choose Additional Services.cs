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
    public partial class frmChooseAdditionalServices : Form
    {
        public frmChooseAdditionalServices()
        {
            InitializeComponent();
        }

        private void btnProcessServices_Click(object sender, EventArgs e)
        {

            int insurance = 0;    
            int GPS = 0;         
            decimal seat = nudSeat.Value;   
            double Price = 200.0; 
            double TPS = 0;      
            double extra = 0;
           
            if (chkInsurance.Checked)  
            {
                insurance += 350; 
            }
            if (chkGPS.Checked)     
            {
                GPS += 125;     
            }

            TPS = Convert.ToDouble(seat) * Price;  
            extra = insurance + GPS + TPS; 

            StreamWriter CD = new StreamWriter(@"", true);  //Enter local path

            using (CD)  
            {
                if (chkInsurance.Checked)
                {
                    CD.Write("\t" + extra.ToString());
                    CD.WriteLine("\n");
                }
                   else if (chkGPS.Checked)
                    {
                        if (seat >= 1)
                        {
                            CD.Write("\t" + extra.ToString());
                            CD.WriteLine("\n");
                        }
                    }
                
                else
                {
                    CD.Write("\t" + extra.ToString());
                    CD.WriteLine("\n");
                }  
            }

            StreamWriter CD2 = new StreamWriter(@"", true); //Enter local path

            using (CD2)
            {
                CD2.Write(extra.ToString() + "\n");
                CD2.WriteLine("\n");
            }

            this.Hide();
            frmPayment Pay = new frmPayment();
            Pay.Show();
        }
    }
}
