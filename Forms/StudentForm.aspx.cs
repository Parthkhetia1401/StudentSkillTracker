using System;
using System.Data;
using System.Data.SqlClient;

namespace GandmaroKA.Forms
{
    public partial class StudentForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadStudents();
        }

        private void LoadStudents()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Students", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Students (Name, Department, Email) VALUES (@n,@d,@e)", con);

                cmd.Parameters.AddWithValue("@n", txtName.Text);
                cmd.Parameters.AddWithValue("@d", txtDept.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);

                cmd.ExecuteNonQuery();
            }

            LoadStudents();
        }
    }
}