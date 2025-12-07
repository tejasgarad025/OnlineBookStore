using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using OnlineBookStoreBE.Supplier;
using System.Data;
using OnlineBookStoreBE.Category;
using OnlineBookStoreLogManager;
using OnlineBookStoreBE.Customer;

namespace OnlineBookStoreDAL
{
    public class CategoryDAL
    {
        //fatch connection string from web.config file
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        //create an object of connection class
        SqlConnection conn = new SqlConnection(ConnectionString);

        public InsertCategoryResponseBE InsertCategory(InsertCategoryRequestBE request)
        {
            InsertCategoryResponseBE response = new InsertCategoryResponseBE();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_INS_CATEGORYDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@CATEGORYNAME", request.CategoryName);
                cmd.Parameters.AddWithValue("@CATEGORYDESCRIPTION", request.CategoryDescription);

                //REGISTER AN OUTPUT PARAMETER FOR RECIEVING THE OUTPUT FROM USP
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;

                int count = cmd.ExecuteNonQuery();            //Execution of the query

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

        public List<GetAllCategoriesResponseBE> GetAllCategories()
        {
            List<GetAllCategoriesResponseBE> lst = new List<GetAllCategoriesResponseBE>();

            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_ALLCATEGORIESDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    GetAllCategoriesResponseBE objItem = new GetAllCategoriesResponseBE();
                    objItem.CategoryID = Convert.ToInt32(dr["CATEGORYID"]);
                    objItem.CategoryName = dr["CATEGORYNAME"].ToString();
                    objItem.CategoryDescription = dr["CATEGORYDESCRIPTION"].ToString();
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
    }
}
