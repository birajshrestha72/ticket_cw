using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class UserDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) 
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT user_id, full_name, email, phone, status FROM users ORDER BY full_name", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading users: " + ex.Message, true);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || 
                    string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    DisplayMessage("Name, Email, and Phone are required.", true);
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO users (user_id, full_name, email, phone, status, created_at) " +
                        "VALUES ((SELECT NVL(MAX(user_id), 0) + 1 FROM users), :name, :email, :phone, :status, SYSDATE)", con);
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtName.Text;
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtEmail.Text;
                    cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = txtPhone.Text;
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlStatus.SelectedValue;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("User added successfully.", false);
                ClearInputs();
                LoadUsers();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error adding user: " + ex.Message, true);
            }
        }

        protected void gvUsers_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            try
            {
                gvUsers.EditIndex = e.NewEditIndex;
                LoadUsers();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error entering edit mode: " + ex.Message, true);
            }
        }

        protected void gvUsers_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);
                
                string fullName = ((System.Web.UI.WebControls.TextBox)gvUsers.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
                string email = ((System.Web.UI.WebControls.TextBox)gvUsers.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
                string phone = ((System.Web.UI.WebControls.TextBox)gvUsers.Rows[e.RowIndex].Cells[4].Controls[0]).Text;

                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
                {
                    DisplayMessage("Full Name and Email are required.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE users SET full_name = :name, email = :email, phone = :phone WHERE user_id = :id", con);
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = fullName;
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = email;
                    cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = phone;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = userId;
                    cmd.ExecuteNonQuery();
                }

                gvUsers.EditIndex = -1;
                DisplayMessage("User updated successfully.", false);
                LoadUsers();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating user: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        protected void gvUsers_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            try
            {
                gvUsers.EditIndex = -1;
                LoadUsers();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error canceling edit: " + ex.Message, true);
            }
        }

        protected void gvUsers_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    
                    // First try to check/delete tickets associated with user to prevent FK constraint error
                    OracleCommand cmdTickets = new OracleCommand("DELETE FROM ticket WHERE user_id = :id", con);
                    cmdTickets.Parameters.Add(":id", OracleDbType.Int32).Value = userId;
                    cmdTickets.ExecuteNonQuery();

                    OracleCommand cmd = new OracleCommand("DELETE FROM users WHERE user_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = userId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("User deleted successfully.", false);
                LoadUsers();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting user: " + ex.Message, true);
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
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            ddlStatus.SelectedIndex = 0;
        }
    }
}