using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiSystem.Domain;

namespace TaxiSystem.SQL_Connection
{
    public class Trip_Connection : Connection_Base , Interface1<Trip>
    {
        //A Method for inserting datas in database

        public void Register(Trip trip) 
        {
            int Is_succesful;
            if (trip == null)
                throw new ArgumentNullException("Trip object can not be null.");
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Trip_Register", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@driver_id", trip._driver_id);
                cmd.Parameters.AddWithValue("@car_id", trip._car_id);
                cmd.Parameters.AddWithValue("@passenger_id", trip._passenger_id);
                cmd.Parameters.AddWithValue("@origin",trip._origin_string);
                cmd.Parameters.AddWithValue("@destination", trip._destination_string);
                cmd.Parameters.AddWithValue("@cost", trip._cost);
                cmd.Parameters.AddWithValue("@trip_status", trip._status);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else
            {
                Console.WriteLine("Operation was successful.");
                Console.WriteLine(trip.ToString());
            }
        }
        //A Method for deletiong datas from database
        public void Delete(int id) 
        {
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                string command = @"DELETE FROM Trip 
                            WHERE trip_id = @trip_id";
                SqlCommand sqlCommand = new SqlCommand(command, conn);
                sqlCommand.Parameters.AddWithValue("@trip_id", id);
                if (sqlCommand.ExecuteNonQuery() != 1)
                {
                    throw new Custom_Exception();
                }
                else
                {
                    Console.WriteLine("Operation was successful.");
                }
            }
        }
        //Method for editing Driver information
        public void Edit(Trip trip) 
        {
            int Is_succesful;
            if (trip == null)
                throw new ArgumentNullException("Trip object can not be null ");
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Updater_Trip", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@trip_id", trip._id);
                cmd.Parameters.AddWithValue("@driver_id",trip._driver_id);
                cmd.Parameters.AddWithValue("@car_id",trip._car_id);
                cmd.Parameters.AddWithValue("@passenger_id",trip._passenger_id);
                cmd.Parameters.AddWithValue("@origin",trip._origin_string);
                cmd.Parameters.AddWithValue("@destination", trip._destination_string);
                cmd.Parameters.AddWithValue("@distance",trip._distance);
                cmd.Parameters.AddWithValue("@cost", trip._cost);
                cmd.Parameters.AddWithValue("@trip_status",trip._status);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else
            {
                Console.WriteLine("operation was successful.");
                Console.WriteLine(trip.ToString());
            }
        }
        //َA Method for extracting the driver information by id 

        public Trip Select(int id) 
        {
            Trip trip = null;
            using (SqlConnection sqlConnection = new SqlConnection(Connection_String))
            {
                sqlConnection.Open();
                string Query = @"SELECT * FROM Trip
                                  WHERE trip_id = @trip_id";

                SqlCommand cmd = new SqlCommand(Query, sqlConnection);
                cmd.Parameters.AddWithValue("@trip_id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    trip = new Trip
                    (      
                           Convert.ToInt32(reader["driver_id"]),
                           Convert.ToInt32(reader["passenger_id"]),
                           Convert.ToInt32(reader["car_id"]),
                           Convert.ToString(reader["origin_string"]),
                           Convert.ToString(reader["destination_string"])

                    );
                }
                else
                {
                    throw new Custom_Exception(id);
                }
            }
            return trip;
        }
    }
}
