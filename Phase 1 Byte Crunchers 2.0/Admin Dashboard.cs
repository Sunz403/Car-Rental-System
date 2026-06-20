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
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
        }

        private void btnTVF_Click(object sender, EventArgs e)
        {
            this.Hide(); // closes dashboard form.
            frmVehicleFleet VF = new frmVehicleFleet();  // opens the vehicle fleet form.
            VF.Show();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
           
            if (MessageBox.Show("Are you sure you want to logout", "System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) 
            {
                this.Hide();  // hides current form.
                frmHome H = new frmHome(); // opens home form.
                H.Show();
            }
            


        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmReservation Res = new frmReservation();
            Res.Show();
        }
    }
}
