using SQLite;
using System;

namespace FInal_Assessment
{
    public class TripLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string TripId { get; set; }      // Stores Input
        public string GeoLocation { get; set; } // Stores "Lat, Long"
        public DateTime Timestamp { get; set; } // Stores when it was saved
    }
}
