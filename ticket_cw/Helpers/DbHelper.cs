using System;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace ticket_cw
{
    /// <summary>
    /// Centralized database helper for Oracle connection management.
    /// All database operations use this class for consistency and connection pooling.
    /// </summary>
    public static class DbHelper
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["OracleDbContext"].ConnectionString;

        /// <summary>
        /// Gets a new OracleConnection from the connection pool.
        /// </summary>
        public static OracleConnection GetConnection()
        {
            try
            {
                OracleConnection connection = new OracleConnection(
                    ConfigurationManager.ConnectionStrings["OracleDbContext"].ConnectionString);
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create database connection: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Clears all connection pools.
        /// </summary>
        public static void ClearAllPools()
        {
            try
            {
                OracleConnection.ClearAllPools();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error clearing pools: " + ex.Message);
            }
        }
    }
}