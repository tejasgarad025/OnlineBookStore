using OnlineBookStoreBE.AuthenticateUser;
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

    public class AuthenticateUserDAL
    {
        //fatch connection string from web.config file
        static string ConnectionString = ConfigurationManager.ConnectionStrings["OnlineBookStoreDBConnectionString"].ToString();
        //create an object of connection class
        SqlConnection conn = new SqlConnection(ConnectionString);

        public AuthenticateUserResponseBE AuthenticateUser(AuthenticateUserRequestBE request)
        {
            AuthenticateUserResponseBE response = new AuthenticateUserResponseBE();
            try 
	        {	        
		        conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_AUTHENTICATEUSER";
                cmd.CommandType = CommandType.StoredProcedure;

                //Adding data to stored procedure
                cmd.Parameters.AddWithValue("@USEREMAIL", request.UserEmail);
                cmd.Parameters.AddWithValue("@USERPASSWORD", request.UserPassword);
                cmd.Parameters.AddWithValue("@ROLE", request.UserRole);

                //REGISTER AN OUTPUT PARAMETER FOR RECIEVING THE OUTPUT FROM USP
                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;
                SqlParameter UserIDParameter = cmd.Parameters.Add("@USERID", SqlDbType.Int);
                UserIDParameter.Direction = ParameterDirection.Output;
                SqlParameter UserNameParameter = cmd.Parameters.Add("@USERNAME", SqlDbType.VarChar,20);
                UserNameParameter.Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();            //Execution of the query

                //fatching the output parameter value from usp
                response.StatusCode = Convert.ToInt32(cmd.Parameters["@StatusCode"].Value);
                if (cmd.Parameters["@USERID"].Value != DBNull.Value)
                {
                    response.UserID = Convert.ToInt32(cmd.Parameters["@USERID"].Value);
                }
                response.UserName = cmd.Parameters["@UserName"].Value.ToString();
                
                conn.Close();
	        }
            catch (Exception ex)
            {
                LogManager.Log(ex);
                throw;
            }

            return response;
        }

        public AuthenticateAdminResponseBE AuthenticateAdmin(AuthenticateAdminRequestBE request)
        {
            AuthenticateAdminResponseBE response = new AuthenticateAdminResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_GET_AUTHENTICATEADMIN";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ADMINNAME", request.AdminName);
                cmd.Parameters.AddWithValue("@ADMINPASSWORD", request.AdminPassword);

                SqlParameter StatusCodeParameter = cmd.Parameters.Add("@STATUSCODE", SqlDbType.Int);
                StatusCodeParameter.Direction = ParameterDirection.Output;
                SqlParameter AdminIDParameter = cmd.Parameters.Add("@ADMINID", SqlDbType.Int);
                AdminIDParameter.Direction = ParameterDirection.Output;
                SqlParameter AdminNameParameter = cmd.Parameters.Add("@ADMINNAMERET", SqlDbType.VarChar, 20);
                AdminNameParameter.Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                response.StatusCode = Convert.ToInt32(cmd.Parameters["@STATUSCODE"].Value);
                if (cmd.Parameters["@ADMINID"].Value != DBNull.Value)
                {
                    response.AdminID = Convert.ToInt32(cmd.Parameters["@ADMINID"].Value);
                    response.AdminName = cmd.Parameters["@ADMINNAMERET"].Value.ToString();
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

        public ActivateUserResponseBE ActivateUser(ActivateUserRequestBE request)
        {
            ActivateUserResponseBE response = new ActivateUserResponseBE();
            try
            {
                conn.Open();                                //open connection with backend databasealways inside a function
                SqlCommand cmd = new SqlCommand();          //sqlcommand object to execute sql queries..
                cmd.Connection = conn;
                cmd.CommandText = "USP_UPT_USERSTATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@USERID", request.UserID);
                cmd.Parameters.AddWithValue("@ACTIVATIONSTATUS", request.Activation);
                cmd.Parameters.AddWithValue("@USERROLE", request.UserRole);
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
