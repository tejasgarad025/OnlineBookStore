using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OnlineBookStoreBE.Customer;
using OnlineBookStoreBAL;

namespace OnlineBookStore.CustomerPages
{
    public partial class CustomerRegistrationPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            CustomerBAL objCustomerBAL = new CustomerBAL();
            InsertCustomerRequestBE objRequest = new InsertCustomerRequestBE();

            try
            {
                if(txtCustomerPassword.Text != txtCustomerReenterPassword.Text)
                {
                    lblMessage.Text = "Password Mismatch!";
                    return;
                }
                else
                {
                    objRequest.CustomerName = txtCustomerName.Text.ToString();
                    objRequest.CustomerEmail = txtCustomerEmail.Text.ToString();
                    objRequest.CustomerPassword = txtCustomerPassword.Text.ToString();
                    objRequest.CustomerPhone = txtCustomerPhoneNumber.Text.ToString();
                    objRequest.CustomerAddress = txtCustomerAddress.Text.ToString();

                    InsertCustomerResponseBE response = objCustomerBAL.InsertCustomer(objRequest);

                    if (response.StatusCode == 1)
                    {
                        lblMessage.Text = "Registered Successfully!";
                        Response.Redirect("CustomerLoginPage.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "Registered Failed!";
                    }
                }
                
            }
            catch (Exception)
            {
                lblMessage.Text = "Something went wrong! please contact admin";
                //throw;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerLoginPage.aspx");
        }

        protected void btnSupplierRegistration_Click(object sender, EventArgs e)
        {
            Response.Redirect("/SupplierPages/SupplierRegistrationPage.aspx");
        }

    }
}