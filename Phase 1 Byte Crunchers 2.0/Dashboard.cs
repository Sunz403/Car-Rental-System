using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Phase_1_Byte_Crunchers_2._0
{
    public partial class frmDash : Form
    {
        public frmDash()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout", "System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();  // hides the dashboard form.
                frmHome H = new frmHome();   // opens the home form.
                H.Show();
            }
               
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();  // hides the dashboard form.
            frmChooseLocation CL = new frmChooseLocation();  // opens the choose location form.
            CL.Show();
        }

        private void btnManageBooking_Click(object sender, EventArgs e)
        {
            this.Hide();  // hides the dashboard form.
            frmManageBooking MB = new frmManageBooking();  // opens the manage booking form.
            MB.Show();
        }
    }
}
