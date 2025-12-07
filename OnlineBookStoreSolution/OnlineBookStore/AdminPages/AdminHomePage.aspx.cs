using OnlineBookStoreBAL;
using OnlineBookStoreBE.AuthenticateUser;
using OnlineBookStoreBE.Customer;
using OnlineBookStoreBE.Order;
using OnlineBookStoreBE.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineBookStore.AdminPages
{
    public partial class AdminHomePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["AdminID"] == null)
                {
                    Response.Redirect("AdminLoginPage.aspx");
                }
                LoadGridBasedOnSelection();
            }            
        }
        protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGridBasedOnSelection();
        }

        private void LoadGridBasedOnSelection()
        {
            try
            {
                string selected = ddlOptions.SelectedValue;

                // Hide all first
                grdCustomer.Visible = false;
                grdSupplier.Visible = false;
                grdOrder.Visible = false;

                if (selected == "Customer")
                {
                    DisplayAllUser();
                    grdCustomer.Visible = true;
                }
                else if (selected == "Supplier")
                {
                    DisplayAllSupplier();
                    grdSupplier.Visible = true;
                }
                else if (selected == "Order")
                {
                    DisplayAllOrder();
                    grdOrder.Visible = true;
                }
            }
            catch
            {
                lblMessage.Text = "Loading error";
            }
        }


        protected void DisplayAllUser()
        {
            CustomerBAL objBAL = new CustomerBAL();
            List<GetAllCustomerResponseBE> customerList = objBAL.GetAllCustomer();
            grdCustomer.DataSource = customerList;
            grdCustomer.DataBind();
        }

        protected void DisplayAllSupplier()
        {
            SupplierBAL objBAL = new SupplierBAL();
            List<GetAllSupplierResponseBE> customerList = objBAL.GetAllSupplier();
            grdSupplier.DataSource = customerList;
            grdSupplier.DataBind();
        }

        protected void DisplayAllOrder()
        {
            OrderBAL objBAL = new OrderBAL();
            List<GetAllorderStatusResponseBE> customerList = objBAL.GetAllOrdersStatus();
            grdOrder.DataSource = customerList;
            grdOrder.DataBind();
        }

        protected void btnCustomerLogin_Click(object sender, EventArgs e)
        {
            Session["AdminID"] = null;
            Session["AdminName"] = null;
            Response.Redirect("AdminLoginPage.aspx");
        }

        protected void btnActivateUser_Command(object sender, CommandEventArgs e)
        {
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();
            ActivateUserRequestBE request = new ActivateUserRequestBE();
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdCustomer.Rows[rowIndex];
                request.UserID = Convert.ToInt32(grdCustomer.DataKeys[rowIndex].Value);
                request.Activation = 1;
                request.UserRole = "CUSTOMER";
                ActivateUserResponseBE response = objBAL.ActivateUser(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "Successfully Activated user!";
                }
                else
                {
                    lblMessage.Text = "User activation unsuccessful!";
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong!";
            }
            LoadGridBasedOnSelection();
        }

        protected void btnblockUser_Command(object sender, CommandEventArgs e)
        {
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();
            ActivateUserRequestBE request = new ActivateUserRequestBE();
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdCustomer.Rows[rowIndex];
                request.UserID = Convert.ToInt32(grdCustomer.DataKeys[rowIndex].Value);
                request.Activation = 0;
                request.UserRole = "CUSTOMER";
                ActivateUserResponseBE response = objBAL.ActivateUser(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "Successfully Blocked user!";
                }
                else
                {
                    lblMessage.Text = "User block unsuccessful!";
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong!";
            }
            LoadGridBasedOnSelection();
        }

        protected void btnActiveSupplier_Command(object sender, CommandEventArgs e)
        {
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();
            ActivateUserRequestBE request = new ActivateUserRequestBE();
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdCustomer.Rows[rowIndex];
                request.UserID = Convert.ToInt32(grdCustomer.DataKeys[rowIndex].Value);
                request.Activation = 1;
                request.UserRole = "SUPPLIER";
                ActivateUserResponseBE response = objBAL.ActivateUser(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "Successfully activated supplier!";
                }
                else
                {
                    lblMessage.Text = "supplier activation unsuccessful!";
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong!";
            }
            LoadGridBasedOnSelection();
        }

        protected void btnBlockSupplier_Command(object sender, CommandEventArgs e)
        {
            AuthenticateUserBAL objBAL = new AuthenticateUserBAL();
            ActivateUserRequestBE request = new ActivateUserRequestBE();
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdCustomer.Rows[rowIndex];
                request.UserID = Convert.ToInt32(grdCustomer.DataKeys[rowIndex].Value);
                request.Activation = 0;
                request.UserRole = "SUPPLIER";
                ActivateUserResponseBE response = objBAL.ActivateUser(request);
                if (response.StatusCode == 1)
                {
                    lblMessage.Text = "Successfully Blocked supplier!";
                }
                else
                {
                    lblMessage.Text = "supplier block unsuccessful!";
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong!";
            }
            LoadGridBasedOnSelection();
        }

    }
}