using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ResetLbl_Click(object sender, EventArgs e)
        {
            UNameTB.Text = "";
            PasswordTb.Text = "";
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if(UNameTB.Text==""||PasswordTb.Text=="")
            {
                MessageBox.Show("Missing Data!");
            }
            else if(UNameTB.Text == "admn" +
                "" && PasswordTb.Text == "12345")
            {
                Employees obj = new Employees();
                obj.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("WRONG PASSWORD OR USERNAME!!!");
                UNameTB.Text = "";
                PasswordTb.Text = "";
            }



        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            
            this.Hide();
        }
    }
}
