using OnlineBookStoreBAL;
using OnlineBookStoreBE.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.SupplierPages
{
    public partial class SupplierRegistrationPAge : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            SupplierBAL objSupplierBAL = new SupplierBAL();
            InsertSupplierRequestBE objRequest = new InsertSupplierRequestBE();

            try
            {
                if (txtSupplierPassword.Text != txtSupplierReenterPassword.Text)
                {
                    lblMessage.Text = "Password Mismatch!";
                    return;
                }
                else
                {
                    objRequest.SupplierName = txtSupplierName.Text.ToString();
                    objRequest.SupplierEmail = txtSupplierEmail.Text.ToString();
                    objRequest.SupplierPassword = txtSupplierPassword.Text.ToString();
                    objRequest.SupplierPhone = txtSupplierPhoneNumber.Text.ToString();
                    objRequest.SupplierAddress = txtSupplierAddress.Text.ToString();

                    InsertSupplierResponseBE response = objSupplierBAL.InsertSupplier(objRequest);

                    if (response.StatusCode == 1)
                    {
                        lblMessage.Text = "Registered Successfully!";
                        //Response.Redirect("#");
                    }
                    else
                    {
                        lblMessage.Text = "Registered Failed!";
                        //Response.Redirect("CustomerRegistrationPage.aspx");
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
            Response.Redirect("SupplierLoginPage.aspx");
        }

    }
}