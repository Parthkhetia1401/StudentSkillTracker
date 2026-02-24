using System;
using System.Data;
using System.Data.SqlClient;

namespace GandmaroKA.Forms
{
    public partial class ReportForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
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
}