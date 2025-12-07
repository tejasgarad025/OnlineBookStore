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
    public partial class CustomerHomePage : System.Web.UI.Page
    {

        List<GetAllBookResponseBE> GetBookResponse = new List<GetAllBookResponseBE>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["CustomerID"] == null)
                {
                    Response.Redirect("CustomerLoginPage.aspx");
                }
                loadBooks();
            }            
        }

        public void loadBooks()
        {
            BookBAL objBookBAL = new BookBAL();
            try
            {
                GetBookResponse = objBookBAL.GetAllBook();
                dlBookDetails.DataSource = GetBookResponse;
                dlBookDetails.DataBind();
            }
            catch
            {
                lblMessage.Text = "NO DATA FOUND";
            }
        }

        protected void lbtnAddToCart_Command(object sender, CommandEventArgs e)
        {
            InsertCartRequestBE request = new InsertCartRequestBE();
            CartBAL objBAL = new CartBAL();

            try
            {
                request.BookID = Convert.ToInt32(e.CommandArgument);
                request.CustomerID = Convert.ToInt32(Session["CustomerID"]);
                request.Quantity = 1;
                InsertCartResponseBE response = objBAL.InsertCart(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "Added to cart!";
                }
                else
                {
                    lblMessage.Text = "Unable to add to cart!";
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Something Went wrong!";
            }
        }

        protected void dlBookDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["CustomerID"] = null;
            Session["CustomerName"] = null;
            Response.Redirect("CustomerLoginPage.aspx");
        }

        protected void btnCart_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerCartPage.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Session["CustomerID"] = null;
            Session["CustomerName"] = null;
            Response.Redirect("CustomerLoginPage.aspx");
        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerRegistrationPage.aspx");
        }

        protected void lbtnProdView_Command(object sender, CommandEventArgs e)
        {
            int BookID = Convert.ToInt32(e.CommandArgument);
            Response.Redirect("BookDetailsPage.aspx?BookID="+ BookID);
        }

        protected void btnCategories_Command(object sender, CommandEventArgs e)
        {
            txtsearch.Text = "";
            BookBAL objBookBAL = new BookBAL();
            GetBookResponse = objBookBAL.GetAllBook();
            int CategoryId = Convert.ToInt32(e.CommandArgument);
            var FilteredProducts = from r in GetBookResponse
                                   where r.CategoryID == CategoryId
                                   select r;
            dlBookDetails.DataSource = FilteredProducts;
            dlBookDetails.DataBind();
        }

        protected void btnAllCategory_Click(object sender, EventArgs e)
        {
            txtsearch.Text = "";
            loadBooks();
        }

        protected void ibtnSearch_Click(object sender, ImageClickEventArgs e)
        {
            BookBAL objBookBAL = new BookBAL();
            GetBookResponse = objBookBAL.GetAllBook();
            var FilteredSearch = from r in GetBookResponse
                                   where r.BookTitle.ToLower().Contains(txtsearch.Text.ToLower())
                                   select r;
            dlBookDetails.DataSource = FilteredSearch;
            dlBookDetails.DataBind();
        }

                    
    }
}