using OnlineBookStoreBAL;
using OnlineBookStoreBE.AuthenticateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.SupplierPages
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnAdminLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("/AdminPages/AdminLoginPage.aspx");
        }

        protected void btnsupplierRegistration_Click(object sender, EventArgs e)
        {
            Response.Redirect("SupplierRegistrationPage.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            AuthenticateUserRequestBE request = new AuthenticateUserRequestBE();
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();

            try
            {
                request.UserEmail = txtSupplierEmail.Text; ToString();
                request.UserPassword = txtSupplierPassword.Text.ToString();
                request.UserRole = "SUPPLIER";

                AuthenticateUserResponseBE res = objBAL.AuthenticateUser(request);

                if (res.StatusCode == 1)
                {
                    lblMessage.Text = "Login Successfull";
                    Session["SupplierID"] = res.UserID.ToString();
                    Session["SupplierName"] = res.UserName.ToString();
                    Response.Redirect("SupplierHomePage.aspx");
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

        protected void btnCustomerLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("/CustomerPages/CustomerLoginPage.aspx");
        }

    }
}