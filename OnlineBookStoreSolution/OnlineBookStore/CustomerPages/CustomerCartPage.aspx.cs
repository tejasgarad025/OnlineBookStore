using OnlineBookStoreBAL;
using OnlineBookStoreBE.Cart;
using OnlineBookStoreBE.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.Cart
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerID"] != null)
            {
                if (!IsPostBack)
                {
                    DisplayCart();
                }
            }
            else
            {
                Response.Redirect("CustomerLoginPage.aspx");
            }
        }

        protected void DisplayCart()
        {
            CartBAL objBAL = new CartBAL();
            GetAllCartDetailsRequestBE request = new GetAllCartDetailsRequestBE();
            try
            {
                request.CustomerID = Convert.ToInt32(Session["CustomerID"]);
                List<GetAllCartDetailsResponseBE> cartList = objBAL.GetAllCartDetails(request);
                dlCartProducts.DataSource = cartList;
                dlCartProducts.DataBind();
                
                //Calculate grand total
                double grandTotal = (from c in cartList
                                     select c.Total).Sum();

                lblGrandTotal.Text = grandTotal.ToString();
 
            }
            catch(Exception ex)
            {
                lblMessage.Text = "Something went wrong!"+ ex.Message;
            }
        }

        protected void btnUpdateQuantity_Command(object sender, CommandEventArgs e)
        {
            CartBAL objBAL = new CartBAL();
            InsertCartRequestBE request = new InsertCartRequestBE();

            try 
	        {	        
		        int itemIndex = Convert.ToInt32(e.CommandArgument);
                DataListItem item = dlCartProducts.Items[itemIndex];

                TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
                request.CustomerID = Convert.ToInt32(Session["CustomerID"]);

                //request.BookID = Convert.ToInt32(dlCartProducts.DataKeys[itemIndex]); --error 
                HiddenField hfBookID = (HiddenField)item.FindControl("hfBookID");
                request.BookID = Convert.ToInt32(hfBookID.Value);

                request.Quantity = Convert.ToInt32(txtQuantity.Text);
                InsertCartResponseBE response = objBAL.InsertCart(request);
                if (response.StatusCode == 1)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Record saved successfully!');", true);
                }
                if (response.StatusCode == -1)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Stock not Available');", true);
                }
                else{
                    ClientScript.RegisterStartupScript(this.GetType(), "alert","alert('Record save unsuccessfull!');",true);
                }
                DisplayCart();
	        }
	        catch (Exception ex)
	        {
		        lblMessage.Text = "contact admin!" + ex.Message;
	        }
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        { 
            InsertOrderRequestBE request = new InsertOrderRequestBE();
            OrderBAL objOrderBAL = new OrderBAL();

            try
            {
                request.CustomerID = Convert.ToInt32(Session["CustomerID"]);
                InsertOrderResponseBE response = objOrderBAL.InsertOrder(request);
                if(response.StatusCode == 1)
                {
                    lblMessage.Text = "Successful!";
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('order placed!');", true);
                    Response.Redirect("SummaryPage.aspx?orderid="+ Convert.ToInt32(response.OrderIdRet));                    
                }
                else
                {
                    lblMessage.Text = "not Succcessful!";
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('couldn't place order!');", true);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "contact admin!" + ex.Message;
            }
        }

        protected void btnRedirectHome_Click1(object sender, EventArgs e)
        {
            Response.Redirect("CustomerHomePage.aspx");
        }

        protected void btnDelete_Command(object sender, CommandEventArgs e)
        {
            DeleteCartItemRequestBE request = new DeleteCartItemRequestBE();
            CartBAL objCartBAL = new CartBAL();
            try
            {
                int itemIndex = Convert.ToInt32(e.CommandArgument);
                DataListItem item = dlCartProducts.Items[itemIndex];
                HiddenField hfCartID = (HiddenField)item.FindControl("hfCartID");
                request.CartID = Convert.ToInt32(hfCartID.Value);
                DeleteCartItemResponseBE response = objCartBAL.DeleteCartItem(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "deleted";
                    DisplayCart();
                }
                else
                {
                    lblMessage.Text = "not deleted";
                }
            }
            catch 
            {
                lblMessage.Text = "Something went wrong";
            }
        }

        protected void btnDecrement_Command(object sender, CommandEventArgs e)
        {
            UpdateCartBookValueRequestBE request = new UpdateCartBookValueRequestBE();
            CartBAL objCartBAL = new CartBAL();
            try
            {
                int itemIndex = Convert.ToInt32(e.CommandArgument);
                DataListItem item = dlCartProducts.Items[itemIndex];
                HiddenField hfCartID = (HiddenField)item.FindControl("hfCartID");
                request.CartID = Convert.ToInt32(hfCartID.Value);
                request.Quantity = -1;
                UpdateCartBookValueResponseBE response = objCartBAL.UpdateCartBookValue(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "updated";
                    DisplayCart();
                }
                else if (response.StatusCode == 2)
                {
                    lblMessage.Text = "deleted";
                    DisplayCart();
                }
                else
                {
                    lblMessage.Text = "not found";
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong";
            }
        }

        protected void btnIncrement_Command(object sender, CommandEventArgs e)
        {
            UpdateCartBookValueRequestBE request = new UpdateCartBookValueRequestBE();
            CartBAL objCartBAL = new CartBAL();
            try
            {
                int itemIndex = Convert.ToInt32(e.CommandArgument);
                DataListItem item = dlCartProducts.Items[itemIndex];
                HiddenField hfCartID = (HiddenField)item.FindControl("hfCartID");
                request.CartID = Convert.ToInt32(hfCartID.Value);
                request.Quantity = 1;
                UpdateCartBookValueResponseBE response = objCartBAL.UpdateCartBookValue(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "updated";
                    DisplayCart();
                }                
                else
                {
                    lblMessage.Text = "not found";
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong";
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("customerRegistrationPage.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session["CustomerID"] = null;
            Session["CustomerName"] = null;
            Response.Redirect("customerLoginPage.aspx");

        }
    }
}