using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.Domain
{
    public class Location
    {
        private decimal Latitude;
        public decimal _latitude
        {
            get {return Latitude ; }
            set 
            {
                if (value > 90 || value < -90)
                    throw new ArgumentOutOfRangeException(nameof(Latitude), "the Latitude is out of range");
                
                Latitude = value;
            } 
        }

        private decimal Longitude;
        public decimal _longitude
        {
            get { return Longitude; }
            set
            {
                if (value > 180 || value < -180)
                    throw new ArgumentOutOfRangeException(nameof(Longitude), "the Latitude is out of range");

                Longitude = value;
            }
        }

        public Location(decimal latitude , decimal longitude) 
        {
            _latitude = latitude;
            _longitude = longitude;
        }
    }
}
