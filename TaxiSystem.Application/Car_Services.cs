using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiSystem.SQL_Connection;
using TaxiSystem.Domain;
namespace TaxiSystem.Application
{
    public class Car_Services
    {
        Car_Connection car_connection = new Car_Connection();
        public void Car_Register(string model, string licenseplatenumber, int driver_id, string color) 
        {
            Car car = new Car(model, licenseplatenumber, driver_id, color);
            car_connection.Register(car);
        }
        public void Car_Deleter(int id) 
        {
            car_connection.Delete(id);
        }

        public void Cae_Editor(int id) 
        {
            Car car =car_connection.Select(id);
            car_connection.Edit(car);
        }
    }
}
