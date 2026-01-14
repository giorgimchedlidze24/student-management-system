using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper(string conn)
        {
            connectionString = conn;
        }

        public void AddStudent(Student s)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Students VALUES (@f,@l,@g)", con);
                cmd.Parameters.AddWithValue("@f", s.FirstName);
                cmd.Parameters.AddWithValue("@l", s.LastName);
                cmd.Parameters.AddWithValue("@g", s.GroupId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetStudents()
        {
            SqlDataAdapter da =
                new SqlDataAdapter("SELECT * FROM Students", connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
