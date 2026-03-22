using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class MovieDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        private void LoadMovies()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    // FIXED: Include all necessary columns
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT movie_id, title, genre, duration, language, rating, release_date, status FROM movie ORDER BY title", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvMovies.DataSource = dt;
                    gvMovies.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading movies: " + ex.Message, true);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDuration.Text))
                {
                    DisplayMessage("Title and Duration are required.", true);
                    return;
                }

                int duration = Convert.ToInt32(txtDuration.Text);
                DateTime? releaseDate = null;
                if (!string.IsNullOrWhiteSpace(txtReleaseDate.Text))
                {
                    releaseDate = DateTime.ParseExact(txtReleaseDate.Text, "yyyy-MM-dd", 
                        System.Globalization.CultureInfo.InvariantCulture);
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO movie (movie_id, title, genre, duration, language, rating, release_date, status) " +
                        "VALUES ((SELECT NVL(MAX(movie_id), 0) + 1 FROM movie), :title, :genre, :duration, :language, :rating, :release_date, :status)", con);
                    
                    cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtTitle.Text;
                    cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = txtGenre.Text ?? "";
                    cmd.Parameters.Add(":duration", OracleDbType.Int32).Value = duration;
                    cmd.Parameters.Add(":language", OracleDbType.Varchar2).Value = txtLanguage.Text ?? "";
                    cmd.Parameters.Add(":rating", OracleDbType.Varchar2).Value = txtRating.Text ?? "";
                    cmd.Parameters.Add(":release_date", OracleDbType.Date).Value = releaseDate ?? (object)DBNull.Value;
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlStatus.SelectedValue;
                    
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Movie added successfully.", false);
                ClearInputs();
                LoadMovies();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error adding movie: " + ex.Message, true);
            }
        }

        protected void gvMovies_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int movieId = Convert.ToInt32(gvMovies.DataKeys[e.RowIndex].Value);
                
                string title = ((System.Web.UI.WebControls.TextBox)gvMovies.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
                string genre = ((System.Web.UI.WebControls.TextBox)gvMovies.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
                int duration = Convert.ToInt32(((System.Web.UI.WebControls.TextBox)gvMovies.Rows[e.RowIndex].Cells[3].Controls[0]).Text);
                string language = ((System.Web.UI.WebControls.TextBox)gvMovies.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
                string rating = ((System.Web.UI.WebControls.TextBox)gvMovies.Rows[e.RowIndex].Cells[5].Controls[0]).Text;
                string status = ((System.Web.UI.WebControls.TextBox)gvMovies.Rows[e.RowIndex].Cells[6].Controls[0]).Text;

                if (string.IsNullOrWhiteSpace(title) || duration <= 0)
                {
                    DisplayMessage("Title and Duration (>0) are required.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE movie SET title = :title, genre = :genre, duration = :duration, language = :language, rating = :rating, status = :status WHERE movie_id = :id", con);
                    
                    cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = title;
                    cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = genre ?? "";
                    cmd.Parameters.Add(":duration", OracleDbType.Int32).Value = duration;
                    cmd.Parameters.Add(":language", OracleDbType.Varchar2).Value = language ?? "";
                    cmd.Parameters.Add(":rating", OracleDbType.Varchar2).Value = rating ?? "";
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = status;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = movieId;
                    
                    cmd.ExecuteNonQuery();
                }

                gvMovies.EditIndex = -1;
                DisplayMessage("Movie updated successfully.", false);
                LoadMovies();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating movie: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        protected void gvMovies_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int movieId = Convert.ToInt32(gvMovies.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    OracleCommand chkShows = new OracleCommand("SELECT COUNT(*) FROM showtime WHERE movie_id = :id", con);
                    chkShows.Parameters.Add(":id", OracleDbType.Int32).Value = movieId;
                    int hasShows = Convert.ToInt32(chkShows.ExecuteScalar());

                    if(hasShows > 0)
                    {
                        DisplayMessage("Cannot delete movie with existing showtimes.", true);
                        return;
                    }

                    OracleCommand cmd = new OracleCommand("DELETE FROM movie WHERE movie_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = movieId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Movie deleted successfully.", false);
                LoadMovies();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting movie: " + ex.Message, true);
            }
        }

        protected void gvMovies_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvMovies.EditIndex = e.NewEditIndex;
            LoadMovies();
        }

        protected void gvMovies_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvMovies.EditIndex = -1;
            LoadMovies();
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
            txtTitle.Text = "";
            txtGenre.Text = "";
            txtDuration.Text = "";
            txtLanguage.Text = "";
            txtRating.Text = "";
            txtReleaseDate.Text = "";
            ddlStatus.SelectedIndex = 0;
        }
    }
}