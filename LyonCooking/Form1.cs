using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LyonCooking
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnGetStarted.FlatAppearance.BorderColor = Color.DeepSkyBlue;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGetStarted_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            this.Hide();
            loginForm.Show();
        }
    }
}
