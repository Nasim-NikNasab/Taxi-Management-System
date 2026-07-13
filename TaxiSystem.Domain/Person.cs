using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.Domain
{
    public abstract class Person
    {
        ///ID////////////
        private int ID;
        public int _id
        {
           get { return ID; }
           set
           {
                if (!(value > 0))
                    throw new ArgumentException(nameof(ID), "id has a problem");

                ID = value;
           }
        }

        ////NAME/////////
        private string FirstName;
        public string _firstname
        {
            get { return FirstName; }
            set { if (!string.IsNullOrWhiteSpace(value)) FirstName = value; }
        }

        private string LastName;
        public string _lasttname
        {
            get { return LastName; }
            set { if (!string.IsNullOrWhiteSpace(value)) LastName = value; }
        }
        //Phone Number///
        private string PhoneNumber;
        public string _phonenumber
        {
            get { return PhoneNumber; }
            set
            {
                if (!PhoneNumber_Checker(value))
                    throw new ArgumentException(nameof(PhoneNumber), "phone number has a problem");
                PhoneNumber = value;
            }
        }

        public bool PhoneNumber_Checker(string phonenumber)
        {
            bool IsPhoneNumber = false;
            if (phonenumber.Length == 11)
            {
                if (phonenumber.All(char.IsDigit))
                {
                    if (phonenumber.Substring(0, 2) == "09")
                    {
                        IsPhoneNumber = true;
                    }
                }
            }
            return IsPhoneNumber;
        }
        //
        //Register Date
        public DateTime RegisterDate {  get; set; }

        //Cunstructor
        public Person(string firstname, string lasttname, string phonenumber )
        {
            _firstname = firstname;
            _lasttname = lasttname;
            _phonenumber = phonenumber;

        }


    }
}
