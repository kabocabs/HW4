using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace sim_registration
{
    public partial class Form2 : Form
    {
        public Form2(string mobile, string firstname, string lastname, string sex,
                     string status, string birthday, string location, string imagePath)
        {
            InitializeComponent();
            txtMobile.Text = mobile;
            txtFirstname.Text = firstname;
            txtLastname.Text = lastname;
            lblSex.Text = sex;
            cmbStatus.Text = status;
            dtBirthday.Text = birthday;
            txtLocation.Text = location;

            if (!string.IsNullOrEmpty(imagePath))
                pictureBox2.Image = Image.FromFile(imagePath);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

       
    }
}
