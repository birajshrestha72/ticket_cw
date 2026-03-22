using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    public partial class PriceCategoryDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPriceCategories();
            }
        }

        private void LoadPriceCategories()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT price_category_id, category_name FROM price_category ORDER BY category_name", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvCategories.DataSource = dt;
                    gvCategories.DataBind();
                }
            }
            catch (Exception ex)
            {
                DisplayMessage("Error loading price categories: " + ex.Message, true);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                {
                    DisplayMessage("Category Name is required.", true);
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO price_category (price_category_id, category_name) " +
                        "VALUES ((SELECT NVL(MAX(price_category_id), 0) + 1 FROM price_category), :category_name)", con);
                    
                    cmd.Parameters.Add(":category_name", OracleDbType.Varchar2).Value = txtCategoryName.Text;
                    
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Price Category added successfully.", false);
                ClearInputs();
                LoadPriceCategories();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error adding price category: " + ex.Message, true);
            }
        }

        protected void gvCategories_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            try
            {
                int categoryId = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);
                string categoryName = ((System.Web.UI.WebControls.TextBox)gvCategories.Rows[e.RowIndex].Cells[2].Controls[0]).Text;

                if (string.IsNullOrWhiteSpace(categoryName))
                {
                    DisplayMessage("Category Name is required.", true);
                    e.Cancel = true;
                    return;
                }

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE price_category SET category_name = :category_name WHERE price_category_id = :id", con);
                    
                    cmd.Parameters.Add(":category_name", OracleDbType.Varchar2).Value = categoryName;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = categoryId;
                    
                    cmd.ExecuteNonQuery();
                }

                gvCategories.EditIndex = -1;
                DisplayMessage("Price Category updated successfully.", false);
                LoadPriceCategories();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error updating price category: " + ex.Message, true);
                e.Cancel = true;
            }
        }

        protected void gvCategories_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            try
            {
                int categoryId = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);

                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM price_category WHERE price_category_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = categoryId;
                    cmd.ExecuteNonQuery();
                }

                DisplayMessage("Price Category deleted successfully.", false);
                LoadPriceCategories();
            }
            catch (Exception ex)
            {
                DisplayMessage("Error deleting price category: " + ex.Message, true);
            }
        }

        protected void gvCategories_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;
            LoadPriceCategories();
        }

        protected void gvCategories_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;
            LoadPriceCategories();
        }

        private void DisplayMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message-error" : "message-success";
            lblMessage.Visible = true;
        }

        private void ClearInputs()
        {
            txtCategoryName.Text = "";
        }
    }
}