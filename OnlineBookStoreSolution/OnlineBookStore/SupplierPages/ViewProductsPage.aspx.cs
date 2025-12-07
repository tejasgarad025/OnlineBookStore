using OnlineBookStoreBAL;
using OnlineBookStoreBE.Books;
using OnlineBookStoreBE.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.SupplierPages
{
    public partial class ViewProductsPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SupplierID"] == null)
                {
                    Response.Redirect("SupplierLoginPage.aspx");
                }
                viewBooks();            
            }
        }

        public void viewBooks()
        {
            SupplierBAL objItemBAL = new SupplierBAL();
            GetAllSupplierBookRequestBE Request = new GetAllSupplierBookRequestBE();
            Request.SupplierID = Convert.ToInt32(Session["SupplierID"].ToString());
            List<GetAllSupplierBookResponseBE> lst = objItemBAL.GetAllSupplierBook(Request);
            grdBookDetails.DataSource = lst;
            grdBookDetails.DataBind();
        }

        protected void ibtnEdit_Command(object sender, CommandEventArgs e)
        {
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);  //fatch command argument
                GridViewRow row = grdBookDetails.Rows[rowIndex];    //fatch a single row from gridview
                txtBookTitle.Text = row.Cells[0].Text;
                txtBookAuthor.Text = row.Cells[1].Text;
                txtBookPrice.Text = row.Cells[2].Text;
                txtBookStock.Text = row.Cells[3].Text;
                //hfBookURL.Value = row.Cells[5].Text;
                //hfBookURL.Value = grdBookDetails.DataKeys[rowIndex].Values["BookCoverImage"].ToString();
                Image img = row.Cells[5].Controls[0] as Image;
                if (img != null)
                {
                    hfBookURL.Value = img.ImageUrl;
                }
                txtBookISBN.Text = row.Cells[6].Text;  
                hfBookID.Value = grdBookDetails.DataKeys[rowIndex].Value.ToString();
                ModalPopupExtender1.Show();
            }
            catch (Exception)
            {
                
            }

        }

        protected void ibtnDelete_Command(object sender, CommandEventArgs e)
        {
            DeleteBookSupplierRequestBE request = new DeleteBookSupplierRequestBE();
            BookBAL objBAL = new BookBAL();

            int rowIndex = Convert.ToInt32(e.CommandArgument);  //fatch command argument
            request.BookID = Convert.ToInt32(grdBookDetails.DataKeys[rowIndex].Value);  //fatch datakey value for the selected row

            DeleteBookSupplierResponseBE response = objBAL.DeleteSupplierBook(request);

            viewBooks();
           
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateBookSupplierRequestBE request = new UpdateBookSupplierRequestBE();
            BookBAL objBAL = new BookBAL();

            try
            {
                request.BookID = Convert.ToInt32(hfBookID.Value);
                request.BookTitle = txtBookTitle.Text;
                request.BookAuthor = txtBookAuthor.Text;
                request.BookPrice = Convert.ToInt32(txtBookPrice.Text);
                request.BookStock = Convert.ToInt32(txtBookStock.Text);
                request.BookISBN = txtBookISBN.Text;
                request.BookCoverImage = hfBookURL.Value;

                UpdateBookSupplierResponseBE response = objBAL.UpdateBook(request);

                if (response.StatusCode == 1)
                {
                    if (fuBookCoverImage.HasFile)
                    {
                        string filePath = Server.MapPath(hfBookURL.Value);
                        fuBookCoverImage.SaveAs(filePath);
                    }
                }
                
            }
            catch
            {
                
            }
            viewBooks();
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