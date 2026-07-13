using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taxi.System.Domain
{
    internal class Driver
    {


        private string DriverFirstName;
        public string _driverfirstname
        {
            get { return DriverFirstName; }
            set { if (!string.IsNullOrWhiteSpace(value)) DriverFirstName = value; }
        }
        private string DriverLastName;
        public string _driverlastname
        {
            get { return DriverLastName; }
            set { if (!string.IsNullOrWhiteSpace(value)) DriverLastName = value; }
        }

        private int DriverAge;
        public int _driverage
        {
            get { return DriverAge; }
            set
            {
                if (value >= 18)
                    DriverAge = value;
            }
        }

        private decimal CertificateNumber;
        public decimal _certificatenumber
        {
            set { if (value > 1000000000) CertificateNumber = value; }
        }
        private int DrivingHistory;
        public int _drivinghistory
        {
            set { if (value <= DriverAge - 18) DrivingHistory = value; }
        }
        //private string LicensePlateNumber;
        //public string _licenseplatenumber
        //{
        //    set { if (value != null) LicensePlateNumber = value; }
        //}

        public Driver(string driverfirstname,string driverlastname, int driverage, decimal certificatenumber, int drivinghistory)
        {
            _driverfirstname = driverfirstname;
            _driverage = driverage;
            _certificatenumber = certificatenumber;
            _drivinghistory = drivinghistory;
            //_licenseplatenumber = licenseplatenumber;
        }

        public override string ToString()
        {
            return $"Name : {DriverFirstName} + + {DriverLastName}, Age : {DriverAge} , CertificateNumber : {CertificateNumber} , DrivingHistory : {DrivingHistory} , LicensePlateNumber : {LicensePlateNumber}  ";
        }
    }


    public class program 
    {
        static void Main(string[] args) 
        {
            Console.WriteLine("kjhgf");
        }
    }

}
