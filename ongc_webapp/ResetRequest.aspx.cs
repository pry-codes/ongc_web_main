using System;
using System.Configuration;
using System.Web.UI;
using Npgsql;

namespace ongc_webapp
{
    public partial class ResetRequest : System.Web.UI.Page
    {
        private string connString =
            ConfigurationManager
            .ConnectionStrings["PostgresConnection"]
            .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string employeeId = txtEmployeeId.Text.Trim();
            string email = txtEmail.Text.Trim();

            // BASIC VALIDATION
            if (string.IsNullOrEmpty(employeeId) ||
                string.IsNullOrEmpty(email))
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "BlankFields",
                    "alert('Please fill all fields.');",
                    true
                );
                return;
            }

            try
            {
                using (NpgsqlConnection conn =
                    new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO password_reset_requests
                        (
                            employee_id,
                            corporate_email,
                            status
                        )
                        VALUES
                        (
                            @EmployeeId,
                            @Email,
                            'PENDING'
                        )";

                    using (NpgsqlCommand cmd =
                        new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@EmployeeId",
                            employeeId
                        );

                        cmd.Parameters.AddWithValue(
                            "@Email",
                            email
                        );

                        cmd.ExecuteNonQuery();
                    }
                }

                // SUCCESS MESSAGE
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "Success",
                    "alert('Password reset request submitted. Awaiting administrator approval.');",
                    true
                );

                // CLEAR FIELDS
                txtEmployeeId.Text = "";
                txtEmail.Text = "";
            }
            catch (Exception ex)
            {
                string msg = ex.Message.Replace("'", "");

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "Error",
                    "alert('Error: " + msg + "');",
                    true
                );
            }
        }
    }
}