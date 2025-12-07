using OnlineBookStoreBAL;
using OnlineBookStoreBE.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.CustomerPages
{
    public partial class Summarypage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GetOrderRequestBE request = new GetOrderRequestBE();
            OrderBAL objBAL = new OrderBAL();
            try
            {
                request.OrderID = Convert.ToInt32(Request.QueryString["orderid"]);
                GetOrderResponseBE response = objBAL.GetOrder(request);
                lblOrderIDDisplay.Text = response.OrderID.ToString();
                lblPriceDisplay.Text = response.Total.ToString();
            }
            catch 
            {
                lblOrderIDDisplay.Text = "not found";
                lblPriceDisplay.Text = "not found";
            }
        }

        protected void btnRedirectHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerHomePage.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session["CustomerID"] = null;
            Session["CustomerName"] = null;
            Response.Redirect("CustomerLoginPage.aspx");
        }
    }
}