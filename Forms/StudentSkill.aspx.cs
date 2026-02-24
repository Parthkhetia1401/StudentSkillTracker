using System;
using System.Data;
using System.Data.SqlClient;

namespace GandmaroKA
{
    public partial class StudentSkill : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents();
                LoadSkills();
                LoadAssignments();
            }
        }

        private void LoadStudents()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Students", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlStudent.DataSource = dt;
                ddlStudent.DataTextField = "Name";
                ddlStudent.DataValueField = "StudentId";
                ddlStudent.DataBind();
            }
        }

        private void LoadSkills()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Skills", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlSkill.DataSource = dt;
                ddlSkill.DataTextField = "SkillName";
                ddlSkill.DataValueField = "SkillId";
                ddlSkill.DataBind();
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO StudentSkills (StudentId, SkillId, Level) VALUES (@sid,@skid,@lvl)", con);

                cmd.Parameters.AddWithValue("@sid", ddlStudent.SelectedValue);
                cmd.Parameters.AddWithValue("@skid", ddlSkill.SelectedValue);
                cmd.Parameters.AddWithValue("@lvl", ddlLevel.SelectedValue);

                cmd.ExecuteNonQuery();
            }

            LoadAssignments();
        }

        private void LoadAssignments()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlDataAdapter da =
                    new SqlDataAdapter(
                        @"SELECT s.Name, sk.SkillName, ss.Level
                          FROM Students s
                          JOIN StudentSkills ss ON s.StudentId = ss.StudentId
                          JOIN Skills sk ON sk.SkillId = ss.SkillId", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}