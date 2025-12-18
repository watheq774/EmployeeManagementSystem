using System;
using System.Data;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Departments : Form
    {
        Functions Con;
        public Departments()
        {
            InitializeComponent();
            Con = new Functions();
            ShowDepartments();
        }

        private void ShowDepartments()
        {
            try
            {
                string Query = "SELECT DepId, DepName FROM DepartmentTbl";
                DepList.DataSource = Con.GetData(Query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ عند عرض الأقسام: " + ex.Message);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        // دالة الاضافة
        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string dep = DepNameTb.Text.Trim();
                if (string.IsNullOrWhiteSpace(dep))
                {
                    MessageBox.Show("الرجاء إدخال اسم القسم!");
                    return;
                }

                // حماية بسيطة ضد الاقتباسات المفردة
                dep = dep.Replace("'", "''");

                // تحقق من التكرار
                string checkQuery = string.Format("SELECT COUNT(*) AS C FROM DepartmentTbl WHERE DepName = '{0}'", dep);
                DataTable chk = Con.GetData(checkQuery);
                int exists = Convert.ToInt32(chk.Rows[0]["C"]);
                if (exists > 0)
                {
                    MessageBox.Show("هذا القسم موجود بالفعل!");
                    return;
                }

                string Query = string.Format("INSERT INTO DepartmentTbl (DepName) VALUES ('{0}')", dep);
                Con.SetData(Query);
                ShowDepartments();
                MessageBox.Show("تم إضافة القسم بنجاح!");
                DepNameTb.Text = "";
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        int Key = 0;

        // تحرير/تعديل
        private void FditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string dep = DepNameTb.Text.Trim();
                if (string.IsNullOrWhiteSpace(dep))
                {
                    MessageBox.Show("الرجاء إدخال اسم القسم!");
                    return;
                }

                if (Key == 0)
                {
                    MessageBox.Show("الرجاء اختيار قسم من القائمة للتعديل!");
                    return;
                }

                dep = dep.Replace("'", "''");

                string Query = string.Format("UPDATE DepartmentTbl SET DepName = '{0}' WHERE DepId = {1}", dep, Key);
                Con.SetData(Query);
                ShowDepartments();
                MessageBox.Show("تم تحديث القسم بنجاح!");
                DepNameTb.Text = "";
                Key = 0;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        // حذف
        private void Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Key == 0)
                {
                    MessageBox.Show("الرجاء اختيار قسم من القائمة للحذف!");
                    return;
                }

                string dep = DepNameTb.Text.Trim();
                if (string.IsNullOrWhiteSpace(dep))
                {
                    MessageBox.Show("الرجاء إدخال اسم القسم!");
                    return;
                }

                // تحقق أن لا يوجد موظفين مرتبطين بالقسم (بما أن جدول الموظفين يخزن اسم القسم في EmpDep في مشروعك)
                string depEsc = dep.Replace("'", "''");
                string checkEmpQuery = string.Format("SELECT COUNT(*) AS C FROM EmployeeTbl WHERE EmpDep = '{0}'", depEsc);
                DataTable chk = Con.GetData(checkEmpQuery);
                int used = Convert.ToInt32(chk.Rows[0]["C"]);
                if (used > 0)
                {
                    MessageBox.Show("لا يمكن حذف هذا القسم لأنه مرتبط بموظفين. انقل أو احذف الموظفين أولاً.");
                    return;
                }

                var confirm = MessageBox.Show("هل أنت متأكد من حذف هذا القسم؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                string Query = string.Format("DELETE FROM DepartmentTbl WHERE DepId = {0}", Key);
                Con.SetData(Query);
                ShowDepartments();
                MessageBox.Show("تم حذف القسم بنجاح!");
                DepNameTb.Text = "";
                Key = 0;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void EmpLbl_Click(object sender, EventArgs e)
        {
            Employees obj = new Employees();
            obj.Show();
            this.Hide();
        }

        private void Departments_Load(object sender, EventArgs e)
        {

        }

        // عندما يضغط المستخدم على صف في الـ DataGridView
        private void DepList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DepList.SelectedRows.Count > 0)
            {
                DepNameTb.Text = DepList.SelectedRows[0].Cells["DepName"].Value.ToString();
                if (string.IsNullOrWhiteSpace(DepNameTb.Text))
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(DepList.SelectedRows[0].Cells["DepId"].Value.ToString());
                }
            }
        }

        private void SalaryLbl_Click(object sender, EventArgs e)
        {
            Salaries obj = new Salaries();
            obj.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Employees obj = new Employees();
            obj.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void DepNameTb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}