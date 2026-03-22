using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class MovieTheatreOccupancy : System.Web.UI.Page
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
                    using (OracleCommand cmd = new OracleCommand("SELECT movie_id, title FROM movie ORDER BY title", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlMovie.DataSource = dt;
                        ddlMovie.DataTextField = "title";
                        ddlMovie.DataValueField = "movie_id";
                        ddlMovie.DataBind();
                        ddlMovie.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select a Movie --", ""));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error load: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ddlMovie.SelectedValue))
            {
                LoadOccupancyData(Convert.ToInt32(ddlMovie.SelectedValue));
            }
            else
            {
                gvOccupancy.DataSource = null;
                gvOccupancy.DataBind();
            }
        }

        private void LoadOccupancyData(int movieId)
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"
                        SELECT *
                        FROM (
                            SELECT m.title as movie_title, c.name as cinema_name, h.hall_number,
                                   h.capacity,
                                   COUNT(t.ticket_id) as tickets_sold,
                                   CASE WHEN h.capacity > 0 THEN ROUND((COUNT(t.ticket_id) / h.capacity) * 100, 2) ELSE 0 END as occupancy_percent,
                                   RANK() OVER (ORDER BY CASE WHEN h.capacity > 0 THEN (COUNT(t.ticket_id) / h.capacity) * 100 ELSE 0 END DESC) as rank_per_movie
                            FROM movie m
                            JOIN showtime s ON m.movie_id = s.movie_id
                            JOIN hall h ON s.hall_id = h.hall_id
                            JOIN cinema c ON h.cinema_id = c.cinema_id
                            LEFT JOIN ticket t ON s.show_id = t.show_id AND t.status_id IN (
                                SELECT status_id FROM ticket_status WHERE status_name = 'PAID'
                            )
                            WHERE m.movie_id = :movie_id
                            GROUP BY m.movie_id, m.title, c.name, h.hall_number, h.capacity
                        )
                        WHERE rank_per_movie <= 3
                        ORDER BY rank_per_movie";
                    
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":movie_id", OracleDbType.Int32).Value = movieId;

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvOccupancy.DataSource = dt;
                    gvOccupancy.DataBind();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }
    }
}