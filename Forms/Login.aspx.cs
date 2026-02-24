using System;
using System.Data.SqlClient;

namespace GandmaroKA
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Role FROM Users WHERE Username=@u AND Password=@p", con);

                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string role = dr["Role"].ToString();

                    if (role == "Admin")
                        Response.Redirect("Admin.aspx");
                    else
                        Response.Redirect("StudentForm.aspx");
                }
                else
                {
                    lblMsg.Text = "Invalid Login";
                }
            }
        }
    }
}