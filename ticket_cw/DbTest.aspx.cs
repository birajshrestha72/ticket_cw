using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;

namespace ticket_cw
{
    public partial class DbTest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con =
                    new OracleConnection(
                        ConfigurationManager.ConnectionStrings["OracleDb"].ConnectionString))
                {
                    con.Open();
                    lblResult.Text = "Oracle Connected Successfully!";
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = "Error: " + ex.Message;
            }
        }
    }
}