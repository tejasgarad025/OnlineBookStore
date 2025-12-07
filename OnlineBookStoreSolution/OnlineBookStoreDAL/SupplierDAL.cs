using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using OnlineBookStoreBE.Supplier;
using OnlineBookStoreLogManager;

namespace OnlineBookStoreDAL
{
    public class SupplierDAL
    {
        //fatch connection string from web.config file
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        //create an object of connection class
        SqlConnection conn = new SqlConnection(ConnectionString);

        public InsertSupplierResponseBE InsertSupplier (InsertSupplierRequestBE request)
        {
            InsertSupplierResponseBE response = new InsertSupplierResponseBE();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_INS_SUPPLIERDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@SUPPLIERNAME", request.SupplierName);
                cmd.Parameters.AddWithValue("@SUPPLIEREMAIL", request.SupplierEmail);
                cmd.Parameters.AddWithValue("@SUPPLIERPASSWORD", request.SupplierPassword);
                cmd.Parameters.AddWithValue("@SUPPLIERPHONE", request.SupplierPhone);
                cmd.Parameters.AddWithValue("@SUPPLIERADDRESS", request.SupplierAddress);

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

        public List<GetAllSupplierBookResponseBE> GetAllSupplierBook(GetAllSupplierBookRequestBE request)
        {
            List<GetAllSupplierBookResponseBE> lst = new List<GetAllSupplierBookResponseBE>();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ALLSUPPLIERBOOKS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SUPPLIERID", request.SupplierID);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    GetAllSupplierBookResponseBE objItem = new GetAllSupplierBookResponseBE();
                    objItem.BookID = Convert.ToInt32(dr["BOOKID"]);
                    objItem.BookAuthor = dr["BOOKAUTHOR"].ToString();
                    objItem.BookCoverImage = dr["BOOKCOVERIMAGE"].ToString();
                    objItem.BookDescription = dr["BOOKDESCRIPTION"].ToString();
                    objItem.BookISBN = dr["BOOKISBN"].ToString();
                    objItem.BookPrice = Convert.ToDouble(dr["BOOKPRICE"]);
                    objItem.BookStock = Convert.ToInt32(dr["BOOKSTOCK"]);
                    objItem.BookTitle = dr["BOOKTITLE"].ToString();
                    objItem.CategoryID = Convert.ToInt32(dr["CATEGORYID"]);
                    objItem.SupplierId = Convert.ToInt32(dr["SUPPLIERID"]);
                    lst.Add(objItem);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }
            return lst;
        }

        public List<GetAllSupplierResponseBE> GetAllSupplier()
        {
            List<GetAllSupplierResponseBE> response = new List<GetAllSupplierResponseBE>();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ALL_SUPPLIERDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    GetAllSupplierResponseBE res = new GetAllSupplierResponseBE();
                    res.SupplierID = Convert.ToInt32(dr["SUPPLIERID"]);
                    res.SupplierName = dr["SUPPLIERNAME"].ToString();
                    res.SupplierEmail = dr["SUPPLIEREMAIL"].ToString();
                    res.SupplierPhoneNo = dr["SUPPLIERPHONE"].ToString();
                    res.SupplierAddress = dr["SUPPLIERADDRESS"].ToString();
                    res.SupplierIsActive = Convert.ToInt32(dr["SUPPLIERISACTIVE"]);                    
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
    }
}
