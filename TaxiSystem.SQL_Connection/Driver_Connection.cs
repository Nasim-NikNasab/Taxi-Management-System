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
    public class Driver_Connection : Connection_Base ,Interface1<Driver> 
    {                   
        //A Method for inserting datas in database
        public void Register(Driver newdriver)
        {
            int Is_succesful;
            if (newdriver == null)
                throw new ArgumentNullException("Driver object can not be null.");
            using (SqlConnection conn = new SqlConnection(Connection_String)) 
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Driver_Register", conn);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@first_name",newdriver._firstname);
                cmd.Parameters.AddWithValue("@last_name", newdriver._lasttname);
                cmd.Parameters.AddWithValue("@phone_number",newdriver._phonenumber);
                cmd.Parameters.AddWithValue("@age", newdriver._driverage);
                cmd.Parameters.AddWithValue("@certificate_number",newdriver._certificatenumber);
                cmd.Parameters.AddWithValue("@experience",newdriver._drivingexperince);
                cmd.Parameters.AddWithValue("@nationalcode", newdriver._nationalcode);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else 
            {
                Console.WriteLine("Operation was successful.");
                Console.WriteLine(newdriver.ToString());
            }
        }
        //A Method for deletiong datas from database
        public void Delete(int driver_id) 
        {
            using (SqlConnection conn = new SqlConnection(Connection_String)) 
            {
                conn.Open();
                string command = @"DELETE FROM Driver 
                            WHERE driver_id = @driver_id";
                SqlCommand sqlCommand = new SqlCommand(command, conn);
                sqlCommand.Parameters.AddWithValue("@driver_id", driver_id);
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
        public void Edit(Driver driver) 
        {
            int Is_succesful;
            if (driver == null)
                throw new ArgumentNullException("Driver object can not be null ");
            using (SqlConnection conn = new SqlConnection(Connection_String)) 
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Update_Driver",conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@driver_id",driver._id);
                cmd.Parameters.AddWithValue("@first_name", driver._firstname);
                cmd.Parameters.AddWithValue("@last_name", driver._lasttname);
                cmd.Parameters.AddWithValue("@phone_number", driver._phonenumber);
                cmd.Parameters.AddWithValue("@age", driver._driverage);
                cmd.Parameters.AddWithValue("@certificate_number", driver._certificatenumber);
                cmd.Parameters.AddWithValue("@experience", driver._drivingexperince);
                cmd.Parameters.AddWithValue("@nationalcode", driver._nationalcode);
                Is_succesful = cmd.ExecuteNonQuery();
            }
            if (Is_succesful != 1)
            {
                throw new Custom_Exception();
            }
            else 
            {
                Console.WriteLine("operation was successful.");
                Console.WriteLine( driver.ToString());
            }
        }
        //َA Method for extracting the driver information by id 
        public Driver Select(int id) 
        {
            Driver driver =null;
            using (SqlConnection sqlConnection = new SqlConnection(Connection_String)) 
            {
                sqlConnection.Open();
                string Query = @"SELECT * FROM Driver
                                  WHERE driver_id = @driver_id";
                
                SqlCommand cmd = new SqlCommand(Query,sqlConnection);
                cmd.Parameters.AddWithValue("@driver_id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    driver = new Driver
                    (
                           Convert.ToString(reader["first_name"]),
                           Convert.ToString(reader["last_name"]),
                           Convert.ToInt32(reader["age"]),
                           Convert.ToString(reader["certificate_number"]),
                           Convert.ToInt32(reader["experience"]),
                           Convert.ToString(reader["nationalcode"]),
                           Convert.ToString(reader["phone_number"])
                    );
                }
                else 
                {
                    throw new Custom_Exception(id);
                }
            }
            return driver;
        }

       
    }
}
