using OnlineBookStoreBAL;
using OnlineBookStoreBE.AuthenticateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.CustomerPages
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            AuthenticateUserRequestBE request = new AuthenticateUserRequestBE();
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();

            try
            {
                request.UserEmail = txtCustomerEmail.Text.ToString();
                request.UserPassword = txtCustomerPassword.Text.ToString();
                request.UserRole = "CUSTOMER";

                AuthenticateUserResponseBE res = objBAL.AuthenticateUser(request);

                if (res.StatusCode == 1)
                {
                    lblMessage.Text = "Login Successfull";
                    Session["CustomerID"] = res.UserID.ToString();
                    Session["CustomerName"] = res.UserName.ToString();
                    Response.Redirect("CustomerHomePage.aspx");
                }
                else if(res.StatusCode == -2)
                {
                    lblMessage.Text = "User not found!";
                }
                else
                {
                    lblMessage.Text = "Not Registered";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Something went wrong!" + ex.Message;
            }
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerRegistrationPage.aspx");
        }

        protected void btnSupplierLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("/SupplierPages/SupplierLoginPage.aspx");
        }

        protected void BtnAdminLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("/AdminPages/AdminLoginPage.aspx");

        }

        protected void btnCustomerLogin_Click(object sender, EventArgs e)
        {
            AuthenticateUserRequestBE request = new AuthenticateUserRequestBE();
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();

            try
            {
                request.UserEmail = txtCustomerEmail.Text.ToString();
                request.UserPassword = txtCustomerPassword.Text.ToString();
                request.UserRole = "CUSTOMER";

                AuthenticateUserResponseBE res = objBAL.AuthenticateUser(request);

                if (res.StatusCode == 1)
                {
                    lblMessage.Text = "Login Successfull";
                    Session["CustomerID"] = res.UserID.ToString();
                    Session["CustomerName"] = res.UserName.ToString();
                    Response.Redirect("CustomerHomePage.aspx");
                }
                else if (res.StatusCode == -2)
                {
                    lblMessage.Text = "User not found!";
                }
                else
                {
                    lblMessage.Text = "Not Registered";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Something went wrong!" + ex.Message;
            }
        }

    }
}