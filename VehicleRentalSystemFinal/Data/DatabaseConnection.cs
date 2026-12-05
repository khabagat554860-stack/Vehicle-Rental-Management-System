using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystemFinal.Data
{
    public class DatabaseConnection
    {
        private static string connectionString =
            @"Server=localhost;Database=VehicleRentalDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
