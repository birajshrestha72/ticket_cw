using System;
using System.Web;

namespace ticket_cw
{
    public class Global : HttpApplication
    {
        private static System.Threading.Timer cancellationTimer;

        protected void Application_Start(object sender, EventArgs e)
        {
            // Set up a timer to check for expired bookings every 15 minutes (900000 ms)
            // It will wait 1 minute (60000 ms) before running for the first time
            cancellationTimer = new System.Threading.Timer(
                AutoCancelCallback,
                null,
                60000, 
                900000 
            );
        }

        private void AutoCancelCallback(object state)
        {
            ticket_cw.Helpers.BusinessLogic.AutoCancelExpiredBookings();
        }

        protected void Application_End(object sender, EventArgs e)
        {
            if (cancellationTimer != null)
            {
                cancellationTimer.Dispose();
                cancellationTimer = null;
            }
        }
    }
}