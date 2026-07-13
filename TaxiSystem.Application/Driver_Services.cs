using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiSystem.Domain;
using TaxiSystem.SQL_Connection;

namespace TaxiSystem.Application
{
    internal class Driver_Services
    {
        public Driver_Connection driver_Connection = new Driver_Connection();
        public void Driver_Register( string driverfirstname, string driverlasttname, int driverage,
            string certificatenumber, int drivingexperince, string nationalcode, string phonenumber)
        {
            Driver new_driver = new Driver(driverfirstname,driverlasttname,driverage,certificatenumber
                ,drivingexperince,nationalcode,phonenumber);
            driver_Connection.Register(new_driver);

        }

        public void Driver_Deleter(int driver_id) 
        {
            driver_Connection.Delete(driver_id);
            
        }

        public void Driver_Editor( int id) 
        {
            Driver currnt_driver = driver_Connection.Select(id);
            driver_Connection.Edit(currnt_driver);
        }
    }
}
