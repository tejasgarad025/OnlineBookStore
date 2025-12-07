using OnlineBookStoreBAL;
using OnlineBookStoreBE.Books;
using OnlineBookStoreBE.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.CustomerPages
{
    public partial class ProductDetailsPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerID"] == null)
            {
                Response.Redirect("CustomerLoginPage.aspx");
            }
            if(!IsPostBack)
            {
                ViewBook();
            }      
        }

        protected void ViewBook()
        {
            GetBookRequestBE request = new GetBookRequestBE();
            BookBAL objBAL = new BookBAL();
            try
            {
                request.BookID = Convert.ToInt32(Request.QueryString["BookID"]);
                GetBookResponseBE response = objBAL.GetBookDetail(request);
                imgBookCoverImage.ImageUrl = response.BookCoverImage.ToString();
                lblBookTitle.Text = response.BookTitle.ToString();
                lblAuthorName.Text = response.BookAuthor.ToString();
                lblBookCategory.Text = response.CategoryName.ToString();
                lblBookDescription.Text = response.BookDescription.ToString();
                lblBookISBN.Text = response.BookISBN.ToString();
                lblSupplierName.Text = response.SupplierName.ToString();
                lblBookPrice.Text = response.BookPrice.ToString();
                lblBookStock.Text = response.BookStock.ToString();
            }
            catch 
            {
               
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBookQuantity.Text != "")
                {
                    if (Convert.ToInt32(txtBookQuantity.Text) < 0)
                    {
                        lblInsertMessage.Text = "Insert a valid quantity!";

                    }
                    else
                    {
                        CartBAL objCartBAL = new CartBAL();
                        InsertCartRequestBE request = new InsertCartRequestBE();
                        try
                        {
                            request.BookID = Convert.ToInt32(Request.QueryString["BookID"]);
                            if (Session["CustomerID"] == null)
                            {
                                Response.Redirect("CustomerLoginPage.aspx");
                            }
                            request.CustomerID = Convert.ToInt32(Session["CustomerID"]);
                            request.Quantity = Convert.ToInt32(txtBookQuantity.Text);
                            InsertCartResponseBE response = objCartBAL.InsertCart(request);
                            if (response.StatusCode == 1)
                            {
                                txtBookQuantity.Text = "";
                                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Item added successfully!');", true);
                            }
                            if (response.StatusCode == 3)
                            {
                                txtBookQuantity.Text = "";
                                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Insufficient stock!');", true);
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Could not add item');", true);
                            }
                        }
                        catch
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Something went wrong');", true);
                        }
                    }

                }
                else
                {
                    lblInsertMessage.Text = "Insert a quantity!";
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Something went wrong');", true);

            }
            
        }

        protected void btnCart_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerCartPage.aspx");
        }
    }
}