using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.SQL_Connection
{
    public class Custom_Exception:Exception
    {
        //exception for finding driver
        public Custom_Exception(int id)
            : base($"User whith id : {id} was not found ")
        {

        }

        //exception for : the operation wasn't performed
        public Custom_Exception() : base("The operation was not successful")
        {
        }
    }
}
