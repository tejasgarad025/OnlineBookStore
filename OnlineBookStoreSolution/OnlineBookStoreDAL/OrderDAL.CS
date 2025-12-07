using OnlineBookStoreBE.Order;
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
    public class OrderDAL
    {
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(ConnectionString);

        public InsertOrderResponseBE InsertOrder (InsertOrderRequestBE request)
        {
            InsertOrderResponseBE response = new InsertOrderResponseBE();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_UPD_PLACEORDER";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CUSTOMERID", request.CustomerID);
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;
                SqlParameter OrderIDRetParameter = cmd.Parameters.Add("@ORDERIDRET", SqlDbType.Int);
                OrderIDRetParameter.Direction = ParameterDirection.Output;
                int count = cmd.ExecuteNonQuery();
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);
                response.OrderIdRet = Convert.ToInt32(cmd.Parameters["@OrderIDRet"].Value);
                conn.Close();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }
            return response;
        }

        public GetOrderResponseBE GetOrder(GetOrderRequestBE request)
        {
                GetOrderResponseBE response = new GetOrderResponseBE();

                try
                {
                    conn.Open();                                //open connection with backend databasealways inside a function
                    SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                    cmd.Connection = conn;
                    cmd.CommandText = "USP_GET_ORDERDETAILS";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ORDERID", request.OrderID);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        response.OrderID = Convert.ToInt32(dr["ORDERID"]);
                        response.Total = Convert.ToDouble(dr["TOTAL"]);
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

        public List<GetAllOrdersResponseBE> GetAllOrders(GetAllOrdersRequestBE request)
        {
            List<GetAllOrdersResponseBE> response = new List<GetAllOrdersResponseBE>();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ORDERHISTORY";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CUSTOMERID", request.CustomerID);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    GetAllOrdersResponseBE res = new GetAllOrdersResponseBE();
                    res.OrderID = Convert.ToInt32(dr["ORDERID"]);
                    res.OrderDate = dr["ORDERDATE"].ToString();
                    res.BookTitle = dr["BOOKTITLE"].ToString();
                    res.BookPrice = Convert.ToDouble(dr["BOOKPRICE"]);
                    res.Quantity = Convert.ToInt32(dr["QUANTITY"]);
                    res.Total = Convert.ToDouble(dr["TOTAL"]);
                    res.SupplierName = dr["SUPPLIERNAME"].ToString();
                    res.OrderStatus = dr["ORDERSTATUS"].ToString();
                    response.Add(res);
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

        public List<GetSupplierOrderResponseBE> GetSupplierOrders(GetSupplierOrderRequestBE request)
        {
            List<GetSupplierOrderResponseBE> response = new List<GetSupplierOrderResponseBE>();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ORDERPLACED";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SUPPLIERID", request.SupplierID);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    GetSupplierOrderResponseBE res = new GetSupplierOrderResponseBE();
                    res.OrderID = Convert.ToInt32(dr["ORDERID"]);
                    res.OrderDate = dr["ORDERDATE"].ToString();
                    res.BookTitle = dr["BOOKTITLE"].ToString();
                    res.BookPrice = Convert.ToDouble(dr["BOOKPRICE"]);
                    res.Quantity = Convert.ToInt32(dr["QUANTITY"]);
                    res.Total = Convert.ToDouble(dr["TOTAL"]);
                    res.CustomerName = dr["CUSTOMERNAME"].ToString();
                    res.CustomerPhone = dr["CUSTOMERPHONE"].ToString();
                    res.CustomerAddress = dr["CUSTOMERADDRESS"].ToString();
                    res.OrderStatus = dr["ORDERSTATUS"].ToString();
                    res.BookID = Convert.ToInt32(dr["BOOKID"]);
                    response.Add(res);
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

        public List<GetAllorderStatusResponseBE> GetAllOrdersStatus()
        {
            List<GetAllorderStatusResponseBE> response = new List<GetAllorderStatusResponseBE>();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ALLORDERDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    GetAllorderStatusResponseBE res = new GetAllorderStatusResponseBE();
                    res.OrderID = Convert.ToInt32(dr["ORDERID"]);
                    res.OrderDate = dr["ORDERDATE"].ToString();
                    res.BookTitle = dr["BOOKTITLE"].ToString();
                    res.BookPrice = Convert.ToDouble(dr["BOOKPRICE"]);
                    res.Quantity = Convert.ToInt32(dr["QUANTITY"]);
                    res.Total = Convert.ToDouble(dr["TOTAL"]);
                    res.CustomerName = dr["CUSTOMERNAME"].ToString();
                    res.CustomerPhone = dr["CUSTOMERPHONE"].ToString();
                    res.CustomerAddress = dr["CUSTOMERADDRESS"].ToString();
                    res.SupplierName = dr["SUPPLIERNAME"].ToString();
                    res.OrderStatus = dr["ORDERSTATUS"].ToString();                   
                    response.Add(res);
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
                
        public UpdateOrderStatusResponseBE UpdateOrderStatus(UpdateOrderStatusRequestBE request)
        {
            UpdateOrderStatusResponseBE response = new UpdateOrderStatusResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_UDT_ORDERSTATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("ORDERID", request.OrderID);
                cmd.Parameters.AddWithValue("BOOKID", request.BookID);
                cmd.Parameters.AddWithValue("ORDERSTATUS", request.OrderStatus);
                int count = cmd.ExecuteNonQuery();
                response.StatusCode = (count == 1) ? 1 : 0;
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
