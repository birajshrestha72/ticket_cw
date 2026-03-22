using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class UserTicket : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter da = new OracleDataAdapter("SELECT user_id, full_name FROM users WHERE status='ACTIVE' ORDER BY full_name", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "full_name";
                    ddlUser.DataValueField = "user_id";
                    ddlUser.DataBind();
                    ddlUser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select User --", ""));
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading users: " + ex.Message, true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlUser.SelectedValue))
            {
                DisplayMessage("Please select a user.", true);
                return;
            }

            LoadUserTickets(Convert.ToInt32(ddlUser.SelectedValue));
        }

        private void LoadUserTickets(int userId)
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"SELECT u.user_id, u.full_name, u.email, m.title, 
                                            c.name as cinema_name, t.seat_number, 
                                            t.actual_price, ts.status_name, t.booking_datetime
                                     FROM ticket t
                                     JOIN users u ON t.user_id = u.user_id
                                     JOIN showtime s ON t.show_id = s.show_id
                                     JOIN movie m ON s.movie_id = m.movie_id
                                     JOIN ticket_status ts ON t.status_id = ts.status_id
                                     JOIN hall h ON s.hall_id = h.hall_id
                                     JOIN cinema c ON h.cinema_id = c.cinema_id
                                     WHERE t.user_id = :user_id
                                     AND t.booking_datetime >= ADD_MONTHS(SYSDATE, -6)
                                     ORDER BY t.booking_datetime DESC";
                    
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":user_id", OracleDbType.Int32).Value = userId;
                    
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    if (dt.Rows.Count > 0)
                    {
                        gvUserTickets.DataSource = dt;
                        gvUserTickets.DataBind();
                        lblMessage.Visible = false;
                    }
                    else
                    {
                        DisplayMessage("No tickets found for this user.", false);
                        gvUserTickets.DataSource = null;
                        gvUserTickets.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error: " + ex.Message, true);
            }
        }

        private void DisplayMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message-error" : "message-success";
            lblMessage.Visible = true;
        }
    }
}