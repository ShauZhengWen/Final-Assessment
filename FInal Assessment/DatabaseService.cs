using SQLite;
using System;
using System.IO;
using System.Threading.Tasks;

namespace FInal_Assessment
{
    public static class DatabaseService
    {
        static SQLiteAsyncConnection _db;

        static async Task Init()
        {
            if (_db != null)
                return;

            // 1. Get the path to the local app data folder
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "VehicleTrips.db");

            // 2. Create the connection
            _db = new SQLiteAsyncConnection(databasePath);

            // 3. Create the table based on our TripLog model
            await _db.CreateTableAsync<TripLog>();
        }

        public static async Task AddTripAsync(string tripId, string lat, string lng)
        {
            await Init();

            var trip = new TripLog
            {
                TripId = tripId,
                GeoLocation = $"{lat},{lng}",
                Timestamp = DateTime.Now
            };

            // 4. Insert the data
            await _db.InsertAsync(trip);
        }
    }
}