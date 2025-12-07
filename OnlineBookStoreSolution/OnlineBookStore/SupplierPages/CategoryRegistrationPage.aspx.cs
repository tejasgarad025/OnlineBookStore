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
    public partial class CategoryRegistrationPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SupplierID"] == null)
                {
                    Response.Redirect("SupplierLoginPage.aspx");
                }
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            CategoryBAL objCategoryBAL = new CategoryBAL();
            InsertCategoryRequestBE objRequest = new InsertCategoryRequestBE();

            try
            {
                if (txtCategoryName.Text == "")
                {
                    lblMessage.Text = "Insert category!";
                }
                else if (txtCategoryDescription.InnerText == "")
                {
                    lblMessage.Text = "Insert Description!";
                }
                else
                {
                    objRequest.CategoryName = txtCategoryName.Text.ToString();
                    objRequest.CategoryDescription = txtCategoryDescription.InnerText.ToString();
                    //                    InsertSupplierResponseBE response = objSupplierBAL.InsertSupplier(objRequest);
                    InsertCategoryResponseBE response = objCategoryBAL.InsertCategory(objRequest);
                    if (response.StatusCode == 1)
                    {
                        lblMessage.Text = "Inserted successfully!";
                        txtCategoryName.Text = "";
                        txtCategoryDescription.InnerText = "";
                    }
                    else if (response.StatusCode == -1)
                    {
                        lblMessage.Text = "Already exist!";
                        txtCategoryName.Text = "";
                        txtCategoryDescription.InnerText = "";
                    }
                    else
                    {
                        lblMessage.Text = "Inserted terminated!";
                    }
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Unexpected error! contact admin";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {            
            Session["SupplierID"] = null;
            Session["SupplierName"] = null;
            Response.Redirect("SupplierLoginPage.aspx");
       }
    }
}