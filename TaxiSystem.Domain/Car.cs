using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.Domain
{
    public class Car
    {
        //Car ID
        private int Car_ID;
        public int _car_id
        {
            get { return Car_ID; }
            set
            {
                if (!(value > 0))
                    throw new ArgumentException(nameof(Car_ID), "id has a problem");

                Car_ID = value;
            }
        }
        //
        //Model
        private string Model;
        public string _model
        {
            get { return Model; }
            set
            {
                if (!Model_Checker(value))
                    throw new ArgumentException(nameof(Model), "the modle is not acceptable");

                Model = value;
            }
        }
        public bool Model_Checker(string model) 
        {
            bool IsCorrect_Model = false;
            switch (model) 
            {
                case "pride":
                    IsCorrect_Model=true;
                    break;
                case "peugeot":
                    IsCorrect_Model = true;
                    break ;
                case "tiba":
                    IsCorrect_Model = true;
                    break;
                case "saina":
                    IsCorrect_Model = true;
                    break;
                case "peykan":
                    IsCorrect_Model = true;
                    break;
            }
            return IsCorrect_Model;
        }
        //
        //License Plate Number
        private string LicensePlateNumber;
        public string _licenseplatenumber
        {
            get { return LicensePlateNumber; }
            set 
            {
                if (!LicensePlateNumber_Checker(value))
                    throw new ArgumentException(nameof(LicensePlateNumber), "the licenseplatenumber has problem");

               LicensePlateNumber = value; 
            }
        }
        public bool LicensePlateNumber_Checker(string licenseplatenumber)
        {
            bool iscorrect = false;
            int FirstPart_Number = Convert.ToInt32(licenseplatenumber.Substring(0, 2));
            char SecondPart_char = Convert.ToChar(licenseplatenumber.Substring(2, 1));
            int thirdPart = Convert.ToInt32(licenseplatenumber.Substring(3, 3));
            int FourthPart_Number = Convert.ToInt32(licenseplatenumber.Substring(6, 2));

            if (FirstPart_Number >= 10 && FirstPart_Number <= 99)
                if (SecondPart_char >= '\u0622' && SecondPart_char <= '\u06CC')
                    if (thirdPart >= 1 && thirdPart <= 999)
                        if (FourthPart_Number >= 1 && FourthPart_Number <= 98)
                            iscorrect = true;

            return iscorrect;
        }
        //
        // Driver ID
        private int Driver_ID;
        public int _driver_id
        {
            get { return Driver_ID; }
            set
            {
                if (!(value > 0))
                    throw new ArgumentException(nameof(Driver_ID), "id has a problem");

                Driver_ID = value;
            }
        }
        //
        //Current Status
        private string CurrentStatus;
        public string _CurrentStatus
        {
            get { return CurrentStatus; }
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
        //
        //Car Color
        private string Car_Color;
        public string _car_color
        {
            get { return Car_Color; }
            set
            {
                switch (value)
                {
                    case "white":
                        Car_Color = value; break;
                    case "black":
                        Car_Color = value; break;
                    case "gray":
                        Car_Color = value; break;

                }
            }

        }
        //
        public Car(string model, string licenseplatenumber,int driver_id ,string color)
        {
            _model = model;
            _licenseplatenumber = licenseplatenumber;
            _driver_id = driver_id;
            _car_color = color;
        }
        public override string ToString()
        {
            return $"Model : {Model} , LicensePlateNumber : {LicensePlateNumber} , Car ID : {Car_ID}  , CurrentStatus : {CurrentStatus} , Color : {Car_Color} ";
        }

    }
}
