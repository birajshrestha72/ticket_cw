using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class HallDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCinemaDropdown();
                LoadHalls();
            }
        }

        private void LoadCinemaDropdown()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter da = new OracleDataAdapter("SELECT cinema_id, name FROM cinema ORDER BY name", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlCinema.DataSource = dt;
                    ddlCinema.DataTextField = "name";
                    ddlCinema.DataValueField = "cinema_id";
                    ddlCinema.DataBind();
                    ddlCinema.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Cinema --", ""));
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading cinemas: " + ex.Message, true);
            }
        }

        private void LoadHalls()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT h.hall_id, h.cinema_id, c.name as cinema_name, h.hall_number, h.capacity, h.screen_type, h.status " +
                        "FROM hall h JOIN cinema c ON h.cinema_id = c.cinema_id ORDER BY c.name, h.hall_number", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvHalls.DataSource = dt;
                    gvHalls.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading halls: " + ex.Message, true);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlCinema.SelectedValue) || string.IsNullOrWhiteSpace(txtHallNumber.Text) ||
                    string.IsNullOrWhiteSpace(txtCapacity.Text))
                {
                    DisplayMessage("Cinema, Hall Number, and Capacity are required.", true);
                    return;
                }

                int cinemaId = Convert.ToInt32(ddlCinema.SelectedValue);
                int hallNumber = Convert.ToInt32(txtHallNumber.Text);
                int capacity = Convert.ToInt32(txtCapacity.Text);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO hall (hall_id, cinema_id, hall_number, capacity, screen_type, status) " +
                        "VALUES ((SELECT NVL(MAX(hall_id), 0) + 1 FROM hall), :cinema_id, :hall_number, :capacity, :screen_type, :status)", con);
                    
                    cmd.Parameters.Add(":cinema_id", OracleDbType.Int32).Value = cinemaId;
                    cmd.Parameters.Add(":hall_number", OracleDbType.Int32).Value = hallNumber;
                    cmd.Parameters.Add(":capacity", OracleDbType.Int32).Value = capacity;
                    cmd.Parameters.Add(":screen_type", OracleDbType.Varchar2).Value = ddlScreenType.SelectedValue;
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlStatus.SelectedValue;
                    
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Hall added successfully.", false);
                ClearInputs();
                LoadHalls();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error adding hall: " + ex.Message, true);
            }
        }

        protected void gvHalls_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int hallId = Convert.ToInt32(gvHalls.DataKeys[e.RowIndex].Value);
                
                int hallNumber = Convert.ToInt32(((System.Web.UI.WebControls.TextBox)gvHalls.Rows[e.RowIndex].Cells[3].Controls[0]).Text);
                int capacity = Convert.ToInt32(((System.Web.UI.WebControls.TextBox)gvHalls.Rows[e.RowIndex].Cells[4].Controls[0]).Text);

                if (hallNumber <= 0 || capacity <= 0)
                {
                    DisplayMessage("Hall Number and Capacity must be greater than 0.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE hall SET hall_number = :hall_number, capacity = :capacity WHERE hall_id = :id", con);
                    
                    cmd.Parameters.Add(":hall_number", OracleDbType.Int32).Value = hallNumber;
                    cmd.Parameters.Add(":capacity", OracleDbType.Int32).Value = capacity;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = hallId;
                    
                    cmd.ExecuteNonQuery();
                }

                gvHalls.EditIndex = -1;
                DisplayMessage("Hall updated successfully.", false);
                LoadHalls();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating hall: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        protected void gvHalls_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int hallId = Convert.ToInt32(gvHalls.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    OracleCommand chkShows = new OracleCommand("SELECT COUNT(*) FROM showtime WHERE hall_id = :id", con);
                    chkShows.Parameters.Add(":id", OracleDbType.Int32).Value = hallId;
                    int hasShows = Convert.ToInt32(chkShows.ExecuteScalar());

                    if(hasShows > 0)
                    {
                        DisplayMessage("Cannot delete hall with existing showtimes.", true);
                        return;
                    }

                    OracleCommand cmd = new OracleCommand("DELETE FROM hall WHERE hall_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = hallId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Hall deleted successfully.", false);
                LoadHalls();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting hall: " + ex.Message, true);
            }
        }

        protected void gvHalls_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvHalls.EditIndex = e.NewEditIndex;
            LoadHalls();
        }

        protected void gvHalls_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvHalls.EditIndex = -1;
            LoadHalls();
        }

        private void DisplayMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message-error" : "message-success";
            lblMessage.Visible = true;
        }

        private void ClearInputs()
        {
            ddlCinema.SelectedIndex = 0;
            txtHallNumber.Text = "";
            txtCapacity.Text = "";
            ddlScreenType.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
        }
    }
}