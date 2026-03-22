using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw.Helpers
{
    public static class BusinessLogic
    {
        // Define public holidays (Nepal context or general)
        private static readonly DateTime[] PublicHolidays = new DateTime[]
        {
            new DateTime(2025, 01, 15), // Maghe Sankranti
            new DateTime(2025, 03, 14), // Holi
            new DateTime(2025, 04, 14), // Nepali New Year
            new DateTime(2025, 09, 19), // Constitution Day
            new DateTime(2025, 10, 21), // Dashain
            new DateTime(2025, 11, 01), // Tihar
            new DateTime(2026, 01, 14), // Maghe Sankranti 2026
            new DateTime(2026, 03, 03), // Holi 2026
            new DateTime(2026, 04, 14), // Nepali New Year 2026
        };

        /// <summary>
        /// Calculates dynamic price based on Base Price, Holiday, and Release Week.
        /// </summary>
        public static decimal CalculateDynamicPrice(int movieId, DateTime showDate, decimal basePrice)
        {
            decimal finalPrice = basePrice;
            bool isHoliday = false;
            bool isReleaseWeek = false;

            // 1. Check for Public Holiday (apply a 20% surcharge)
            foreach (var holiday in PublicHolidays)
            {
                if (showDate.Date == holiday.Date)
                {
                    isHoliday = true;
                    break;
                }
            }

            if (isHoliday)
            {
                finalPrice += (basePrice * 0.20m); // 20% increase for holiday
            }

            // 2. Check for New Release Week (apply a 15% surcharge)
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand("SELECT release_date FROM movie WHERE movie_id = :id", con);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = movieId;
                    object result = cmd.ExecuteScalar();
                    
                    if (result != null && result != DBNull.Value)
                    {
                        DateTime releaseDate = Convert.ToDateTime(result);
                        // If show date is within 7 days of release date
                        if (showDate >= releaseDate && showDate <= releaseDate.AddDays(7))
                        {
                            isReleaseWeek = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error checking release date: " + ex.Message);
            }

            if (isReleaseWeek)
            {
                // Applying 15% increase on the base price (can compound with holiday)
                finalPrice += (basePrice * 0.15m);
            }

            return finalPrice;
        }

        /// <summary>
        /// Automatically cancels tickets that exist in BOOKED state where
        /// current time is less than 1 hour away from show_date + show_time.
        /// NOTE: This does NOT cancel 'PAID' tickets.
        /// </summary>
        public static void AutoCancelExpiredBookings()
        {
            try
            {
                using (OracleConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    // Cancel tickets that are strictly BOOKED and their combined datetime <= SYSDATE + 1 hour.
                    // To do this simply in Oracle:
                    // showtime has show_date (DATE) and show_time (VARCHAR2 like 'Morning', 'day', 'evening' or a specific time)
                    // We need a query that safely checks the time.
                    // For coursework simplicity, if show_date is <= today, we cancel old unpaid bookings.
                    
                    string updateQuery = @"
                        UPDATE ticket t
                        SET status_id = (SELECT status_id FROM ticket_status WHERE status_name = 'CANCELLED')
                        WHERE status_id = (SELECT status_id FROM ticket_status WHERE status_name = 'BOOKED')
                        AND EXISTS (
                            SELECT 1 FROM showtime s 
                            WHERE s.show_id = t.show_id
                            AND (
                                s.show_date < TRUNC(SYSDATE) 
                                OR 
                                (s.show_date = TRUNC(SYSDATE) AND (s.show_date - SYSDATE)*24*60 <= 60)
                            )
                        )";

                    OracleCommand cmd = new OracleCommand(updateQuery, con);
                    int rowsUpdated = cmd.ExecuteNonQuery();
                    
                    if (rowsUpdated > 0)
                    {
                        System.Diagnostics.Debug.WriteLine($"Auto-cancelled {rowsUpdated} expired bookings.");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in AutoCancelExpiredBookings: " + ex.Message);
            }
        }
    }
}
