using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiSystem.Domain;
namespace TaxiSystem.SQL_Connection
{
    public class Car_Connection:Connection_Base,Interface1<Car>
    {
        //A Method for inserting datas in data base
        public void Register(Car car)
        {
            int Is_succesful;
            if (car == null)
                throw new ArgumentNullException("Car object can not be null.");
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Car_Register", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@model", car._model);
                cmd.Parameters.AddWithValue("@licenseplate_number", car._licenseplatenumber);
                cmd.Parameters.AddWithValue("@driver_id", car._driver_id);
                cmd.Parameters.AddWithValue("@current_status", car._CurrentStatus);
                cmd.Parameters.AddWithValue("@car_color", car._car_color);
                Is_succesful = cmd.ExecuteNonQuery();   
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else
            {
                Console.WriteLine("Operation was successful.");
                Console.WriteLine(car.ToString());
            }
        }
        //A Method for deletiong datas from data base
        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                string command = @"DELETE FROM Car 
                            WHERE car_id = @car_id";
                SqlCommand sqlCommand = new SqlCommand(command, conn);
                sqlCommand.Parameters.AddWithValue("@car_id",id);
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
        public void Edit(Car car)
        {
            int Is_succesful;
            if (car == null)
                throw new ArgumentNullException("Car object can not be null ");
            using (SqlConnection conn = new SqlConnection(Connection_String))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Update_Car", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Car_id", car._car_id);
                cmd.Parameters.AddWithValue("@model", car._model);
                cmd.Parameters.AddWithValue("@licenseplate_number",car._licenseplatenumber);
                cmd.Parameters.AddWithValue("@driver_id",car._driver_id);
                cmd.Parameters.AddWithValue("@car_color",car._car_color);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else
            {
                Console.WriteLine("operation was successful.");
                Console.WriteLine(car.ToString());
            }
        }
        //َA Method for extracting the driver information by id 
        public Car Select(int id)
        {
            Car car = null;
            using (SqlConnection sqlConnection = new SqlConnection(Connection_String))
            {
                sqlConnection.Open();
                string Query = @"SELECT * FROM Car
                                  WHERE car_id = @car_id";

                SqlCommand cmd = new SqlCommand(Query, sqlConnection);
                cmd.Parameters.AddWithValue("@car_id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    car = new Car
                    (
                           Convert.ToString(reader["model"]),
                           Convert.ToString(reader["licenseplate_number"]),
                           Convert.ToInt32(reader["driver_id"]),
                           Convert.ToString(reader["car_color"])
                    );
                    car._CurrentStatus = Convert.ToString(reader["current_status"]);
                }
                else
                {
                    throw new Custom_Exception(id);
                }
            }
            return car;
        }


    }
}
