using OnlineBookStoreBAL;
using OnlineBookStoreBE.AuthenticateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.AdminPages
{
    public partial class AdminLoginPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSupplierLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("/SupplierPages/SupplierLoginPage.aspx");
        }

        protected void BtnCustomerLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("/CustomerPages/CustomerLoginPage.aspx");
        }

        protected void btnSupplierRegistration_Click(object sender, EventArgs e)
        {
            Response.Redirect("/SupplierPages/SupplierRegistrationPage.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            AuthenticateAdminRequestBE request = new AuthenticateAdminRequestBE();
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();

            try
            {
                request.AdminName = txtAdminName.Text.ToString();
                request.AdminPassword = txtAdminPassword.Text.ToString();
                AuthenticateAdminResponseBE response = objBAL.AuthenticateAdmin(request);
                if (response.StatusCode == 1)
                {
                    Session["AdminID"] = Convert.ToInt32(response.AdminID);
                    Session["AdminName"] = response.AdminName.ToString();
                    Response.Redirect("AdminHomePage.aspx");
                }
                else if (response.StatusCode == 1)
                {
                    lblMessage.Text = "Server Error!";
                }
                else
                {
                    lblMessage.Text = "Admin not found!";
                }
            }
            catch 
            {
                lblMessage.Text = "Somthing went  wrong!";
            }
        }
    }
}