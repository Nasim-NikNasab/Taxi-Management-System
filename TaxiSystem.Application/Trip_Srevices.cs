using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiSystem.Domain;
using TaxiSystem.SQL_Connection;
namespace TaxiSystem.Application
{
    public class Trip_Srevices
    {
        Trip trip = null;
        Trip_Connection trip_Connection = new Trip_Connection();
        public void Car_Register(int driver_id, int passenger_id, int car_id, string origin_string, string destination_string) 
        {
            trip = new Trip
                (
                    driver_id, passenger_id, car_id , origin_string , destination_string
                );
            trip_Connection.Register( trip );
        }
        public void Car_Deleter(int id) 
        {
            trip_Connection.Delete( id );
        }
        public void Car_Editor(int id)
        {
            trip = trip_Connection.Select( id );
            trip_Connection.Edit(trip);
        }
    }
}
