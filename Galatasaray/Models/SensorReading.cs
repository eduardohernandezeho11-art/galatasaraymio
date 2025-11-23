using SQLite;
using System;

namespace Galatasaray.Models
{
    public class SensorReading
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime Timestamp { get; set; }

        // Acelerómetro
        public double AccelX { get; set; }
        public double AccelY { get; set; }
        public double AccelZ { get; set; }

        // Brújula
        public double CompassHeading { get; set; }

        // Barómetro
        public double BaroHpa { get; set; }

        // Giroscopio
        public double GyroX { get; set; }
        public double GyroY { get; set; }
        public double GyroZ { get; set; }
    }
}
