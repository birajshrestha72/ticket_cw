using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class CinemaDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCinemas();
            }
        }

        private void LoadCinemas()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT cinema_id, name, location, contact_phone, status FROM cinema ORDER BY name", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvCinemas.DataSource = dt;
                    gvCinemas.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading cinemas: " + ex.Message, true);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtLocation.Text))
                {
                    DisplayMessage("Name and Location are required.", true);
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO cinema (cinema_id, name, location, contact_phone, status) " +
                        "VALUES ((SELECT NVL(MAX(cinema_id), 0) + 1 FROM cinema), :name, :location, :contact_phone, :status)", con);
                    
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtName.Text;
                    cmd.Parameters.Add(":location", OracleDbType.Varchar2).Value = txtLocation.Text;
                    cmd.Parameters.Add(":contact_phone", OracleDbType.Varchar2).Value = txtPhone.Text ?? "";
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlStatus.SelectedValue;
                    
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Cinema added successfully.", false);
                ClearInputs();
                LoadCinemas();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error adding cinema: " + ex.Message, true);
            }
        }

        protected void gvCinemas_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int cinemaId = Convert.ToInt32(gvCinemas.DataKeys[e.RowIndex].Value);
                
                // +1 for Edit button
                string name = ((System.Web.UI.WebControls.TextBox)gvCinemas.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
                string location = ((System.Web.UI.WebControls.TextBox)gvCinemas.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
                string contactPhone = ((System.Web.UI.WebControls.TextBox)gvCinemas.Rows[e.RowIndex].Cells[4].Controls[0]).Text;

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(location))
                {
                    DisplayMessage("Name and Location are required.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE cinema SET name = :name, location = :location, contact_phone = :contact_phone WHERE cinema_id = :id", con);
                    
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = name;
                    cmd.Parameters.Add(":location", OracleDbType.Varchar2).Value = location;
                    cmd.Parameters.Add(":contact_phone", OracleDbType.Varchar2).Value = contactPhone ?? "";
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = cinemaId;
                    
                    cmd.ExecuteNonQuery();
                }

                gvCinemas.EditIndex = -1;
                DisplayMessage("Cinema updated successfully.", false);
                LoadCinemas();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating cinema: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        protected void gvCinemas_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int cinemaId = Convert.ToInt32(gvCinemas.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    OracleCommand chkHalls = new OracleCommand("SELECT COUNT(*) FROM hall WHERE cinema_id = :id", con);
                    chkHalls.Parameters.Add(":id", OracleDbType.Int32).Value = cinemaId;
                    int hasHalls = Convert.ToInt32(chkHalls.ExecuteScalar());

                    if(hasHalls > 0)
                    {
                        DisplayMessage("Cannot delete cinema with existing halls.", true);
                        return;
                    }

                    OracleCommand cmd = new OracleCommand("DELETE FROM cinema WHERE cinema_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = cinemaId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Cinema deleted successfully.", false);
                LoadCinemas();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting cinema: " + ex.Message, true);
            }
        }

        protected void gvCinemas_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvCinemas.EditIndex = e.NewEditIndex;
            LoadCinemas();
        }

        protected void gvCinemas_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvCinemas.EditIndex = -1;
            LoadCinemas();
        }

        private void DisplayMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message-error" : "message-success";
            lblMessage.Visible = true;
        }

        private void ClearInputs()
        {
            txtName.Text = "";
            txtLocation.Text = "";
            txtPhone.Text = "";
            ddlStatus.SelectedIndex = 0;
        }
    }
}