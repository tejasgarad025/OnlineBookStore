using OnlineBookStoreBAL;
using OnlineBookStoreBE.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore
{
    public partial class InsertBook : System.Web.UI.Page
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
            lblSupplierID.Text = Session["SupplierName"].ToString();
        }
        

        protected void ddlCategoryList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click1(object sender, EventArgs e)
        {
            BookBAL objBookBAL = new BookBAL();
            InsertBookRequestBE objRequest = new InsertBookRequestBE();

            try
            {
                Guid newGuid = Guid.NewGuid();
                string fileName = txtBookTitle.Text; // Gets full file name (e.g., "report.pdf")
                string extension = System.IO.Path.GetExtension(fuBookImage.FileName); // Gets ".pdf"
                string filePath = "/ProductImages/" + fileName + newGuid + extension;

                objRequest.BookTitle = txtBookTitle.Text.ToString();
                objRequest.BookAuthor = txtBookAuther.Text.ToString();
                objRequest.BookDescription = txtaBookDescription.InnerText.ToString();
                objRequest.BookISBN = txtBookISBN.Text.ToString();
                objRequest.BookPrice = Convert.ToDouble(txtBookPrice.Text);
                objRequest.BookStock = Convert.ToInt32(txtBookStock.Text);
                objRequest.SupplierId = Convert.ToInt32(Session["SupplierID"].ToString());
                objRequest.CategoryID = Convert.ToInt32(ddlCategoryList.Text);
                objRequest.BookCoverImage = filePath;

                InsertBookResponseBE response = objBookBAL.InsertBook(objRequest);
                if (response.StatusCode == 1)
                {
                    filePath = Server.MapPath(filePath);
                    fuBookImage.SaveAs(filePath);
                    lblMessage.Text = "Inserted successfully!";
                }
                else if (response.StatusCode == -1)
                {
                    lblMessage.Text = "Already exist!";
                }
                else
                {
                    lblMessage.Text = "Inserted terminated!";
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Something went wrong. Please Contact Administrator";                
            }
            txtaBookDescription.InnerText = "";
            txtBookAuther.Text = "";
            txtBookISBN.Text = "";
            txtBookPrice.Text = "";
            txtBookStock.Text = "";
            txtBookTitle.Text = "";        
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session["SupplierID"] = null;
            Session["SupplierName"] = null;
            Response.Redirect("SupplierLoginPage.aspx");
        }
    }
}