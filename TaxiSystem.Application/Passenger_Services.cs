using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using TaxiSystem.Domain;
using TaxiSystem.SQL_Connection;
namespace TaxiSystem.Application
{
    internal class Passenger_Services
    {
        Passenger_Connection Passenger_Connection = new Passenger_Connection();
        public void Passenger_Register(string firstname, string lasttname, string phonenumber) 
        {
          Passenger passenger = new Passenger(firstname, lasttname , phonenumber);
          Passenger_Connection.Register(passenger);

        }

        public void Passenger_Deleter(int id) 
        {
            Passenger_Connection.Delete(id);
        }

        public void Passenger_Editer(int id) 
        {
            Passenger passenger = Passenger_Connection.Select(id);
            Passenger_Connection.Edit(passenger);
        }
    }
}
