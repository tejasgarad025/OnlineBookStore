using OnlineBookStoreBE.Cart;
using OnlineBookStoreLogManager;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreDAL
{
    public class CartDAL
    {
        //fatch connection string from web.config file
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        //create an object of connection class
        SqlConnection conn = new SqlConnection(ConnectionString);

        public InsertCartResponseBE InsertCart(InsertCartRequestBE request) 
        {
            InsertCartResponseBE response = new InsertCartResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_INS_CARTBOOKS";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@BOOKID", request.BookID);
                cmd.Parameters.AddWithValue("@QUANTITY", request.Quantity);
                cmd.Parameters.AddWithValue("@CUSTOMERID", request.CustomerID);
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;
                
                cmd.ExecuteNonQuery();            //Execution of the query

                //fatching the output parameter value from usp
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);

                conn.Close();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }
            return response;

        }

        public List<GetAllCartDetailsResponseBE> GetAllCartDetails(GetAllCartDetailsRequestBE request)
        {

            List<GetAllCartDetailsResponseBE> response = new List<GetAllCartDetailsResponseBE>();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_CARTDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@CUSTOMERID", request.CustomerID);

                SqlDataReader dr = cmd.ExecuteReader();

                while(dr.Read())
                {
                    GetAllCartDetailsResponseBE objResponse = new GetAllCartDetailsResponseBE();
                    objResponse.CustomerID = Convert.ToInt32(dr["CUSTOMERID"]);
                    objResponse.CartID = Convert.ToInt32(dr["CARTID"]);
                    objResponse.BookID = Convert.ToInt32(dr["BOOKID"]);
                    objResponse.Quantity = Convert.ToInt32(dr["QUANTITY"]);
                    objResponse.BookTitle = dr["BOOKTITLE"].ToString();
                    objResponse.BookCoverImage = dr["BOOKCOVERIMAGE"].ToString();
                    objResponse.BookStock = Convert.ToInt32(dr["BOOKSTOCK"]);
                    objResponse.BookPrice = Convert.ToDouble(dr["BOOKPRICE"]);
                    objResponse.SupplierName = dr["SUPPLIERNAME"].ToString();
                    objResponse.Total = Convert.ToDouble(dr["TOTAL"]);
                    response.Add(objResponse);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }

            return response;
        }

        public DeleteCartItemResponseBE DeleteCartItem(DeleteCartItemRequestBE request)
        {
            DeleteCartItemResponseBE response = new DeleteCartItemResponseBE();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_DEL_CARTBOOKS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CARTID", request.CartID);
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);
                conn.Close();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }
            return response;
        }

        public UpdateCartBookValueResponseBE UpdateCartBookValue(UpdateCartBookValueRequestBE request)
        {
            UpdateCartBookValueResponseBE response = new UpdateCartBookValueResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_UPD_CARTBOOKS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CARTID", request.CartID);
                cmd.Parameters.AddWithValue("@QUANTITY", request.Quantity);
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);
                conn.Close();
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
