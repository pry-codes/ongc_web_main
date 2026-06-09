using System;
using System.Configuration;
using System.Data;
using Npgsql;

namespace ongc_webapp
{
    public partial class Dashboard : System.Web.UI.Page
    {
        private string connString = ConfigurationManager.ConnectionStrings["PostgresConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Keep your secure login verification check active
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // 2. Fetch data from PostgreSQL only on initial clean page load
            if (!IsPostBack)
            {
                LoadLiveSystemSummary();
            }
        }

        private void LoadLiveSystemSummary()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string countQuery = "SELECT COUNT(*) AS total_files FROM indexed_documents";
                using (NpgsqlCommand cmd = new NpgsqlCommand(countQuery, conn))
                {
                    object result = cmd.ExecuteScalar();
                    long totalFiles = (result != null) ? Convert.ToInt64(result) : 0;

                    lblTotalFiles.Text = string.Format("{0:N0}", totalFiles);
                    lblIndexedSuccess.Text = string.Format("{0:N0}", totalFiles);
                    lblPendingIndexing.Text = "0";

                    string userStatsQuery =
                    @"
                    SELECT
                        SUM(CASE WHEN account_status='APPROVED' THEN 1 ELSE 0 END) AS approved,
                        SUM(CASE WHEN account_status='PENDING' THEN 1 ELSE 0 END) AS pending,
                        SUM(CASE WHEN account_status='REJECTED' THEN 1 ELSE 0 END) AS rejected
                    FROM users";

                    using (NpgsqlCommand cmdUsers =
                    new NpgsqlCommand(userStatsQuery, conn))
                    {
                        using (NpgsqlDataReader dr =
                            cmdUsers.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                lblApprovedUsers.Text =
                                    Convert.ToString(dr["approved"]);

                                lblPendingUsers.Text =
                                    Convert.ToString(dr["pending"]);

                                lblRejectedUsers.Text =
                                    Convert.ToString(dr["rejected"]);
                            }
                        }
                    }
                }

                // Pull down the 3 most recently uploaded files for the activity table logs
                string logQuery = @"
                    SELECT index_id, file_name, upload_date, upload_time, 
                           CASE WHEN doc_type IS NOT NULL THEN 'Success' ELSE 'In Progress' END as file_status
                    FROM public.indexed_documents 
                    ORDER BY upload_date DESC, upload_time DESC 
                    LIMIT 3";
                
                using (NpgsqlCommand cmd2 = new NpgsqlCommand(logQuery, conn))
                {
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd2))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        rptRecentLogs.DataSource = dt;
                        rptRecentLogs.DataBind();
                    }
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}