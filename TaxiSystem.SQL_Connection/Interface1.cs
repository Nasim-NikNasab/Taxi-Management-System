using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.SQL_Connection
{
    internal interface Interface1<T> where T : class
    {
        void Edit(T emtity);
        void Register(T entity);
        void Delete(int id);

        T Select(int id);

    }
}
