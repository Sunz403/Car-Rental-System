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

    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
           
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmRegister Reg = new frmRegister();    
            Reg.ShowDialog();
            

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin Login = new frmLogin();      
            Login.ShowDialog();
            
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdmin Adm= new frmAdmin();   
            Adm.ShowDialog();
            
        }

        private void frmHome_Load(object sender, EventArgs e)
        {

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAdminLogin_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminLogin AL = new frmAdminLogin();
            AL.Show();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
