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
    public partial class frmForgotPassword : Form
    {
        public frmForgotPassword()
        {
            InitializeComponent();
        }

        private void btnRecover_Click(object sender, EventArgs e)
        {
            string line = "";
            string name, email; 
            string[] array = new string[4]; 

            name = txtName.Text;   
            email = txtEmailAdd.Text;

            StreamReader RLP = new StreamReader(@"");   //Enter local path 

            using (RLP) 
            {
                line = RLP.ReadLine(); 

                while(line != null) 
                {
                    array = line.Split('\t');


                    if (name == array[0] && email == array[2])
                    {
                        MessageBox.Show("Your password is " + array[3] + " please keep it safe!", "Password Recovery");
                        this.Hide();
                        frmLogin Log = new frmLogin();
                        Log.Show();
                    }
                    else
                    {
                        
                    }

                    line = RLP.ReadLine();
                }

            }
                   lblResult.Text = "Incorrect credentials";

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            frmLogin Log = new frmLogin();
            Log.Show();

        }
    }
}
