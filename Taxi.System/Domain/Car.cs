using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Taxi.System.Domain
{
    internal class Car
    {
        private string Model;
        public string _Model
        {
            set
            {
                if (ModelChecker(value) == true)
                    Model = value;
            }
        }
        public bool ModelChecker(string model)
        {
            bool correctmodel = false;
            switch (model)
            {
                case "pride":
                    correctmodel = true;
                    break;
                case "peugeot":
                    correctmodel = true;
                    break;
                case "tiba":
                    correctmodel = true;
                    break;
                case "siana":
                    correctmodel = true;
                    break;
            }

            if (string.IsNullOrEmpty(model))
                throw new ArgumentException(nameof(model), "model can not be null");
            if (correctmodel == false)
                throw new ArgumentException(nameof(correctmodel), "the model was not axcepted");

            return correctmodel;
        }

        private string LicensePlateNumber;
        public string _licenseplatenumber
        {
            get { return LicensePlateNumber; }
            set { if (LicensePlateNumber_Checker(value)) LicensePlateNumber = value; }
        }

        public bool LicensePlateNumber_Checker(string licenseplatenumber)
        {
            bool iscorrect = false;
            int FirstPart_Number = Convert.ToInt32(licenseplatenumber.Substring(0, 2));
            char SecondPart_char = Convert.ToChar(licenseplatenumber.Substring(2,1));
            int thirdPart = Convert.ToInt32(licenseplatenumber.Substring(3, 3));
            int FourthPart_Number = Convert.ToInt32(licenseplatenumber.Substring(6, 2));

            if(FirstPart_Number>=10 && FirstPart_Number <= 99)
                if(SecondPart_char >= '\u0622' && SecondPart_char <= '\u06CC')
                    if(thirdPart>=1 && thirdPart<=999 )
                        if(FourthPart_Number>=1 && FourthPart_Number<=98)
                            iscorrect = true;

            if (iscorrect == false)
              throw new ArgumentException(nameof(licenseplatenumber), "the licenseplatenumber has problem");

            return iscorrect;
        }

        //private int TaxiNumber;
        //public int _TaxiNumber
        //{
        //    get { return TaxiNumber; }
        //    set { if (value >= 0) TaxiNumber = value; }
        //}
        private string DriverName;
        public string _DriverName
        {
            get { return DriverName; }
            set { if (value != null) DriverName = value; }
        }
        private string CurrentStatus;
        public string _CurrentStatus
        {
            set
            {
                switch (value)
                {
                    case "free":
                        CurrentStatus = value; break;
                    case "busy":
                        CurrentStatus = value; break;
                    case "Under repair":
                        CurrentStatus = value; break;

                }
            }

        }

        public Car(string model, string licenseplatenumber, string driverName, string currentStatus)
        {
            _Model = model;
            LicensePlateNumber = licenseplatenumber;
            //_TaxiNumber = taxiNumber;
            _DriverName = driverName;
            _CurrentStatus = currentStatus;
        }
        public override string ToString()
        {
            return $"Model : {Model} , LicensePlateNumber : {LicensePlateNumber}  , DriverName : {DriverName} , CurrentStatus : {CurrentStatus} ";
        }

    

 
    }

    public class program 
    {
        static void Main(string[] args) 
        {

        }
    }

}



