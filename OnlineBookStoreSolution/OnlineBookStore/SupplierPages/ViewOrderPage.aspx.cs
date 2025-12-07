using OnlineBookStoreBAL;
using OnlineBookStoreBE.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.SupplierPages
{
    public partial class ViewOrderPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                if(Session["SupplierID"] == null)
                {
                    Response.Redirect("SupplierLoginPage.aspx");
                }
                DisplayOrder();
            }
        }

        protected void DisplayOrder()
        {
            GetSupplierOrderRequestBE request = new GetSupplierOrderRequestBE();
            OrderBAL objBAL = new OrderBAL();

            try
            {
                request.SupplierID = Convert.ToInt32(Session["SupplierID"]);
                List<GetSupplierOrderResponseBE> response = objBAL.GetSupplierOrders(request);
                grdOrderDetails.DataSource = response;
                grdOrderDetails.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Something went wrong!" + ex.Message;
            }
        }

        protected void ibtnEditStatus_Command(object sender, CommandEventArgs e)
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = grdOrderDetails.Rows[rowIndex];
            hfOrderID.Value = grdOrderDetails.DataKeys[rowIndex].Value.ToString();
            hfBookID.Value = row.Cells[2].Text.ToString();
            ModalPopupExtender1.Show();
        }
        
        protected void btnUpdate_Command(object sender, CommandEventArgs e)
        {
            UpdateOrderStatusRequestBE request = new UpdateOrderStatusRequestBE();
            OrderBAL objBAL = new OrderBAL();
            request.OrderID = Convert.ToInt32(hfOrderID.Value);
            request.BookID = Convert.ToInt32(hfBookID.Value);
            request.OrderStatus = ddlStatus.SelectedValue.ToString().ToUpper();
            UpdateOrderStatusResponseBE response = objBAL.UpdateOrderStatus(request);
            DisplayOrder();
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