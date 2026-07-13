using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.SQL_Connection
{
    public abstract class Connection_Base
    {
        //A string for connecting to database 
        protected readonly string Connection_String =
            @"Data Source = (localdb)\MSSQLLocalDB;
            Initial catalog = Taxi_System;
            Integrated Security = True;";
    }
}
