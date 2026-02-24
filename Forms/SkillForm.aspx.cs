using System;
using System.Data;
using System.Data.SqlClient;

namespace GandmaroKA
{
    public partial class SkillForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadSkills();
        }

        private void LoadSkills()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Skills", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnAddSkill_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Skills (SkillName) VALUES (@s)", con);

                cmd.Parameters.AddWithValue("@s", txtSkill.Text);
                cmd.ExecuteNonQuery();
            }

            LoadSkills();
        }

        protected void GridView1_RowDeleting(object sender,
            System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Skills WHERE SkillId=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadSkills();
        }
    }
}