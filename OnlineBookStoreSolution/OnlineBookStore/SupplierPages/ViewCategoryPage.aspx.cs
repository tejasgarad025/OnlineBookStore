using OnlineBookStoreBAL;
using OnlineBookStoreBE.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.SupplierPages
{
    public partial class ViewCategoryPage : System.Web.UI.Page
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
             GrdUpload();            
        }

        public void GrdUpload()
        {
            CategoryBAL objItemsBAL = new CategoryBAL();
            List<GetAllCategoriesResponseBE> lst = objItemsBAL.GetAllCategories();
            grdCategoryDetails.DataSource = lst;
            grdCategoryDetails.DataBind();
        }

        protected void grdCategoryDetails_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session["SupplierID"] = null;
            Session["SupplierName"] = null;
            Response.Redirect("SupplierLoginPage.aspx");
        }
    }
}