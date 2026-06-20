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
    public partial class frmProfile : Form
    {
        public frmProfile()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPSave_Click(object sender, EventArgs e)
        {
            string name, Id,gender, license, email, contact, providence, country;
            
            name = txtPName.Text;
            Id = txtID.Text;

            if (radMale.Checked)
            {
                gender = "Male";

            }
            else
            {
                gender = "Female";
            }

            license = txtLicenseNo.Text;
            email = txtPEmail.Text;
            contact = txtCell.Text;
            providence = txtProvidence.Text;
            country = txtCountry.Text;

            txtID.MaxLength = 13;
            txtCell.MaxLength = 10;
            txtLicenseNo.MaxLength = 13;

            if (name + Id + email + contact + providence + country == "")
            {
                MessageBox.Show("Please fill in your details!", "Error");
            }
            else if (name == "" || Id == "" || email == "" || contact == "" || providence == "" || country == "")
            {
                MessageBox.Show("Missing details", "Error");
            }

            else
            {
                StreamWriter SPF = new StreamWriter(@"", true);     //Enter local path

                using (SPF)
                {
                    SPF.WriteLine(name + "\t" + Id + "\t" + gender + "\t" + license + "\t" + email + "\t" + contact + "\t" + providence + "\t" + country);

                    MessageBox.Show("Successfully saved", "Notification");

                    this.Hide();
                    frmDash DB = new frmDash();
                    DB.Show();

                    StreamWriter MB = new StreamWriter(@"", true);  //Enter local path

                    using (MB)
                    {
                        MB.Write(Id + "\t");
                    }
                }
            }
        }

        private void txtPName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLicenseNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCell_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCountry_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtProvidence_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtProvidence_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
