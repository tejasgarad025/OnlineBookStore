using OnlineBookStoreBE.Books;
using OnlineBookStoreBE.Supplier;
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
    public class BookDAL
    {
        //fatch connection string from web.config file
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        //create an object of connection class
        SqlConnection conn = new SqlConnection(ConnectionString);

        public InsertBookResponseBE InsertBook (InsertBookRequestBE request)
        {

            InsertBookResponseBE response = new InsertBookResponseBE();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_INS_BOOKDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@BOOKTITLE", request.BookTitle);
                cmd.Parameters.AddWithValue("@BOOKAUTHOR", request.BookAuthor);
                cmd.Parameters.AddWithValue("@BOOKDESCRIPTION", request.BookDescription);
                cmd.Parameters.AddWithValue("@BOOKPRICE", request.BookPrice);
                cmd.Parameters.AddWithValue("@BOOKSTOCK", request.BookStock);
                cmd.Parameters.AddWithValue("@CATEGORYID", request.CategoryID);
                cmd.Parameters.AddWithValue("@BOOKCOVERIMAGE", request.BookCoverImage);
                cmd.Parameters.AddWithValue("@BOOKISBN", request.BookISBN);
                cmd.Parameters.AddWithValue("@SUPPLIERID", request.SupplierId);

                //REGISTER AN OUTPUT PARAMETER FOR RECIEVING THE OUTPUT FROM USP
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();            //Execution of the query

                //fatching the output parameter value from usp
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);

                conn.Close();
            }
            catch (Exception)
            {
                throw;
            }

            return response;
        }

        public List<GetAllBookResponseBE> GetAllBook()
        {
            List<GetAllBookResponseBE> lst = new List<GetAllBookResponseBE>();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ALLBOOKS";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    GetAllBookResponseBE objItem = new GetAllBookResponseBE();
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
            catch (Exception)
            {
                throw;
            }
            return lst;
        }

        public DeleteBookSupplierResponseBE DeleteSupplierBook(DeleteBookSupplierRequestBE request)
        {
            DeleteBookSupplierResponseBE response = new DeleteBookSupplierResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_DEL_SUPPLIERADDEDBOOK";
                cmd.Parameters.AddWithValue("@BOOKID", request.BookID);
                cmd.CommandType = CommandType.StoredProcedure;

                int count = cmd.ExecuteNonQuery();

                response.StatusCode = (count > 0) ? 1 : 0;
                conn.Close();
            }
            catch (Exception)
            {
                throw;
            }
            return response;
        }

        public UpdateBookSupplierResponseBE UpdateBook(UpdateBookSupplierRequestBE request)
        {
            UpdateBookSupplierResponseBE response = new UpdateBookSupplierResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_UPD_SUPPLIERUPDATEBOOK";
                cmd.Parameters.AddWithValue("@BOOKID", request.BookID);
                cmd.Parameters.AddWithValue("@BOOKTITLE", request.BookTitle);
                cmd.Parameters.AddWithValue("@BOOKAUTHOR", request.BookAuthor);
                cmd.Parameters.AddWithValue("@BOOKPRICE", request.BookPrice);
                cmd.Parameters.AddWithValue("@BOOKSTOCK", request.BookStock);
                cmd.Parameters.AddWithValue("@BOOKCOVERIMAGE", request.BookCoverImage);
                cmd.Parameters.AddWithValue("@BOOKISBN", request.BookISBN);
                cmd.CommandType = CommandType.StoredProcedure;

                int count = cmd.ExecuteNonQuery();


                response.StatusCode = (count > 0) ? 1 : 0;

                conn.Close();
            }
            catch(Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }
            
            return response;

        }


        public GetBookResponseBE GetBookDetail(GetBookRequestBE request)
        {
            GetBookResponseBE response = new GetBookResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_BOOKDETAIL";
                cmd.Parameters.AddWithValue("@BOOKID", request.BookID);
                cmd.CommandType = CommandType.StoredProcedure;

                //REGISTER AN OUTPUT PARAMETER FOR RECIEVING THE OUTPUT FROM USP
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;

                SqlDataReader dr = cmd.ExecuteReader();            //Execution of the query

                //fatching the output parameter value from usp
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);
                while (dr.Read())
                {
                    //SELECT B.BOOKID,B.BOOKTITLE,B.BOOKAUTHOR,B.BOOKPRICE,B.BOOKDESCRIPTION,B.BOOKCOVERIMAGE,B.BOOKSTOCK,B.BOOKISBN,S.SUPPLIERNAME,C.CATEGORYNAME
                    response.BookID = Convert.ToInt32(dr["BOOKID"]);
                    response.BookTitle = dr["BOOKTITLE"].ToString();
                    response.BookAuthor = dr["BOOKAUTHOR"].ToString();
                    response.BookPrice = Convert.ToDouble(dr["BOOKPRICE"]);
                    response.BookDescription = dr["BOOKDESCRIPTION"].ToString();
                    response.BookCoverImage = dr["BOOKCOVERIMAGE"].ToString();
                    response.BookStock = Convert.ToInt32(dr["BOOKSTOCK"]);
                    response.BookISBN = dr["BOOKISBN"].ToString();
                    response.SupplierName = dr["SUPPLIERNAME"].ToString();
                    response.CategoryName = dr["CATEGORYNAME"].ToString();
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