using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace EmployeeManagementSystem
{
    public partial class Salaries : Form
    {
        Functions Con;
        int Key = 0;
        int d = 1;
        int DSal = 1;
        string Period = "";

        public Salaries()
        {
            InitializeComponent();
            Con = new Functions();
            ShowSalaries();
            GetEmployees();
        }

        private void GetEmployees()
        {
            DataTable dt = Con.GetData("SELECT * FROM EmployeeTbl");
            EmpCb.DataSource = dt;
            EmpCb.DisplayMember = "EmpName";
            EmpCb.ValueMember = "EmpId";
        }

        private void GetSalary()
        {
            if (EmpCb.SelectedValue != null)
            {
                
                string Query = "SELECT * FROM EmployeeTbl WHERE EmpId = {0}";
                Query = string.Format(Query, EmpCb.SelectedValue.ToString());
                foreach (DataRow dr in Con.GetData(Query).Rows)
                {
                    DSal = Convert.ToInt32(dr["EmpSal"].ToString());
                }

                if (string.IsNullOrWhiteSpace(DaysTb.Text))
                {
                    AmountTb.Text = (d * DSal) + " RY";
                }
                else if (!int.TryParse(DaysTb.Text, out int parsedDays))
                {
                    // invalid input: non-numeric
                    AmountTb.Text = "0 RY";
                }
                else if (parsedDays > 31)
                {
                    MessageBox.Show("Day Cann't Be Greater Than 31!!!");
                }
                else
                {
                    d = parsedDays;
                    AmountTb.Text = (DSal * d) + " RY";
                }
            }
        }

        private void ShowSalaries()
        {
            try
            {
                string Query = @"
    SELECT 
        S.SCode,
        E.EmpName AS Employee,
        S.Attendence,
        S.Period,
        S.Amount,
        S.PayDate
    FROM SalaryTbl S
    INNER JOIN EmployeeTbl E 
    ON S.Employee = E.EmpId";

                EmployeeList.DataSource = Con.GetData(Query);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void SalaryList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void EmpCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetSalary();
        }

        private void EmployeeList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // When a row is selected in the DataGridView, populate form fields and set Key for update/delete
            if (EmployeeList.SelectedRows.Count > 0)
            {
                // Note: column indexes used below must match the SELECT order in ShowSalaries:
                // 0: SCode, 1: Employee (name), 2: Attendence, 3: Period, 4: Amount, 5: PayDate
                EmpCb.Text = EmployeeList.SelectedRows[0].Cells[1].Value.ToString();
                DaysTb.Text = EmployeeList.SelectedRows[0].Cells[2].Value.ToString();
                PeriodTb.Text = EmployeeList.SelectedRows[0].Cells[3].Value.ToString();
                AmountTb.Text = EmployeeList.SelectedRows[0].Cells[4].Value.ToString();

                if (string.IsNullOrWhiteSpace(EmpCb.Text))
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(EmployeeList.SelectedRows[0].Cells[0].Value.ToString());
                }
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (EmpCb.SelectedIndex == -1 || DaysTb.Text == "" || PeriodTb.Text == "")
                {
                    MessageBox.Show("بيانات ناقصة !!!");
                }
                else
                {
                    Period = PeriodTb.Value.Date.Month.ToString() + "-" + PeriodTb.Value.Date.Year.ToString();

                    int daysInMonth = 30; // عدد أيام الشهر المعياري
                    int workedDays = Convert.ToInt32(DaysTb.Text);

                    // حساب الراتب التناسبي
                    int monthlySalary = DSal; // الراتب الشهري الكامل
                    int calculatedAmount = (monthlySalary * workedDays);

                    string Query = @"INSERT INTO SalaryTbl
                (Employee, Attendence, Period, Amount, PayDate)
                VALUES ({0}, {1}, '{2}', {3}, '{4}')";

                    Query = string.Format(Query,
                        EmpCb.SelectedValue.ToString(),
                        workedDays,
                        Period,
                        calculatedAmount,
                        DateTime.Today.Date.ToString("yyyy-MM-dd"));

                    Con.SetData(Query);
                    ShowSalaries();

                    MessageBox.Show("تم إضافة راتب الموظف !!!");

                    DaysTb.Text = "";
                    AmountTb.Text = "";
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void LogoutLbl_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Salaries obj = new Salaries();
            obj.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Employees obj = new Employees();
            obj.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void DaysTb_TextChanged(object sender, EventArgs e)
        {
            GetSalary();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            // Keep empty if this handler is not wired; actual wired handler may be DeleteBtn_Click_1
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            // Keep empty if this handler is not wired; actual wired handler may be UpdateBtn_Click_1
        }

        // Implemented update logic (wired to UpdateBtn_Click_1)
        private void UpdateBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (Key == 0)
                {
                    MessageBox.Show("اختر راتباً لتعديله !!!");
                    return;
                }

                if (EmpCb.SelectedIndex == -1 || DaysTb.Text == "" || PeriodTb.Text == "")
                {
                    MessageBox.Show("بيانات ناقصة !!!");
                    return;
                }

                if (!int.TryParse(DaysTb.Text, out int workedDays))
                {
                    MessageBox.Show("قيمة الأيام غير صحيحة !!!");
                    return;
                }

                if (workedDays > 31)
                {
                    MessageBox.Show("Day Cann't Be Greater Than 31!!!");
                    return;
                }

                Period = PeriodTb.Value.Date.Month.ToString() + "-" + PeriodTb.Value.Date.Year.ToString();
                int calculatedAmount = DSal * workedDays;

                string Query = @"UPDATE SalaryTbl
                                 SET Employee = {0},
                                     Attendence = {1},
                                     Period = '{2}',
                                     Amount = {3},
                                     PayDate = '{4}'
                                 WHERE SCode = {5}";

                Query = string.Format(Query,
                    EmpCb.SelectedValue.ToString(),
                    workedDays,
                    Period,
                    calculatedAmount,
                    DateTime.Today.Date.ToString("yyyy-MM-dd"),
                    Key);

                Con.SetData(Query);
                ShowSalaries();

                MessageBox.Show("تم تعديل بيانات الراتب !!!");

                DaysTb.Text = "";
                AmountTb.Text = "";
                Key = 0;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        // Implemented delete logic (wired to DeleteBtn_Click_1)
        private void DeleteBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (Key == 0)
                {
                    MessageBox.Show("اختر راتباً لحذفه !!!");
                    return;
                }

                var confirm = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الراتب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    string Query = string.Format("DELETE FROM SalaryTbl WHERE SCode = {0}", Key);
                    Con.SetData(Query);
                    ShowSalaries();

                    MessageBox.Show("تم حذف الراتب !!!");

                    DaysTb.Text = "";
                    AmountTb.Text = "";
                    Key = 0;
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void PeriodTb_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}