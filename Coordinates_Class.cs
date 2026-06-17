using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareEngineering_v1
{
    public class Coordinates_Class
    {

        private double longitude;
        private double latitude;

        public Coordinates_Class(double longitude, double latitude)
        {
            this.longitude = longitude;
            this.latitude = latitude;
        }

        public double getLatitude()
        { return latitude; }

        public double getLongitude()
        { return longitude; }


    }
}
