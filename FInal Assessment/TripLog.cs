using SQLite;
using System;

namespace FInal_Assessment
{
    public class TripLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string TripId { get; set; }      // This will stores Input
        public string GeoLocation { get; set; } // This will stores "Lat, Long"
        public DateTime Timestamp { get; set; } // This will stores when data was saved
    }
}
