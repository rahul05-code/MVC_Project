using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MVC_Project.DBCONTEXT
{
    public class Student
    {
        public void AddStudent(Student s)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\rkanz\\source\\repos\\MVC_Project\\App_Data\\Database1.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("INSERT INTO Student VALUES (@Name, @City)", conn);

            cmd.Parameters.AddWithValue("@Name", s.name);
            cmd.Parameters.AddWithValue("@City", s.city);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}