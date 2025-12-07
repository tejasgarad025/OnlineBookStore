using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineBookStoreBE.Customer;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using OnlineBookStoreLogManager;

namespace OnlineBookStoreDAL
{
    public class CustomerDAL
    {
        //fatch connection string from web.config file
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        //create an object of connection class
        SqlConnection conn = new SqlConnection(ConnectionString);

        public InsertCustomerResponseBE InsertCustomer (InsertCustomerRequestBE request)
        {
            InsertCustomerResponseBE response = new InsertCustomerResponseBE();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_INS_CUSTOMERDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@CUSTOMERNAME", request.CustomerName);
                cmd.Parameters.AddWithValue("@CUSTOMEREMAIL", request.CustomerEmail);
                cmd.Parameters.AddWithValue("@CUSTOMERPASSWORD", request.CustomerPassword);
                cmd.Parameters.AddWithValue("@CUSTOMERPHONE", request.CustomerPhone);
                cmd.Parameters.AddWithValue("@CUSTOMERADDRESS", request.CustomerAddress);

                int count = cmd.ExecuteNonQuery();            //Execution of the query

                response.StatusCode = (count > 0) ? 1 : 0;
                conn.Close();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }

            return response;
   
        }

        public List<GetAllCustomerResponseBE> GetAllCustomer()
        {
            List<GetAllCustomerResponseBE> response = new List<GetAllCustomerResponseBE>();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ALL_USERDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    GetAllCustomerResponseBE baseResponse = new GetAllCustomerResponseBE();
                    baseResponse.CustomerID = Convert.ToInt32(dr["CUSTOMERID"]);
                    baseResponse.CustomerName = dr["CUSTOMERNAME"].ToString();
                    baseResponse.CustomerEmail = dr["CUSTOMEREMAIL"].ToString();
                    baseResponse.CustomerPhoneNo = dr["CUSTOMERPHONE"].ToString();
                    baseResponse.CustomerAddress = dr["CUSTOMERADDRESS"].ToString();
                    baseResponse.CustomerIsActive = Convert.ToInt32(dr["CUSTOMERISACTIVE"]);
                    response.Add(baseResponse);
                }
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }
            return response;
        }
    }
}
