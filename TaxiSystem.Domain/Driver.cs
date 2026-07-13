using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.Domain
{
    public class Driver : Person
    {

        //AGE///////////
        private int DriverAge;
        public int _driverage
        {
            get { return DriverAge; }
            set
            {
                if (!DriveAge_Checker(value))
                    throw new ArgumentException(nameof(DriverAge), "the age has a problem");

               DriverAge = value;

            }
        }
        public bool DriveAge_Checker(int age) 
        {
            return (age >= 18);

        }
        //CERTIFICATE
        private string CertificateNumber;
        public string _certificatenumber
        {
            get { return CertificateNumber; }
            set
            {
                if (!Certificate_Checker(value))
                    throw new ArgumentException(nameof(CertificateNumber), "certificate number has a problem");


                CertificateNumber = value;
            }
        }

        public bool Certificate_Checker(string certificate) 
        {
            return (certificate.Length == 10 && certificate.All(char.IsDigit) );
        }

        //Driving Experince
        private int DrivingExperince;
        public int _drivingexperince
        {
            get { return DrivingExperince; }
            set
            {
                if (!(value <= DriverAge - 18))
                    throw new ArgumentException(nameof(DrivingExperince), "driving experince has a problem");
                    
                DrivingExperince = value;
            }
        }

        //National Code
        private string NationalCode;
        public string _nationalcode 
        {
            get { return NationalCode; }
            set
            {
               if(!NationalCode_Checker(value))
                    throw new ArgumentException(nameof(NationalCode), "national code has a problem");

              NationalCode =value ;
            }
        }
        public bool NationalCode_Checker(string nationalcode) 
        {
            bool IsNationalCode = false;
            char [] nationalcode_chars = nationalcode.ToCharArray();

            if (nationalcode.Length == 10)
            {
                if (nationalcode.All(char.IsDigit))
                {
                     
                     int CountSame = 0;
                     for (int i = 1; i < nationalcode_chars.Length; i++) 
                     {
                        if (nationalcode_chars[0] == nationalcode_chars[i])
                            CountSame++;
                     }

                    if (CountSame != 9)
                    {
                      int sum = 0;
                        for (int i = 0; i < (nationalcode_chars.Length) - 1; i++)
                        {
                            sum += (nationalcode_chars[i] - '0') * (10 - i);
                        }   
                        int r = sum % 11;
                        int lastnumber = nationalcode_chars[9] - '0';
                        if (r < 2 && r == lastnumber)
                        IsNationalCode = true;
                        else
                        {
                            if (r >= 2 && 11 - r == lastnumber)
                            IsNationalCode = true;
                        }  
                    }
                }
            }
                return IsNationalCode;               
        }


        //End Of Cooperation Date
        public  DateTime? EndOfCooperationDate { get; set; }

        //Constructor
        public Driver(string driverfirstname,string driverlasttname , int driverage, string certificatenumber, int drivingexperince ,string nationalcode , string phonenumber) : base(driverfirstname,driverlasttname,phonenumber)
        {
            _driverage = driverage;
            _certificatenumber = certificatenumber;
             _drivingexperince = drivingexperince;
            _nationalcode = nationalcode;
        }

        public override string ToString()
        {
            return $@"Name : {_firstname + " "+ _lasttname} , Age : {DriverAge} , Certificate Number : {CertificateNumber} 
                    , DrivingExperince : {DrivingExperince} , National code : {NationalCode}, Phone number : {_phonenumber} ";
        }
    }

}
