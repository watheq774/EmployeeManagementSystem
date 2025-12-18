using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Employees : Form
    {
        Functions Con;
        public Employees()
        {
            InitializeComponent();
            // داخل الكونستركتور بعد InitializeComponent()

            Con = new Functions();
            ShowEmp();
            GetDepartment();
            try
            {
                string resetQuery = "DBCC CHECKIDENT ('EmployeeTbl', RESEED, 0)";
                Con.SetData(resetQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reset Employee ID: " + ex.Message);
            }


        }
        private void ShowEmp()
        {
            string Query = "SELECT EmpId, EmpName, EmpGen, EmpDep, EmpDOB, EmpJDate, EmpSal FROM EmployeeTbl";
            EmployeeList.DataSource = Con.GetData(Query);
        }
        
        private void GetDepartment()
        {
            string Query = "SELECT * FROM DepartmentTbl";


            DepCb.DisplayMember = Con.GetData(Query).Columns["DepName"].ToString();
            DepCb.ValueMember = Con.GetData(Query).Columns["DepId"].ToString();
            DepCb.DataSource = Con.GetData(Query);
        }


        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void backgroundWorker3_DoWork(object sender, DoWorkEventArgs e)
        {

        }


        private void JDateTb_Click(object sender, EventArgs e)
        {

        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (EmpNameTb.Text == "" || GenCb.SelectedIndex == -1 || DepCb.SelectedIndex == -1 || DailySalTb.Text == "")
                {
                    MessageBox.Show("Missing Data!!!!!");
                }
                else
                {
                    string Name = EmpNameTb.Text;
                    string Gender = GenCb.SelectedItem.ToString();
                    string Dep = DepCb.SelectedItem.ToString();

                    string DOB = DOBTb.Value.Date.ToString("yyyy-MM-dd");
                    string JDate = JDateTb.Value.Date.ToString("yyyy-MM-dd");

                    int Salary = Convert.ToInt32(DailySalTb.Text);

                    string Query = @"INSERT INTO EmployeeTbl
                            (EmpName, EmpGen, EmpDep, EmpDOB, EmpJDate, EmpSal)
                            VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', {5})";

                    Query = string.Format(Query, Name, Gender, Dep, DOB, JDate, Salary);

                    Con.SetData(Query);
                    ShowEmp();

                    MessageBox.Show("Employee Added !!!");

                    EmpNameTb.Text = "";
                    DailySalTb.Text = "";
                    GenCb.SelectedIndex = -1;
                    DepCb.SelectedIndex = -1;
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }



        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (EmpNameTb.Text == "" || GenCb.SelectedIndex == -1 || DepCb.SelectedIndex == -1 || DailySalTb.Text == "")
                {
                    MessageBox.Show("Missing Data!");
                }
                else
                {
                    
                    string Name = EmpNameTb.Text;
                    string Gender = GenCb.SelectedItem.ToString();
                    string Dep = DepCb.SelectedItem.ToString();
                    string DOB = DOBTb.Value.Date.ToString("yyyy-MM-dd");
                    string JDate = JDateTb.Value.Date.ToString("yyyy-MM-dd");
                    int Salary = Convert.ToInt32(DailySalTb.Text);

                    string Query = @"UPDATE EmployeeTbl 
                             SET ('{0}', '{1}', '{2}', '{3}', '{4}', {5})
                             WHERE EmpId = {6}";

                    Query = string.Format(Query, Name, Gender, Dep, DOB, JDate, Salary, Key);

                    Con.SetData(Query);
                    ShowEmp();
                    MessageBox.Show("Employee Updated!");

                    EmpNameTb.Text = "";
                    DailySalTb.Text = "";
                    GenCb.SelectedIndex = -1;
                    DepCb.SelectedIndex = -1;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void EmpNameTb_TextChanged(object sender, EventArgs e)
        {

        }



        int Key = 0;





        private void EmployeeList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }


        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (Key == 0)
                {
                    MessageBox.Show("Missing Data!");

                }
                else
                {

                    string Query = "DELETE FROM EmployeeTbl WHERE EmpId ={0}";
                    Query = string.Format(Query, Key);
                    Con.SetData(Query);
                    ShowEmp();
                    MessageBox.Show("Employee DELETED!");
                    EmpNameTb.Text = "";
                    DailySalTb.Text = "";
                    GenCb.SelectedIndex = -1;
                    DepCb.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void EmployeeList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            EmpNameTb.Text = EmployeeList.SelectedRows[0].Cells[1].Value.ToString();
            GenCb.Text = EmployeeList.SelectedRows[0].Cells[2].Value.ToString();
            DepCb.Text = EmployeeList.SelectedRows[0].Cells[3].Value.ToString();
            DOBTb.Text = EmployeeList.SelectedRows[0].Cells[4].Value.ToString();
            JDateTb.Text = EmployeeList.SelectedRows[0].Cells[5].Value.ToString();
            DailySalTb.Text = EmployeeList.SelectedRows[0].Cells[6].Value.ToString();

            if (EmpNameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(EmployeeList.SelectedRows[0].Cells[0].Value.ToString());
            }



        }


        

        private void DOBTb_ValueChanged(object sender, EventArgs e)
        {



        }

        private void label9_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Salary_Click(object sender, EventArgs e)
        {
            Salaries obj = new Salaries();
            obj.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Employees obj = new Employees();
            obj.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}