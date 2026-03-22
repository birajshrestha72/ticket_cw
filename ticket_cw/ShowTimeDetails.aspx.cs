using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class ShowTimeDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                LoadShowTimes();
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    // Load Movies
                    using (OracleCommand cmd = new OracleCommand("SELECT movie_id, title FROM movie ORDER BY title", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlMovie.DataSource = dt;
                        ddlMovie.DataTextField = "title";
                        ddlMovie.DataValueField = "movie_id";
                        ddlMovie.DataBind();
                        ddlMovie.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Movie --", ""));
                    }

                    // Load Halls
                    using (OracleCommand cmd = new OracleCommand("SELECT h.hall_id, c.name || ' - Hall ' || h.hall_number as hall_info FROM hall h JOIN cinema c ON h.cinema_id = c.cinema_id ORDER BY c.name", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlHall.DataSource = dt;
                        ddlHall.DataTextField = "hall_info";
                        ddlHall.DataValueField = "hall_id";
                        ddlHall.DataBind();
                        ddlHall.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Hall --", ""));
                    }

                    // Load Price Categories
                    using (OracleCommand cmd = new OracleCommand("SELECT price_category_id, category_name FROM price_category ORDER BY category_name", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlPriceCategory.DataSource = dt;
                        ddlPriceCategory.DataTextField = "category_name";
                        ddlPriceCategory.DataValueField = "price_category_id";
                        ddlPriceCategory.DataBind();
                        ddlPriceCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Category --", ""));
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading dropdowns: " + ex.Message, true);
            }
        }

        private void LoadShowTimes()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    // FIXED: Changed base_price to BASE_TICKET_PRICE and removed cinema_id
                    string query = @"SELECT s.show_id, m.title as movie_title, c.name as cinema_name, 
                                            h.hall_number, TO_CHAR(s.show_date, 'DD-MON-YYYY') as show_date,
                                            s.show_time, pc.category_name, s.base_ticket_price
                                     FROM showtime s
                                     JOIN movie m ON s.movie_id = m.movie_id
                                     JOIN hall h ON s.hall_id = h.hall_id
                                     JOIN cinema c ON h.cinema_id = c.cinema_id
                                     JOIN price_category pc ON s.price_category_id = pc.price_category_id
                                     ORDER BY s.show_date DESC";
            
                    OracleDataAdapter da = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvShowTimes.DataSource = dt;
                    gvShowTimes.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading showtimes: " + ex.Message, true);
            }
        }

        // ✅ CREATE
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlMovie.SelectedValue) || string.IsNullOrWhiteSpace(ddlHall.SelectedValue) ||
                    string.IsNullOrWhiteSpace(txtShowDate.Text) || string.IsNullOrWhiteSpace(ddlShowTime.SelectedValue) ||
                    string.IsNullOrWhiteSpace(ddlPriceCategory.SelectedValue) || string.IsNullOrWhiteSpace(txtPrice.Text))
                {
                    DisplayMessage("All fields are required.", true);
                    return;
                }

                int movieId = Convert.ToInt32(ddlMovie.SelectedValue);
                int hallId = Convert.ToInt32(ddlHall.SelectedValue);
                DateTime showDate = DateTime.ParseExact(txtShowDate.Text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                int priceCategoryId = Convert.ToInt32(ddlPriceCategory.SelectedValue);
                decimal basePrice = Convert.ToDecimal(txtPrice.Text);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    // FIXED: Changed base_price to BASE_TICKET_PRICE and removed cinema_id insertion
                    string query = @"INSERT INTO showtime 
                                    (show_id, movie_id, hall_id, show_date, show_time, price_category_id, base_ticket_price)
                                    VALUES ((SELECT NVL(MAX(show_id), 0) + 1 FROM showtime), :movie_id, :hall_id, :show_date, :show_time, :price_category_id, :base_price)";
                    
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":movie_id", OracleDbType.Int32).Value = movieId;
                    cmd.Parameters.Add(":hall_id", OracleDbType.Int32).Value = hallId;
                    cmd.Parameters.Add(":show_date", OracleDbType.Date).Value = showDate;
                    cmd.Parameters.Add(":show_time", OracleDbType.Varchar2).Value = ddlShowTime.SelectedValue;
                    cmd.Parameters.Add(":price_category_id", OracleDbType.Int32).Value = priceCategoryId;
                    cmd.Parameters.Add(":base_price", OracleDbType.Decimal).Value = basePrice;
                    
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Showtime added successfully.", false);
                ClearInputs();
                LoadShowTimes();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error adding showtime: " + ex.Message, true);
            }
        }

        // ✅ UPDATE (NEW - WAS MISSING)
        protected void gvShowTimes_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int showId = Convert.ToInt32(gvShowTimes.DataKeys[e.RowIndex].Value);
                
                // Extract editable values (show_time and base_price) +1 offset for Edit col
                // Time is column index 6. Because we replaced the BoundField with a TemplateField, we use FindControl.
                System.Web.UI.WebControls.DropDownList ddlEditShowTime = (System.Web.UI.WebControls.DropDownList)gvShowTimes.Rows[e.RowIndex].FindControl("ddlEditShowTime");
                string showTime = ddlEditShowTime.SelectedValue;
                
                // Price is column index 7 but has offset +1 for Edit col so it's Cells[8]
                decimal basePrice = Convert.ToDecimal(((System.Web.UI.WebControls.TextBox)gvShowTimes.Rows[e.RowIndex].Cells[7].Controls[0]).Text);

                if (string.IsNullOrWhiteSpace(showTime) || basePrice <= 0)
                {
                    DisplayMessage("Show time and price must be valid.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    // FIXED: Changed base_price to BASE_TICKET_PRICE
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE showtime SET show_time = :show_time, base_ticket_price = :base_price WHERE show_id = :id", con);
                    cmd.Parameters.Add(":show_time", OracleDbType.Varchar2).Value = showTime;
                    cmd.Parameters.Add(":base_price", OracleDbType.Decimal).Value = basePrice;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = showId;
                    cmd.ExecuteNonQuery();
                }

                gvShowTimes.EditIndex = -1;
                DisplayMessage("Showtime updated successfully.", false);
                LoadShowTimes();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating showtime: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        // ✅ DELETE
        protected void gvShowTimes_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int showId = Convert.ToInt32(gvShowTimes.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    OracleCommand chkTickets = new OracleCommand("SELECT COUNT(*) FROM ticket WHERE show_id = :id", con);
                    chkTickets.Parameters.Add(":id", OracleDbType.Int32).Value = showId;
                    int hasTickets = Convert.ToInt32(chkTickets.ExecuteScalar());

                    if(hasTickets > 0)
                    {
                        DisplayMessage("Cannot delete showtime with existing tickets.", true);
                        return;
                    }

                    OracleCommand cmd = new OracleCommand("DELETE FROM showtime WHERE show_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = showId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Showtime deleted successfully.", false);
                LoadShowTimes();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting showtime: " + ex.Message, true);
            }
        }

        protected void gvShowTimes_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvShowTimes.EditIndex = e.NewEditIndex;
            LoadShowTimes();
        }

        protected void gvShowTimes_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvShowTimes.EditIndex = -1;
            LoadShowTimes();
        }

        private void DisplayMessage(string message, bool isError)
        {
            System.Web.UI.WebControls.Label lblMessage = (System.Web.UI.WebControls.Label)FindControl("lblMessage");
            if (lblMessage != null)
            {
                lblMessage.Text = message;
                lblMessage.CssClass = isError ? "message-error" : "message-success";
                lblMessage.Visible = true;
            }
        }

        private void ClearInputs()
        {
            ddlMovie.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            txtShowDate.Text = "";
            ddlShowTime.SelectedIndex = 0;
            ddlPriceCategory.SelectedIndex = 0;
            txtPrice.Text = "";
        }
    }
}