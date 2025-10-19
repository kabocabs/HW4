using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sim_registration
{
    public partial class Form1 : Form
    {

        string imagePath = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                pictureBox1.Image = Image.FromFile(imagePath);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string mobile = txtMobile.Text;
            string firstname = txtFirstname.Text;
            string lastname = txtLastname.Text;
            string sex = rbMale.Checked ? "Male" : "Female";
            string status = cmbStatus.Text;
            string birthday = dtBirthday.Value.ToString("yyyy-MM-dd");
            string location = txtLocation.Text;

            Form2 f2 = new Form2(mobile, firstname, lastname, sex, status, birthday, location, imagePath);
            f2.Show();

            this.Hide();
        }
    }
}
