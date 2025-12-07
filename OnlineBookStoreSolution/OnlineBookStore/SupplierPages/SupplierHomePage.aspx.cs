using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.SupplierPages
{
    public partial class WebForm2 : System.Web.UI.Page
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

        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            Response.Redirect("CategoryRegistrationPage.aspx");
        }

        protected void btnAddBook_Click(object sender, EventArgs e)
        {
            Response.Redirect("InsertBookPage.aspx");
        }

        protected void btnAllOrders_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewOrderPage.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session["SupplierID"] = null;
            Session["SupplierName"] = null;
            Response.Redirect("SupplierLoginPage.aspx");
        }

        protected void btnViewCategories_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCategoryPage.aspx");
        }

        protected void btnViewProducts_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewProductsPage.aspx");
        }


        protected void btnSupplierLogin_Click(object sender, EventArgs e)
        {
            Session["SupplierID"] = null;
            Session["SupplierName"] = null;
            Response.Redirect("SupplierLoginPage.aspx");
        }

        protected void btnsupplierRegistration_Click(object sender, EventArgs e)
        {
            Response.Redirect("SupplierRegistrationPage.aspx");
        }
    }
}