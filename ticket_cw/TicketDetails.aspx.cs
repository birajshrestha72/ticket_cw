using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class TicketDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                LoadTickets();
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    // Load Users
                    using (OracleCommand cmd = new OracleCommand("SELECT user_id, full_name FROM users WHERE status='ACTIVE' ORDER BY full_name", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlUser.DataSource = dt;
                        ddlUser.DataTextField = "full_name";
                        ddlUser.DataValueField = "user_id";
                        ddlUser.DataBind();
                        ddlUser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select User --", ""));
                    }

                    // Load Showtimes
                    using (OracleCommand cmd = new OracleCommand(@"
                        SELECT s.show_id, m.title || ' (' || TO_CHAR(s.show_date, 'DD-MON-YYYY') || ' ' || 
                               s.show_time || ')' as show_info
                        FROM showtime s
                        JOIN movie m ON s.movie_id = m.movie_id
                        ORDER BY s.show_date DESC", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlShowTime.DataSource = dt;
                        ddlShowTime.DataTextField = "show_info";
                        ddlShowTime.DataValueField = "show_id";
                        ddlShowTime.DataBind();
                        ddlShowTime.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Showtime --", ""));
                    }

                    // Load Ticket Status
                    using (OracleCommand cmd = new OracleCommand("SELECT status_id, status_name FROM ticket_status ORDER BY status_name", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlStatus.DataSource = dt;
                        ddlStatus.DataTextField = "status_name";
                        ddlStatus.DataValueField = "status_id";
                        ddlStatus.DataBind();
                        ddlStatus.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Status --", ""));
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading dropdowns: " + ex.Message, true);
            }
        }

        private void LoadTickets()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"SELECT t.ticket_id, u.full_name, m.title, c.name as cinema_name,
                                            t.seat_number, t.actual_price, ts.status_name, ts.status_id,
                                            TO_CHAR(t.booking_datetime, 'DD-MON-YYYY HH24:MI') as booking_datetime
                                     FROM ticket t
                                     JOIN users u ON t.user_id = u.user_id
                                     JOIN showtime s ON t.show_id = s.show_id
                                     JOIN movie m ON s.movie_id = m.movie_id
                                     JOIN hall h ON s.hall_id = h.hall_id
                                     JOIN cinema c ON h.cinema_id = c.cinema_id
                                     JOIN ticket_status ts ON t.status_id = ts.status_id
                                     ORDER BY s.show_date DESC";

                    OracleDataAdapter da = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading tickets: " + ex.Message, true);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlUser.SelectedValue) || string.IsNullOrWhiteSpace(ddlShowTime.SelectedValue) ||
                    string.IsNullOrWhiteSpace(ddlStatus.SelectedValue) || string.IsNullOrWhiteSpace(txtSeat.Text) ||
                    string.IsNullOrWhiteSpace(txtPrice.Text))
                {
                    DisplayMessage("All fields are required.", true);
                    return;
                }

                int userId = Convert.ToInt32(ddlUser.SelectedValue);
                int showId = Convert.ToInt32(ddlShowTime.SelectedValue);
                int statusId = Convert.ToInt32(ddlStatus.SelectedValue);
                decimal basePrice = Convert.ToDecimal(txtPrice.Text);

                // Split seat string by comma and remove empty spaces
                string[] seats = txtSeat.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    // Fetch Movie ID and Show Date for Dynamic Pricing
                    int movieId = 0;
                    DateTime showDate = DateTime.Now;
                    using (OracleCommand fetchCmd = new OracleCommand("SELECT movie_id, show_date FROM showtime WHERE show_id = :show_id", con))
                    {
                        fetchCmd.Parameters.Add(":show_id", OracleDbType.Int32).Value = showId;
                        using (OracleDataReader reader = fetchCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                movieId = Convert.ToInt32(reader["movie_id"]);
                                showDate = Convert.ToDateTime(reader["show_date"]);
                            }
                        }
                    }

                    // Calculate actual price using our new BusinessLogic
                    decimal actualPrice = ticket_cw.Helpers.BusinessLogic.CalculateDynamicPrice(movieId, showDate, basePrice);

                    using (OracleTransaction trans = con.BeginTransaction())
                    {
                        try
                        {
                            foreach (string rawSeat in seats)
                            {
                                string seat = rawSeat.Trim();
                                if (string.IsNullOrEmpty(seat)) continue;

                                string query = @"INSERT INTO ticket 
                                                (ticket_id, user_id, show_id, seat_number, actual_price, status_id, booking_datetime)
                                                VALUES ((SELECT NVL(MAX(ticket_id), 0) + 1 FROM ticket), :user_id, :show_id, :seat_number, :price, :status_id, SYSDATE)";

                                using (OracleCommand cmd = new OracleCommand(query, con))
                                {
                                    cmd.Transaction = trans;
                                    cmd.Parameters.Add(":user_id", OracleDbType.Int32).Value = userId;
                                    cmd.Parameters.Add(":show_id", OracleDbType.Int32).Value = showId;
                                    cmd.Parameters.Add(":seat_number", OracleDbType.Varchar2).Value = seat;
                                    // Use calculated dynamic price instead of base price alone!
                                    cmd.Parameters.Add(":price", OracleDbType.Decimal).Value = actualPrice; 
                                    cmd.Parameters.Add(":status_id", OracleDbType.Int32).Value = statusId;

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            trans.Commit();
                            DisplayMessage($"Successfully booked {seats.Length} ticket(s) at actual price ₹{actualPrice:N2} each.", false);
                        }
                        catch (Exception innerEx)
                        {
                            trans.Rollback();
                            throw new Exception("Transaction failed: " + innerEx.Message);
                        }
                    }
                }

                ClearInputs();
                LoadTickets();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error booking ticket: " + ex.Message, true);
            }
        }

        protected void gvTickets_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            try
            {
                gvTickets.EditIndex = e.NewEditIndex;
                LoadTickets();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error entering edit mode: " + ex.Message, true);
            }
        }

        protected void gvTickets_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow && (e.Row.RowState & System.Web.UI.WebControls.DataControlRowState.Edit) > 0)
            {
                System.Web.UI.WebControls.DropDownList ddlEditStatus = (System.Web.UI.WebControls.DropDownList)e.Row.FindControl("ddlEditStatus");
                System.Web.UI.WebControls.HiddenField hfStatusId = (System.Web.UI.WebControls.HiddenField)e.Row.FindControl("hfStatusId");

                if (ddlEditStatus != null && hfStatusId != null)
                {
                    using (OracleConnection con = DbHelper.GetConnection())
                    {
                        con.Open();
                        using (OracleCommand cmd = new OracleCommand("SELECT status_id, status_name FROM ticket_status ORDER BY status_name", con))
                        {
                            OracleDataAdapter da = new OracleDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            ddlEditStatus.DataSource = dt;
                            ddlEditStatus.DataTextField = "status_name";
                            ddlEditStatus.DataValueField = "status_id";
                            ddlEditStatus.DataBind();
                            
                            try { ddlEditStatus.SelectedValue = hfStatusId.Value; } catch { }
                        }
                    }
                }
            }
        }


        protected void gvTickets_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(gvTickets.DataKeys[e.RowIndex].Value);

                // Extract edited values from the TextBox controls in edit mode
                // AutoGenerateDelete is also true, so columns check: 0:Edit, 1:Delete, 2:ID, 3:User, 4:Movie, 5:Cinema, 6:Seat, 7:Price, 8:Status(Template), 9:Date.
                string seatNumber = ((System.Web.UI.WebControls.TextBox)gvTickets.Rows[e.RowIndex].Cells[6].Controls[0]).Text;
                string priceText = ((System.Web.UI.WebControls.TextBox)gvTickets.Rows[e.RowIndex].Cells[7].Controls[0]).Text;
                
                System.Web.UI.WebControls.DropDownList ddlEditStatus = (System.Web.UI.WebControls.DropDownList)gvTickets.Rows[e.RowIndex].FindControl("ddlEditStatus");
                int statusId = Convert.ToInt32(ddlEditStatus.SelectedValue);

                if (string.IsNullOrWhiteSpace(seatNumber) || string.IsNullOrWhiteSpace(priceText))
                {
                    DisplayMessage("Seat number and price are required.", true);
                    e.Cancel = true;
                    return;
                }

                decimal price = Convert.ToDecimal(priceText);

                if (price <= 0)
                {
                    DisplayMessage("Price must be greater than 0.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"UPDATE ticket 
                                    SET seat_number = :seat, actual_price = :price, status_id = :status
                                    WHERE ticket_id = :id";

                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":seat", OracleDbType.Varchar2).Value = seatNumber;
                    cmd.Parameters.Add(":price", OracleDbType.Decimal).Value = price;
                    cmd.Parameters.Add(":status", OracleDbType.Int32).Value = statusId;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = ticketId;

                    cmd.ExecuteNonQuery();
                }

                gvTickets.EditIndex = -1;
                DisplayMessage("Ticket updated successfully.", false);
                LoadTickets();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating ticket: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        protected void gvTickets_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            try
            {
                gvTickets.EditIndex = -1;
                LoadTickets();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error canceling edit: " + ex.Message, true);
            }
        }

        protected void gvTickets_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(gvTickets.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM ticket WHERE ticket_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = ticketId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Ticket deleted successfully.", false);
                LoadTickets();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting ticket: " + ex.Message, true);
            }
        }

        private void DisplayMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message-error" : "message-success";
            lblMessage.Visible = true;
        }

        private void ClearInputs()
        {
            ddlUser.SelectedIndex = 0;
            ddlShowTime.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtSeat.Text = "";
            txtPrice.Text = "";
        }
    }
}