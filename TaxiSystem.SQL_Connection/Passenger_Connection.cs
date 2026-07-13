using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using TaxiSystem.Domain;
using System.ComponentModel.Design;


namespace TaxiSystem.SQL_Connection
{
    public class Passenger_Connection: Connection_Base , Interface1<Passenger>
    {
        //A Method for inserting datas in database
        public void Register(Passenger newPassenger)
        {
            int Is_succesful;
            if (newPassenger == null)
                throw new ArgumentNullException("Passenger object can not be null.");
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Passenger_Register", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@first_name", newPassenger._firstname);
                cmd.Parameters.AddWithValue("@last_name", newPassenger._lasttname);
                cmd.Parameters.AddWithValue("@phone_number", newPassenger._phonenumber);
                cmd.Parameters.AddWithValue(@"@wallet_balance",newPassenger._walletbalance);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else 
            {
                Console.WriteLine("The operation was successful.");
                Console.WriteLine(newPassenger.ToString());
            }
        }
        //A Method for deletiong datas from database
        public void Delete(int passenger_id)
        {
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                string command = @"DELETE FROM Passenger 
                            WHERE passenger_id = @passenger_id";
                SqlCommand sqlCommand = new SqlCommand(command, conn);
                sqlCommand.Parameters.AddWithValue("@passenger_id", passenger_id);
                if (sqlCommand.ExecuteNonQuery() != 1)
                {
                    throw new Custom_Exception();
                }
                else 
                {
                    Console.WriteLine("The operation was successful.");
                }
            }
        }
        //Method for editing Driver information
        public void Edit(Passenger passenger)
        {
            int Is_succesful;
            if (passenger == null)
                throw new ArgumentNullException("Passenger object can not be null.");
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Updater_Passenger", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(@"passenger_id", passenger._id);
                cmd.Parameters.AddWithValue("@first_name", passenger._firstname);
                cmd.Parameters.AddWithValue("@last_name", passenger._lasttname);
                cmd.Parameters.AddWithValue("@phone_number", passenger._phonenumber);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else 
            {
                Console.WriteLine("The operation was successful.");
                Console.WriteLine(passenger.ToString());
            }
        }
        //َA Method for extracting the driver information by id 
        public Passenger Select(int id)
        {
            Passenger passenger = null;
            using (SqlConnection sqlConnection = new SqlConnection(Connection_String))
            {
                sqlConnection.Open();
                string Query = @"SELECT * FROM Passenger
                                  WHERE passenger_id = @passenger_id";

                SqlCommand cmd = new SqlCommand(Query, sqlConnection);
                cmd.Parameters.AddWithValue("@passenger_id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    passenger = new Passenger
                    (
                           Convert.ToString(reader["first_name"]),
                           Convert.ToString(reader["last_name"]),
                           Convert.ToString(reader["phone_number"])
                    );
                }
                else
                {
                    throw new Custom_Exception(id);
                }
            }
            return passenger;
        }
    }
}
