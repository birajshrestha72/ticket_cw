using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardMetrics();
                LoadRecentTickets();
            }
        }

        private void LoadDashboardMetrics()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    // Total Users
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM users WHERE status='ACTIVE'", con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalUsers.Text = result != null ? result.ToString() : "0";
                    }

                    // Total Movies (NOW_SHOWING)
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM movie WHERE status='NOW_SHOWING'", con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalMovies.Text = result != null ? result.ToString() : "0";
                    }

                    // Total Tickets (PAID only)
                    using (OracleCommand cmd = new OracleCommand(@"
                        SELECT COUNT(*) FROM ticket t
                        JOIN ticket_status ts ON t.status_id = ts.status_id
                        WHERE ts.status_name='PAID'", con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalTickets.Text = result != null ? result.ToString() : "0";
                    }

                    // Total Revenue (PAID tickets only)
                    using (OracleCommand cmd = new OracleCommand(@"
                        SELECT NVL(SUM(t.actual_price), 0) FROM ticket t
                        JOIN ticket_status ts ON t.status_id = ts.status_id
                        WHERE ts.status_name='PAID'", con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalRevenue.Text = result != null ? "₹" + Convert.ToDecimal(result).ToString("N2") : "₹0";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Dashboard Error: " + ex.Message);
            }
        }

        private void LoadRecentTickets()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"
                        SELECT t.ticket_id, u.full_name, m.title, c.name as cinema, 
                               t.seat_number, t.actual_price, 
                               TO_CHAR(t.booking_datetime, 'DD-MMM-YYYY') as payment_datetime
                        FROM ticket t
                        JOIN showtime s ON t.show_id = s.show_id
                        JOIN movie m ON s.movie_id = m.movie_id
                        JOIN hall h ON s.hall_id = h.hall_id
                        JOIN cinema c ON h.cinema_id = c.cinema_id
                        JOIN ticket_status ts ON t.status_id = ts.status_id
                        WHERE ts.status_name = 'PAID'
                        ORDER BY t.booking_datetime DESC
                        FETCH FIRST 10 ROWS ONLY";

                    OracleDataAdapter da = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvRecentTickets.DataSource = dt;
                    gvRecentTickets.DataBind();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Tickets Load Error: " + ex.Message);
            }
        }
    }
}