using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace TaxiSystem.Domain
{
    public class Trip
    {
        //Trip ID
        private int ID;
        public int _id
        {
            get { return ID; }
            private set
            {
                if (!(value > 0))
                    throw new ArgumentException(nameof(ID), "id has a problem");

                ID = value;
            }
        }
        //
        //Driver ID
        private int Driver_ID;
        public int _driver_id
        {
            get { return Driver_ID; }
            private set
            {
                if (!(value > 0))
                    throw new ArgumentException(nameof(Driver_ID), "id has a problem");

                Driver_ID = value;
            }
        }
        //Passenger ID
        private int Passenger_ID;
        public int _passenger_id
        {
            get { return Passenger_ID; }
            private set
            {
                if (!(value > 0))
                    throw new ArgumentException(nameof(Passenger_ID), "id has a problem");

                Passenger_ID = value;
            }
        }
        //Car ID
        private int Car_ID;
        public int _car_id
        {
            get { return Car_ID; }
            private set
            {
                if (!(value > 0))
                    throw new ArgumentException(nameof(Car_ID), "id has a problem");

                Car_ID = value;
            }
        }
        //Origin
        private string  Origin_string;
        public string _origin_string 
        {
            get { return Origin_string; }

            set 
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException(nameof(Origin_string), "the Origin is empty");
                Origin_string = value;
            }
        }

        private Location Origin_Location;
        public Location _origin_location 
        {
            get { return Origin_Location; }
            set { Origin_Location = value; }
            
        }
        //Destination
        private string Destination_string;
        public string _destination_string
        {
            get { return Destination_string; }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException(nameof(Destination_string), "the Destination is empty");
                Destination_string = value;
            }
        }

        private Location Destination_Location;
        public Location _destination_location
        {
            get { return Destination_Location; }
            set { Destination_Location = value; }

        }
        //Distance in kilometers
        private decimal Distance;
        public decimal _distance 
        {
            get { return Distance; }
            set 
            {
                if (value > 100 || value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Distance), "distance is out of range");
                Distance = value;
                CalculateCost();

            }
        }
        //Cost in toman
        //each kilometers cost is 10000 tomans
        private decimal Cost;
        public decimal _cost 
        {
            get { return Cost; }
            set 
            {   
                if(value < 10000 || value > 10000000  )
                    throw new ArgumentOutOfRangeException(nameof(Cost), "Cost is out of range");
                Cost = value;
            }
        }

        private const decimal CostPerKm = 10000;
        //Cost Calculating
        public decimal CalculateCost() 
        {
            return _cost = Distance * CostPerKm;;
        }
        //StartTime
        public DateTime _startTime { get; private set;  }
        //Status
        private string Status;
        string[] Statuses = { "WaitingForDriver", "InProgress", "Completed", "Cancelled" };
        public string _status
        {

            get { return Status; }
            set 
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException(nameof(Status));
               
                if(!Statuses.Contains(value))
                    throw new ArgumentException(nameof(Status),"state is not acceptable ");
                Status = value;
            }
        }
        //EndTime
        public DateTime _endTime { get; private set; }

        public Trip(int driver_id, int passenger_id, int car_id, string origin_string,string destination_string) 
        {
            _driver_id = driver_id;
            _passenger_id = passenger_id;
            _car_id = car_id;
            _origin_string = origin_string;
            _destination_string = destination_string;

        }
        //A Method for deletiong datas from database

        public override string ToString()
        {
            return $@"driver id : {_driver_id} , passenger id : {_passenger_id} , car id : {_car_id} 
                    , origon : {_origin_string} , destination : {_destination_string} , distance : {_distance} 
                    , Trip id : {_id}  , cost : {_cost} , start time : {_startTime} , end time : {_endTime}";
        }
    }
}
