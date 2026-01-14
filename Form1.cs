using System;
using System.Configuration;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class Form1 : Form
    {
        string connectionString =
        ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFirst.Text == "" || txtLast.Text == "")
            {
                MessageBox.Show("შეავსე ყველა ველი");
                return;
            }

            Student s = new Student(txtFirst.Text, txtLast.Text, 1);
            DatabaseHelper db = new DatabaseHelper(connectionString);
            db.AddStudent(s);

            MessageBox.Show("სტუდენტი დაემატა");
            dataGridView1.DataSource = db.GetStudents();
        }
    }
}
