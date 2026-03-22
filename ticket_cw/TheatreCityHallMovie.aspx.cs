using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class TheatreCityHallMovie : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheatreHalls();
            }
        }

        private void LoadTheatreHalls()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    // Load Cinema/Halls (Foreign Keys)
                    using (OracleCommand cmd = new OracleCommand("SELECT h.hall_id, c.name || ' - Hall ' || h.hall_number as hall_info FROM hall h JOIN cinema c ON h.cinema_id = c.cinema_id ORDER BY c.name", con))
                    {
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlTheatreHall.DataSource = dt;
                        ddlTheatreHall.DataTextField = "hall_info";
                        ddlTheatreHall.DataValueField = "hall_id";
                        ddlTheatreHall.DataBind();
                        ddlTheatreHall.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select a Theatre & Hall --", ""));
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
            if (!string.IsNullOrWhiteSpace(ddlTheatreHall.SelectedValue))
            {
                LoadTheatreMapping(Convert.ToInt32(ddlTheatreHall.SelectedValue));
            }
            else
            {
                gvTheatreMapping.DataSource = null;
                gvTheatreMapping.DataBind();
            }
        }

        private void LoadTheatreMapping(int hallId)
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"SELECT c.cinema_id, c.name as cinema_name, c.location, h.hall_number,
                                            h.capacity, h.screen_type, m.title as movie_title, 
                                            TO_CHAR(s.show_date, 'DD-MON-YYYY') as show_date,
                                            COUNT(s.show_id) as show_count
                                     FROM cinema c
                                     JOIN hall h ON c.cinema_id = h.cinema_id
                                     JOIN showtime s ON h.hall_id = s.hall_id
                                     JOIN movie m ON s.movie_id = m.movie_id
                                     WHERE h.hall_id = :hall_id
                                     GROUP BY c.cinema_id, c.name, c.location, h.hall_number, h.capacity, h.screen_type, m.title, s.show_date
                                     ORDER BY s.show_date";
                    
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":hall_id", OracleDbType.Int32).Value = hallId;

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvTheatreMapping.DataSource = dt;
                    gvTheatreMapping.DataBind();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }
    }
}