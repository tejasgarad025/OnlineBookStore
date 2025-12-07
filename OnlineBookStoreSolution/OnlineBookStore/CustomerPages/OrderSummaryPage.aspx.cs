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
    public partial class OrderSummaryPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["CustomerID"] == null)
                {
                    lblMessage.Text = "login first";
                    Response.Redirect("CustomerLoginPage.aspx");
                }
            }
            DisplayOrder();
        }

        protected void DisplayOrder()
        {
            GetAllOrdersRequestBE request = new GetAllOrdersRequestBE();
            OrderBAL objBAL = new OrderBAL();

            try
            {
                request.CustomerID = Convert.ToInt32(Session["CustomerID"]);
                List<GetAllOrdersResponseBE> response = objBAL.GetAllOrders(request);
                grdOrders.DataSource = response;
                grdOrders.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Something went wrong!" + ex.Message;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Session["CustomerID"] = null;
            Session["CustomerName"] = null;
            Response.Redirect("CustomerLoginPage.aspx");
        }

        protected void btnCart_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerCartPage.aspx");
        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerRegistrationPage.aspx");
        }

    }
}